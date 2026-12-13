using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public enum FrontierStory
{
    // Append new stories to preserve the IDs of existing artwork and saved references.
    RoyalCommission, Departure, NewContinent, FirstLandfall, FirstColony, FirstEuropeSale,
    Preparation, NewWorldArrival
}

public enum FrontierRole
{
    Scout, NavalOfficer, RoyalCourt, ColonyAdviser, Military, Missionary, TradeAdviser
}

public class FrontierOverlay : MonoBehaviour
{
    [Serializable]
    public class ViewReferences
    {
        public GameObject storyRoot;
        public GameObject departureRoot;
        public Image storyImage;
        public GameObject[] storyBrand = Array.Empty<GameObject>();
        public Image departureShip;
        public TMP_Text storyTitle;
        public TMP_Text storyBody;
        public TMP_Text storyContinueLabel;
        public Button storyContinue;
        public GameObject dialogRoot;
        public Image portrait;
        public TMP_Text dialogRole;
        public TMP_Text dialogTitle;
        public TMP_Text dialogBody;
        public Button acceptButton;
        public TMP_Text acceptLabel;
        public Button cancelButton;
        public TMP_Text cancelLabel;
    }

    [SerializeField] private FrontierArt artwork;
    [SerializeField] private ViewReferences view;
    public static FrontierOverlay Instance { get; private set; }
    public bool IsOpen => current != null || requests.Count > 0;
    public FrontierStory? CurrentStory => current != null ? current.story : null;
    public FrontierRole? CurrentRole => current != null ? current.role : null;

    sealed class Request
    {
        public FrontierStory? story;
        public FrontierRole? role;
        public string title, body, accept, cancel;
        public Action onAccept, onCancel;
    }

    readonly Queue<Request> requests = new Queue<Request>();
    readonly HashSet<FrontierStory> seenStories = new HashSet<FrontierStory>();
    Request current;
    float previousTimeScale;
    bool holdsTime;

    static readonly string[] StoryTitles = {
        "พระราชโองการ", "ออกเดินทางสู่โลกใหม่", "พบทวีปใหม่",
        "ก้าวแรกบนแผ่นดินใหม่", "ก่อตั้งอาณานิคมแรก", "การค้าครั้งแรกสำเร็จ",
        "เตรียมออกเรือ", "ถึงโลกใหม่"
    };
    static readonly string[] StoryBodies = {
        "จงออกเรือสำรวจโลกใหม่ และวางรากฐานอาณานิคม",
        "เรือคาราเวล พร้อมออกจากท่า เส้นทางใหม่เริ่มต้นจากที่นี่",
        "เห็นฝั่งแล้ว กัปตัน! จะส่งใครขึ้นไปสำรวจก่อนดี",
        "เราขึ้นฝั่งแล้ว ที่ปรึกษากำลังรอให้ท่านเลือกทำเลเมืองแรก",
        "บ้านหลังแรกพร้อมแล้ว มาจัดงานให้ชาวเมืองกันเถอะ  (Esc กลับแผนที่)",
        "สินค้าจากอาณานิคมถึงยุโรปแล้ว การเดินทางเริ่มสร้างผลตอบแทน",
        "ทหารกับนักบุกเบิกขึ้นเรือแล้ว กัปตัน เราต้องหาชายฝั่งที่เหมาะจะตั้งเมือง",
        "เรือมาถึงน่านน้ำโลกใหม่แล้ว เตรียมรับคำสั่งจากพระราชสำนัก"
    };
    static readonly string[] StoryButtons = {
        "เตรียมออกเรือ", "ดำเนินต่อ", "สำรวจชายฝั่ง", "เริ่มสำรวจ", "เข้าสู่เมือง", "กลับสู่ท่าเรือ",
        "พร้อมออกเดินทาง", "รับคำสั่ง"
    };
    static readonly string[] Roles = {
        "หน่วยลาดตระเวน", "นายทหารเรือ", "ราชสำนัก", "ที่ปรึกษาอาณานิคม", "ฝ่ายทหาร", "มิชชันนารี", "ที่ปรึกษาการค้า"
    };

