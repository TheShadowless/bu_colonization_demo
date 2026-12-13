using UnityEngine;

public class DialogManager : MonoBehaviour
{
    [SerializeField]
    private Dialog[] dialogs; //0 - Naval, 1 - AI move, 2 - Army, 3 - Foreign, 4 - Scout, 5 - King, 6 - Colony, 7 - Trade, 8 - Religious, 9 - Combat

    [SerializeField]
    private DialogData[] dialogData;

    [SerializeField]
    private GameObject[] eventPanels;

    public bool IsOpen { get { if(dialogs==null)return false; foreach(var d in dialogs)if(d!=null&&d.gameObject.activeSelf)return true; return false; } }
    public static DialogManager instance;

    void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    #region Naval Dialog
    public void GoToEuropeQuestion()
    {
        dialogs[0].gameObject.SetActive(true);
        dialogs[0].DialogGoToEuropeInit(dialogData[0]);
    }

    public void YesGoToEurope()
    {
        dialogs[0].gameObject.SetActive(false);
        EuropeManager.instance.AllowToGoToEurope();
    }

    public void NoGoToEurope()
    {
        dialogs[0].gameObject.SetActive(false);
    }

    public void ToggleNavalDialog(bool flag)
    {
        dialogs[0].gameObject.SetActive(flag);
    }

    public void ShowNavalCombatResult(Unit winner, Unit loser)
    {
        dialogs[0].gameObject.SetActive(true);
        dialogs[0].DialogCombatResultInit(winner, loser);
    }
    #endregion

    #region AI move Dialog
    public void ToggleAiMoveDialog(bool flag)
    {
        if (flag)
            dialogs[1].NotiText.text = ($"ปี {GameManager.instance.Year}\nฝ่ายอื่นกำลังเดิน...");

        dialogs[1].gameObject.SetActive(flag);
    }
    #endregion

    #region Army Dialog
    public void ToggleArmyDialog(bool flag)
    {
        dialogs[2].gameObject.SetActive(flag);
    }

    public void WhetherToDeclareWarOnNation()
    {
        GameManager.instance.CurForeignFaction.MetByPlayer = true;
        dialogs[2].ToDeclareWarQuestion(GameManager.instance.CurForeignFaction);
    }

    public void LetsDeclareWarOnThem()//Map with Yes (Declare war on them) button
    {
        GameManager.instance.CurForeignFaction.AtPeaceWithPlayer = false;
        dialogs[2].YouHaveDeclaredWarByAttack(GameManager.instance.CurForeignFaction);
    }

    public void AttackAfterDeclareWar()
    {
        ToggleArmyDialog(false);
        if (GameManager.instance.CurTarget != null)
        {
            Unit defender = GameManager.instance.CurTarget;
            GameManager.instance.CurUnit.AttackUnit(defender.CurHex, defender);
        }
    }

    public void ShowArmyCombatResult(Unit winner, Unit loser)
    {
        dialogs[2].gameObject.SetActive(true);
        dialogs[2].DialogCombatResultInit(winner, loser);
    }
    #endregion

    #region Foreign Dialog
    public void ToggleForeignDialog(bool flag)
    {
        dialogs[3].gameObject.SetActive(flag);

        if (flag)
            dialogs[3].DialogFactionIntroInit(GameManager.instance.CurForeignFaction);
        else
            GameManager.instance.CurForeignFaction = null;
    }

    public void MakePeaceWithNation(bool flag)
    {
        GameManager.instance.CurForeignFaction.MetByPlayer = true;
        GameManager.instance.CurForeignFaction.AtPeaceWithPlayer = flag;
        if (FrontierJournal.Instance) FrontierJournal.Instance.Treaty(GameManager.instance.CurForeignFaction.DisplayName, flag);

        if (flag)
            ToggleForeignDialog(false);
        else
            dialogs[3].ThisMeansWar(GameManager.instance.CurForeignFaction);
    }
    #endregion

    #region Scout Dialog
    public void ToggleScoutDialog(bool flag)
    {
        dialogs[4].gameObject.SetActive(flag);
    }

    public void ShowScoutCombatResult(Unit winner, Unit loser)
    {
        dialogs[4].gameObject.SetActive(true);
        dialogs[4].DialogCombatResultInit(winner, loser);
    }

    public void ShowScoutToMakeLandFall()
    {
        if (FrontierJournal.Instance) FrontierJournal.Instance.Scout();
        else
        {
            dialogs[4].gameObject.SetActive(true);
            dialogs[4].NotifyAboutMakingLandFall();
        }
    }
    #endregion

