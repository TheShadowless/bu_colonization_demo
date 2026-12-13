using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Dialog : MonoBehaviour
{
    [SerializeField]
    private TMP_Text notiText;
    public TMP_Text NotiText { get { return notiText; } set { notiText = value; } }

    [SerializeField]
    private TMP_Text yesText;

    [SerializeField]
    private TMP_Text noText;

    [SerializeField]
    private Button btnYes;

    [SerializeField]
    private Button btnNo;

    [SerializeField]
    private Button btnOkay;

    [SerializeField]
    private TMP_Text okayText;

    [SerializeField]
    private Image charImage;

    [Header("Combat Dialog")]

    //Attacker
    [SerializeField]
    private Image attackerFactionImage;

    [SerializeField]
    private TMP_Text attackerFactionText;

    [SerializeField]
    private Image[] attackerImage;

    [SerializeField]
    private TMP_Text[] attackerNameText;

    [SerializeField]
    private TMP_Text[] attackerStrText;

    //Defender
    [SerializeField]
    private Image defenderFactionImage;

    [SerializeField]
    private TMP_Text defenderFactionText;

    [SerializeField]
    private Image[] defenderImage;

    [SerializeField]
    private TMP_Text[] defenderNameText;

    [SerializeField]
    private TMP_Text[] defenderStrText;

    public void DialogGoToEuropeInit(DialogData data)
    {
        if (notiText != null)
            notiText.text = data.question;

        if (yesText != null)
            yesText.text = data.answers[0];

        if (noText != null)
            noText.text = data.answers[1];
    }

    public void DialogCombatAnalysisInit(Unit attacker, Unit defender)
    {
        attackerFactionImage.sprite = attacker.Faction.ShieldIcon;
        if (attackerFactionText != null)
            attackerFactionText.text = attacker.Faction.DisplayName;
        attackerImage[0].sprite = attacker.UnitSprite.sprite;
        attackerNameText[0].text = attacker.UnitName;
        attackerStrText[0].text = attacker.Strength.ToString();

        defenderFactionImage.sprite = defender.Faction.ShieldIcon;
        if (defenderFactionText != null)
            defenderFactionText.text = defender.Faction.DisplayName;
        defenderImage[0].sprite = defender.UnitSprite.sprite;
        defenderNameText[0].text = defender.UnitName;
        defenderStrText[0].text = defender.Strength.ToString();
    }

    public void DialogCombatResultInit(Unit winner, Unit loser)
    {
        if (notiText != null)
            notiText.text =
                ($"<color=yellow>{winner.Faction.DisplayName} {winner.UnitName}</color> เอาชนะ " +
                $"<color=yellow>{loser.Faction.DisplayName} {loser.UnitName}</color> ");

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
            btnOkay.onClick.RemoveAllListeners();
            btnOkay.onClick.AddListener(() => gameObject.SetActive(false));
        }
    }

    public void DialogFactionIntroInit(Faction faction)
    {
        if (charImage != null && faction.LeaderSprite != null)
            charImage.sprite = faction.LeaderSprite;

        if (notiText != null)
        {
            if (faction.IsEuropean)
                notiText.text =
                    ($"ยินดีต้อนรับสู่อาณานิคมของ<color=yellow>{faction.DisplayName}</color> " +
                    $"เราครอบครองดินแดนนี้ในพระนามของกษัตริย์" +
                    $"<color=yellow>{faction.DisplayName}</color> โปรดเคารพเขตแดนของเรา " +
                    $"เราขอเสนอ<color=yellow>สนธิสัญญาสันติภาพ</color> คุณยอมรับหรือไม่");
            else
                notiText.text =
                    ($"<color=yellow>{faction.DisplayName}</color> ยินดีต้อนรับ " +
                    $"เพื่อแสดงมิตรภาพ เรายินดีแบ่งปัน" +
                    $"พื้นที่ที่คุณอยู่ คุณจะยอมรับสนธิสัญญา" +
                    $"และอยู่ร่วมกันอย่างสงบหรือไม่");
        }

        if (notiText != null) notiText.text += "\n<color=#FFD48A>หากปฏิเสธ ทั้งสองฝ่ายจะเข้าสู่สงคราม</color>";
        if (btnYes != null)
            btnYes.gameObject.SetActive(true);

        if (btnNo != null)
            btnNo.gameObject.SetActive(true);

        if (btnOkay != null)
            btnOkay.gameObject.SetActive(false);
    }

    public void ShowNotiText(string s)
    {
        notiText.text = s;

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
            btnOkay.gameObject.SetActive(true);
    }

    public void ThisMeansWar(Faction faction)
    {
        if (notiText != null)
        {
            if (faction.IsEuropean)
                notiText.text =
                    ($"คุณเข้าสู่สงครามกับ<color=yellow>{faction.DisplayName}</color> แล้ว " +
                    $"พบกันในสนามรบ");
            else
                notiText.text =
                    ($"ชาว<color=yellow>{faction.DisplayName}</color> จะต่อสู้กับคุณ " +
                    $"เตรียมรับศึกได้เลย");
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
            btnOkay.onClick.RemoveAllListeners();
            btnOkay.onClick.AddListener(DialogManager.instance.AttackAfterDeclareWar);
        }
    }

    public void ToDeclareWarQuestion(Faction faction)
    {
        if (notiText != null)
        {
            notiText.text =
                ($"ขณะนี้เราอยู่ในภาวะสันติภาพกับ<color=yellow>{faction.DisplayName}</color> " +
                $"ต้องการเริ่มโจมตีและประกาศสงครามหรือไม่");
        }

        if (yesText != null)
            yesText.text = ($"ประกาศสงครามและโจมตี");

        if (noText != null)
            noText.text = ($"ยกเลิกการโจมตี");

        if (btnYes != null)
            btnYes.gameObject.SetActive(true);

        if (btnNo != null)
            btnNo.gameObject.SetActive(true);

        if (btnOkay != null)
            btnOkay.gameObject.SetActive(false);
    }

    public void YouHaveDeclaredWarByAttack(Faction faction)
    {
        if (notiText != null)
        {
            notiText.text =
                ($"คุณประกาศสงครามกับ<color=yellow>{faction.DisplayName}</color>.");
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
            btnOkay.gameObject.SetActive(true);
    }

    public void ShowMarketSummary(int increased, int decreased, string product, int bid, int ask)
    {
        if (notiText != null)
            notiText.text = $"ตลาดยุโรปเทิร์นนี้\nราคาขึ้น {increased} ชนิด / ราคาลง {decreased} ชนิด\n" +
                $"เปลี่ยนมากที่สุด <color=yellow>{product}</color>  ({bid} / {ask})\n" +
                "เปิดท่าเรือยุโรปเพื่อดูราคาขาย / ซื้อทั้งหมด";

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
            btnOkay.onClick.RemoveAllListeners();
            btnOkay.onClick.AddListener(() => DialogManager.instance.ToggleTradeDialog(false));
        }
    }

    public void NotifyAboutImmigrantsWaiting(string unitName)
    {
        if (notiText != null)
        {
            notiText.text =
                $"เนื่องจากความขัดแย้งทางศาสนา <color=yellow>{unitName}</color> ต้องการย้ายมาโลกใหม่ " +
                $"กำลังรอที่ท่าเรือยุโรป กดปุ่มยุโรปบนแถบด้านบน";
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
            btnOkay.onClick.RemoveAllListeners();
            btnOkay.onClick.AddListener(() => DialogManager.instance.ToggleReligiousDialog(false));
        }
    }

    public void NotifyAboutMakingLandFall()
    {
        if (notiText != null)
        {
            notiText.text =
                "กด <color=yellow>Tab</color> จนเลือกผู้โดยสารบนเรือ " +
                "คลิกขวาที่ช่องชายฝั่งที่อยู่ติดกันเพื่อนำคนขึ้นบก";
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
        }
    }

    public void NotifyAboutBuildingSettlement()
    {
        if (notiText != null)
        {
            notiText.text =
                "เลือกนักบุกเบิกและทำเล กด <color=yellow>P</color> บนพื้นที่ป่า แล้วจบเทิร์นเพื่อถางป่า " +
                "เมื่อพื้นที่โล่งแล้ว กด <color=yellow>B</color> เพื่อเริ่มสร้างอาณานิคม";
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
            btnOkay.onClick.RemoveAllListeners();
            btnOkay.onClick.AddListener(() => DialogManager.instance.ToggleColonyDialog(false));
        }
    }
}
