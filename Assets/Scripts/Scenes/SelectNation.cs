using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class SelectNation : MonoBehaviour
{
    [SerializeField]
    private FactionData[] europeanFactions;

    [SerializeField]
    private Image leaderImage;
    [SerializeField] private Image flagImage;
    [SerializeField] private TMP_Text leaderName;
    [SerializeField] private Button[] nationButtons;

    private static readonly string[] LeaderNames = {
        "เซอร์ฟรานซิส เดรก", "ซามูเอล เดอ ช็องแปลง", "เปโดร เมเนนเดซ เด อาบิเลส", "ปีต เฮย์น", "ดูอาร์เต โกเอลโย เปเรย์รา"
    };
    private static readonly Color Selected = new Color32(37, 104, 96, 255);
    private static readonly Color Unselected = new Color32(22, 39, 49, 255);

    [SerializeField]
    private string nextScene = "Map01";

    [SerializeField]
    private int index = 0;

    [SerializeField]
    private GameObject blackPanel;

    [SerializeField]
    private GameObject[] panels;
    [SerializeField] private TMP_Text selectedLabel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SelectEuropeNation(Mathf.Clamp(Settings.playerNationId, 0, 4));
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SelectEuropeNation(int i)
    {
        index = Mathf.Clamp(i,0,4);
        Settings.playerNationId = index;

        var faction = europeanFactions[index];
        leaderImage.sprite = faction.leaderSprite;
        flagImage.sprite = faction.flagIcon;
        selectedLabel.text = Faction.NameOf(faction.nation);
        leaderName.text = LeaderNames[index];
        for (int buttonIndex = 0; buttonIndex < nationButtons.Length; buttonIndex++)
            nationButtons[buttonIndex].targetGraphic.color = buttonIndex == index ? Selected : Unselected;
    }

    public void StartGame()
    {
        SceneManager.LoadScene(nextScene);
    }

    public void ShowKingsCommand()
    {
        if (FrontierOverlay.Instance != null)
        {
            FrontierOverlay.Instance.ShowStoryOnce(FrontierStory.RoyalCommission,
                ShowPrepareToLeave);
            return;
        }
        blackPanel.SetActive(true);
        panels[0].SetActive(true);
    }

    public void ShowPrepareToLeave()
    {
        if (FrontierOverlay.Instance != null)
        {
            FrontierOverlay.Instance.ShowStoryOnce(FrontierStory.Preparation, ShowLeftThePort);
            return;
        }
        panels[0].SetActive(false);
        panels[1].SetActive(true);
    }

    public void ShowLeftThePort()
    {
        if (FrontierOverlay.Instance != null)
        {
            FrontierOverlay.Instance.ShowStoryOnce(FrontierStory.Departure, StartGame);
            return;
        }
        panels[1].SetActive(false);
        panels[2].SetActive(true);
    }
}