    #region King Dialog
    public void ToggleKingDialog(bool flag)
    {
        dialogs[5].gameObject.SetActive(flag);
    }

    public void ShowFirstKingQuestDialogText()
    {
        ToggleKingDialog(true);
        string text = "จงตั้งอาณานิคมและส่งทรัพยากรเหล่านี้มาขายที่ยุโรป <color=#FFD48A>น้ำตาล</color>" +
            " <color=#FFD48A>ยาสูบ</color> และ <color=#FFD48A>ฝ้าย</color>";
        dialogs[5].ShowNotiText(text);
    }
    #endregion

    #region Colony Dialog
    public void ToggleColonyDialog(bool flag)
    {
        dialogs[6].gameObject.SetActive(flag);
    }

    public void ShowColonyClearLandText()
    {
        ToggleColonyDialog(true);
        string text = "สร้างเมืองได้บนพื้นที่โล่งหรือเนินเขา หากมีป่าให้กด <color=#FFD48A>P</color> เพื่อถางก่อน ส่วนภูเขาสร้างเมืองไม่ได้";
        dialogs[6].ShowNotiText(text);
    }

    public void ShowColonyNotEnoughToolsText(int n)
    {
        ToggleColonyDialog(true);
        string text = $"เครื่องมือไม่พอ ยูนิตนี้มีเครื่องมือ <color=#FFD48A>{n}</color> ชิ้น " +
            $"ต้องมีอย่างน้อย 20 ชิ้น ซื้อเพิ่มจากยุโรปหรือผลิตที่โรงตีเหล็ก";
        dialogs[6].ShowNotiText(text);
    }

    public void ShowColonyHasOtherTownAround()
    {
        ToggleColonyDialog(true);
        string text = $"ตั้งเมืองติดกับเมืองหรือหมู่บ้านอื่นไม่ได้";
        dialogs[6].ShowNotiText(text);
    }

    public void ShowColonyNotifyBuildSettlement()
    {
        if (FrontierJournal.Instance) FrontierJournal.Instance.Landfall();
        else
        {
            ToggleColonyDialog(true);
            dialogs[6].NotifyAboutBuildingSettlement();
        }
    }
    #endregion

    #region Trade Dialog
    public void ToggleTradeDialog(bool flag)
    {
        dialogs[7].gameObject.SetActive(flag);
    }

    public void ShowMarketSummary(int increased, int decreased, string product, int bid, int ask)
    {
        if (FrontierJournal.Instance)
        {
            FrontierJournal.Instance.Market(increased, decreased, product, bid, ask);
            return;
        }
        ToggleTradeDialog(true);
        dialogs[7].ShowMarketSummary(increased, decreased, product, bid, ask);
    }
    #endregion

    #region Religious Dialog
    public void ToggleReligiousDialog(bool flag)
    {
        dialogs[8].gameObject.SetActive(flag);
    }

    public void ImmigrantsNotification(int id)
    {
        if (FrontierJournal.Instance)
        {
            FrontierJournal.Instance.Immigrant(GameManager.instance.LandUnitData[id].unitName);
            return;
        }
        ToggleReligiousDialog(true);

        string unitName = GameManager.instance.LandUnitData[id].unitName;
        dialogs[8].NotifyAboutImmigrantsWaiting(unitName);
    }
    #endregion

    #region Combat Dialog
    public void CombatAnalysisInit(Unit ourUnit, Unit enemyUnit)
    {
        dialogs[9].DialogCombatAnalysisInit(ourUnit, enemyUnit);
    }

    public void ToggleCombatPanel(bool flag)
    {
        dialogs[9].gameObject.SetActive(flag);
    }
    #endregion

    #region Events
    public void ToggleNewLandEvent(bool flag)
    {
        if (!flag) return;
        var overlay = FrontierOverlay.Instance;
        if (overlay != null)
            overlay.ShowStoryOnce(FrontierStory.NewContinent, ShowScoutToMakeLandFall);
        else
            ShowScoutToMakeLandFall();
    }

    public void ToggleMakeLandfallEvent(bool flag)
    {
        if (!flag) return;
        var overlay = FrontierOverlay.Instance;
        if (overlay != null)
            overlay.ShowStoryOnce(FrontierStory.FirstLandfall, ShowColonyNotifyBuildSettlement);
        else
            ShowColonyNotifyBuildSettlement();
    }
    #endregion
}