    void Awake()
    {
        Instance = this;
        view.storyRoot.SetActive(false);
        view.departureRoot.SetActive(false);
        view.dialogRoot.SetActive(false);
    }

    void Update()
    {
        if (!IsOpen || Keyboard.current == null) return;
        if (Keyboard.current.enterKey.wasPressedThisFrame) Accept();
        else if (Keyboard.current.escapeKey.wasPressedThisFrame && current != null && (current.cancel != null || current.onCancel != null)) Cancel();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (holdsTime) Time.timeScale = previousTimeScale;
    }

    public void Bind(FrontierArt art, ViewReferences references)
    {
        artwork = art;
        view = references;
    }

    public bool HasSeen(FrontierStory story) => seenStories.Contains(story);

    public bool ShowStoryOnce(FrontierStory story, Action onContinue = null, Action onSkip = null, string body = null)
    {
        if (!seenStories.Add(story)) return false;
        requests.Enqueue(new Request { story = story, onAccept = onContinue, onCancel = onSkip, body = body });
        Pump();
        return true;
    }

    public void ShowDialog(FrontierRole role, string title, string body, string accept,
        Action onAccept = null, string cancel = null, Action onCancel = null)
    {
        requests.Enqueue(new Request {
            role = role, title = title, body = body, accept = accept, cancel = cancel,
            onAccept = onAccept, onCancel = onCancel
        });
        Pump();
    }

    void Pump()
    {
        if (current != null) return;
        if (requests.Count == 0)
        {
            if (holdsTime) Time.timeScale = previousTimeScale;
            holdsTime = false;
            return;
        }
        if (!holdsTime) { previousTimeScale = Time.timeScale; holdsTime = true; }
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        current = requests.Dequeue();
        if (current.story.HasValue)
        {
            int i = (int)current.story.Value;
            bool showMap = current.story == FrontierStory.NewWorldArrival;
            view.storyImage.sprite = showMap ? null : artwork.storyImages[i];
            view.storyImage.color = showMap ? new Color(0f, 0f, 0f, 0.12f) : Color.white;
            foreach (var brand in view.storyBrand)
                brand.SetActive(!showMap);
            view.storyTitle.text = StoryTitles[i];
            view.storyBody.text = current.body ?? StoryBodies[i];
            view.storyContinueLabel.text = StoryButtons[i];
            bool departure = current.story == FrontierStory.Departure;
            view.departureRoot.SetActive(departure);
            view.storyRoot.SetActive(!departure);
        }
        else
        {
            int i = (int)current.role.Value;
            view.portrait.sprite = artwork.portraits[i];
            view.dialogRole.text = Roles[i];
            view.dialogTitle.text = current.title;
            view.dialogBody.text = current.body;
            view.acceptLabel.text = current.accept;
            view.cancelButton.gameObject.SetActive(current.cancel != null);
            view.cancelLabel.text = current.cancel ?? "";
            var acceptRect = (RectTransform)view.acceptButton.transform;
            float width = current.cancel == null ? 460 : 410;
            acceptRect.anchoredPosition = new Vector2(current.cancel == null ? 1262 : 1332, -291);
            acceptRect.sizeDelta = new Vector2(width, 80);
            view.acceptLabel.rectTransform.sizeDelta = new Vector2(width - 24, 64);
            if (acceptRect.Find("Fill") is RectTransform fill)
                fill.sizeDelta = new Vector2(width - 4, 76);
            view.dialogRoot.SetActive(true);
        }
    }

    public void Accept() => Complete(false);
    public void Cancel()
    {
        if (current != null && (current.cancel != null || current.onCancel != null)) Complete(true);
    }

    void Complete(bool cancelled)
    {
        if (current == null) return;
        var callback = cancelled ? current.onCancel : current.onAccept;
        view.storyRoot.SetActive(false);
        view.departureRoot.SetActive(false);
        view.dialogRoot.SetActive(false);
        current = null;
        callback?.Invoke();
        Pump();
    }
}
