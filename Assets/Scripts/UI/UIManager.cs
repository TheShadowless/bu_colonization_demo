using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject townPanel;
    public GameObject TownPanel { get => townPanel; set => townPanel = value; }
    private TownWorkshopSlot[] workshopSlots;
    public bool IsTownOpen => townPanel != null && townPanel.activeSelf;
    public bool IsProfessionOpen => professionPanel != null && professionPanel.activeSelf;
    [SerializeField] private TerrainSlot centerSlot;
    [SerializeField] private TerrainSlot[] areaSlots;
    [SerializeField] private GameObject unitDragPrefab;
    [SerializeField] private GameObject outsideTownParent;
    [SerializeField] private GameObject yieldIconPrefab;
    public GameObject YieldIconPrefab { get => yieldIconPrefab; set => yieldIconPrefab = value; }
    [SerializeField] private List<GameObject> allUnitDrags = new List<GameObject>();
    public List<GameObject> AllUnitDrags { get => allUnitDrags; set => allUnitDrags = value; }
    [SerializeField] private TerrainSlot currentSlot;
    [SerializeField] private GameObject blockImage;
    [SerializeField] private GameObject professionPanel;
    [SerializeField] private TMP_Text labelQuestionText;
    [SerializeField] private TMP_Text professionContextText;
    private UnitDrag pendingWorker;
    [SerializeField] private FieldPlanner fieldPlanner;
    [SerializeField] private TradePreview tradePreview;
    public TradePreview TradePreview => tradePreview;
    [SerializeField] private TMP_Text[] btnYieldTexts;
    [SerializeField] private Button[] professionButtons;
    [SerializeField] private Image[] professionImages;
    [SerializeField] private Transform foodParent;
    [SerializeField] private TMP_Text foodText;
    [SerializeField] private List<GameObject> foodIconList = new List<GameObject>();
    [SerializeField] private TMP_Text townNameText;
    [SerializeField] private TMP_Text infoText;
    [SerializeField] private TMP_Text[] warehouseTexts;
    [SerializeField] private TMP_Text warehouseTitle;
    [SerializeField] private Button warehouseViewButton;
    [SerializeField] private TMP_Text warehouseViewButtonText;
    private bool showLastProduction;
    [SerializeField] private Image[] portImages;
    [SerializeField] private TMP_Text portText;
    [SerializeField]
    private StockSlot[] stockSlots;

    [SerializeField]
    private CargoSlot[] cargoSlots;
    public CargoSlot[] CargoSlots { get { return cargoSlots; } }

    [SerializeField]
    private List<GameObject> allShipIcons = new List<GameObject>();
    public List<GameObject> AllShipIcons { get { return allShipIcons; } set { allShipIcons = value; } }

    [SerializeField]
    private ShipInPort currentShipIcon; //current ship icon a player has selected

    [SerializeField]
    private GameObject shipInPortPrefab;

    [SerializeField]
    private GameObject portShipsParent;

    [SerializeField]
    private GameObject stockDragPrefab;
    public GameObject StockDragPrefab { get { return stockDragPrefab; } }

    [SerializeField]
    private GameObject cargoDragPrefab; //icon dragged from ship's cargo
    public GameObject CargoDragPrefab { get { return cargoDragPrefab; } }

    [SerializeField]
    private TMP_Text moneyText;

    [SerializeField]
    private TMP_Text moneyEuropeText;

    [Header("Royal Orders")]
    [SerializeField] private GameObject campaignHUD;
    [SerializeField] private TMP_Text worldRoyalOrders;
    [SerializeField] private TMP_Text europeRoyalOrders;

    [Header("Europe")]
    [SerializeField]
    private GameObject europePanel;

    [SerializeField]
    private GameObject toEuropeShipsParent;

    [SerializeField]
    private GameObject fromEuropeShipsParent;

    [SerializeField]
    private List<GameObject> allShipToEuropeIcons = new List<GameObject>();

    [SerializeField]
    private List<GameObject> allShipFromEuropeIcons = new List<GameObject>();

    [SerializeField]
    private List<GameObject> allShipInEuropeIcons = new List<GameObject>();
    public List<GameObject> AllShipInEuropeIcons { get { return allShipInEuropeIcons; } }

    [SerializeField]
    private GameObject europePortShipsParent;

    [SerializeField]
    private CargoSlot[] cargoSlotsEurope; //ship's cargo hold (Europe)
    public CargoSlot[] CargoSlotsEurope { get { return cargoSlotsEurope; } }

    [SerializeField]
    private StockSlot[] stockSlotsEurope; //Europe's port slot

    [SerializeField]
    private bool inEurope;
    public bool InEurope { get { return inEurope; } }

    [SerializeField]
    private GameObject shipDragPrefab; //ship icon drag
    public GameObject ShipDragPrefab { get { return shipDragPrefab; } }

    [SerializeField]
    private GameObject purchaseShipPanel;
    public GameObject PurchaseShipPanel { get { return purchaseShipPanel; } }

    [SerializeField]
    private LandUnit curLandUnit;
    public LandUnit CurLandUnit { get { return curLandUnit; } set { curLandUnit = value; } }

    [SerializeField]
    private GameObject orderPanel;
    public GameObject OrderPanel { get { return orderPanel; } set { orderPanel = value; } }

    [SerializeField]
    private GameObject trainUnitPanel;
    public GameObject TrainUnitPanel { get { return trainUnitPanel; } }

    [SerializeField]
    private GameObject europePortUnitParent;

    [SerializeField]
    private List<GameObject> waitingLandUnitsInEuropeIcons = new List<GameObject>(); //icons of people waiting at the port
    public List<GameObject> WaitingLandUnitsInEuropeIcons { get { return waitingLandUnitsInEuropeIcons; } }

    [SerializeField]
    private UnitDrag curUnitIcon; //current land Unit icon a player has selected
    public UnitDrag CurUnitIcon { get { return curUnitIcon; } set { curUnitIcon = value; } }


    public bool IsWorldInputBlocked => IsTownOpen || inEurope || FrontierHelp.IsOpen ||
        (GameManager.instance != null && GameManager.instance.IsCombatInProgress) ||
        (FrontierOverlay.Instance != null && FrontierOverlay.Instance.IsOpen) ||
        (DialogManager.instance != null && DialogManager.instance.IsOpen);
    public static UIManager instance;
    private static readonly string[] Professions = {
        "ชาวนา", "ชาวไร่อ้อย", "ชาวไร่ยาสูบ", "ชาวไร่ฝ้าย",
        "พรานดักสัตว์", "คนตัดไม้", "คนงานเหมืองแร่", "คนงานเหมืองเงิน"
    };

    private void Awake()
    {
        instance = this;
        workshopSlots = townPanel.GetComponentsInChildren<TownWorkshopSlot>(true);
        if (warehouseViewButton != null)
            warehouseViewButton.onClick.AddListener(ToggleWarehouseView);
    }

    private void Update()
    {
        if (FrontierOverlay.Instance && FrontierOverlay.Instance.IsOpen) return;
        if (FrontierProductionGuide.Instance != null && FrontierProductionGuide.Instance.IsOpen)
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) FrontierProductionGuide.Instance.Close();
            return;
        }
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (orderPanel != null && orderPanel.activeSelf) { ToggleOrderPanel(false); return; }
            if (inEurope)
            {
                if (trainUnitPanel.activeSelf) ToggleTrainPanel(false);
                else if (purchaseShipPanel.activeSelf) TogglePurchasePanel(false);
                else ToggleEuropePanel(false);
                return;
            }
        }
        if (IsTownOpen && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (IsProfessionOpen) CancelProfession();
            else ToggleTownPanel(false);
        }
    }

    public void SetupHexSlots(Hex centerHex, Hex[] aroundHexes)
    {
        centerSlot.HexSlotInit(centerHex);
        for (int i = 0; i < areaSlots.Length; i++)
            areaSlots[i].HexSlotInit(i < aroundHexes.Length ? aroundHexes[i] : null);
    }

    public void DestroyOldUnitDrag()
    {
        foreach (var obj in allUnitDrags) if (obj != null) Destroy(obj);
        allUnitDrags.Clear();
        foreach (var obj in waitingLandUnitsInEuropeIcons) if (obj != null) Destroy(obj);
        waitingLandUnitsInEuropeIcons.Clear();
    }

    private void HideUnitWorkInTown(Hex hex)
    {
        if (hex == null) return;
        foreach (var unit in hex.UnitsInHex)
            if (unit.UnitStatus == UnitStatus.WorkInField || unit.UnitStatus == UnitStatus.WorkInTown)
                unit.gameObject.SetActive(false);
    }

    public void SetupUnitDragOutsideTown(Hex hex)
    {
        foreach (var unit in hex.UnitsInHex)
        {
            if (unit.UnitType != UnitType.Land || unit.UnitStatus != UnitStatus.None) continue;
            var obj = Instantiate(unitDragPrefab, outsideTownParent.transform);
            allUnitDrags.Add(obj);
            obj.GetComponent<UnitDrag>().UnitInit((LandUnit)unit);
        }
    }

    public void SetupUnitDragWorkingInTerrain()
    {
        foreach (var slot in areaSlots)
        {
            if (slot.Hex == null || slot.Hex.Labor == null ||
                slot.Hex.Labor.CurHex != GameManager.instance.CurTown.CurHex) continue;
            var obj = Instantiate(unitDragPrefab, slot.LaborParent);
            allUnitDrags.Add(obj);
            var drag = obj.GetComponent<UnitDrag>();
            drag.UnitInit((LandUnit)slot.Hex.Labor);
            drag.IconParent = slot.LaborParent;
            drag.WorkAtNewTerrainSlot(slot);
        }
    }

    private void RebuildWorkerIcons()
    {
        DestroyOldUnitDrag();
        SetupUnitDragOutsideTown(GameManager.instance.CurTown.CurHex);
        SetupUnitDragWorkingInTerrain();
        var town = GameManager.instance.CurTown;
        foreach (var slot in workshopSlots)
        {
            var worker = town.GetWorkshopWorker(slot.RecipeIndex);
            if (worker == null) continue;
            var icon = Instantiate(unitDragPrefab, slot.WorkerAnchor);
            allUnitDrags.Add(icon);
            icon.GetComponent<UnitDrag>().UnitInit(worker);
        }
    }

    public void ToggleTownPanel(bool show)
    {
        if (!show)
        {
            if (IsProfessionOpen) CancelProfession();
            DestroyOldUnitDrag();
            RemoveAllYieldIcons();
            DestroyAllShipIcons();
            DisableAllCargoSlots(cargoSlots);
            DeleteAllCargoDragsInSlots(cargoSlots);
            if (GameManager.instance != null && GameManager.instance.CurTown != null)
                HideUnitWorkInTown(GameManager.instance.CurTown.CurHex);
        }
        townPanel.SetActive(show);
        if (campaignHUD != null) campaignHUD.SetActive(!show && !inEurope);
    }

    public void SetupCurrentTown(Hex curHex, Hex[] aroundHexes)
    {
        CloseProfession();
        showLastProduction = false;
        SetupHexSlots(curHex, aroundHexes);
        CheckShipArriveWithPassenger(curHex);
        RebuildWorkerIcons();
        RefreshProduction();
        SetupStockSlots(curHex);
        DestroyAllShipIcons();
        SetupShipsInPort(curHex);
        SetupShipsCargoSlot(curHex);
        if (FrontierJournal.Instance) FrontierJournal.Instance.EnterTown(curHex.Town);
        UpdateMoneyText();
    }

    public void RefreshProduction()
    {
        var gm = GameManager.instance;
        if (gm == null || gm.CurTown == null || gm.ProductData == null || gm.ProductData.Length != 16) return;
        var town = gm.CurTown;
        town.RecalculateProduction();
        centerSlot.RefreshYieldDisplay();
        foreach (var slot in areaSlots) slot.RefreshYieldDisplay();
        UpdateTotalFoodIcons();
        if (townNameText != null)
            townNameText.text = town.TownName + "     " + gm.CurrentYear + "     เทิร์น " + gm.GameTurn + "     ทอง " + town.Faction.Gold;
        if (infoText != null)
            infoText.text = "ระฆัง " + town.BellNum + "\nไม้กางเขน " + town.CrossNum + "\n" + town.Faction.DisplayName;
        RefreshWarehouse(town);
        RefreshPort();
    }

    public void RefreshWarehouse(Town town)
    {
        bool history = showLastProduction && town.HasCompletedProduction;
        if (warehouseTexts != null)
            for (int i = 0; i < warehouseTexts.Length && i < YieldRules.ProductCount; i++)
                if (warehouseTexts[i] != null)
                {
                    int change = history ? town.GetLastProductionChange(i) : town.TotalYieldThisTurn[i];
                    warehouseTexts[i].text = town.Warehouse[i] + "  (" + change.ToString("+0;-0;0") + ")";
                }
        if (stockSlots != null)
            foreach (var stock in stockSlots)
                if (stock != null) stock.UpdateStockText(history);

        if (warehouseTitle != null)
            warehouseTitle.text = history ? "คลังสินค้า / ยอดสะสมและผลเทิร์นก่อน" : "คลังสินค้า / ยอดสะสมและผลคาดการณ์";
        if (warehouseViewButton != null) warehouseViewButton.interactable = town.HasCompletedProduction;
        if (warehouseViewButtonText != null)
            warehouseViewButtonText.text = history ? "ดูผลคาดการณ์" : "ดูผลเทิร์นก่อน";
        RefreshWorkshops();
    }

    private void ToggleWarehouseView()
    {
        var town = GameManager.instance.CurTown;
        if (!IsTownOpen || IsProfessionOpen || town == null || !town.HasCompletedProduction) return;
        showLastProduction = !showLastProduction;
        RefreshWarehouse(town);
    }

    private void RefreshWorkshops()
    {
        if (!IsTownOpen || GameManager.instance.CurTown == null) return;
        var town = GameManager.instance.CurTown;
        foreach (var slot in workshopSlots) slot.Refresh(town);
    }

    public void PreviewWorkshopDrop(LandUnit worker)
    {
        var town = GameManager.instance.CurTown;
        if (!IsTownOpen || town == null) return;
        foreach (var slot in workshopSlots) slot.PreviewDrop(town, worker);
    }

    public void RefreshEuropePrice(int productId)
    {
        if (inEurope && productId >= 0 && productId < stockSlotsEurope.Length)
            stockSlotsEurope[productId].RefreshEuropePrice();
    }

    public void SetupParentSpacing(int n, Transform parent, int iconWidth, int parentWidth)
    {
        var layout = parent != null ? parent.GetComponent<HorizontalLayoutGroup>() : null;
        if (layout == null) return;
        layout.spacing = n > 1 ? Mathf.Min(4, (parentWidth - iconWidth * n) / (float)(n - 1)) : 0;
    }

    public void UpdateTotalFoodIcons()
    {
        foreach (var obj in foodIconList) if (obj != null) Destroy(obj);
        foodIconList.Clear();
        int total = GameManager.instance.CurTown.TotalYieldThisTurn[0];
        if (foodText != null) foodText.text = "อาหารต่อเทิร์น " + total;
        if (foodParent == null) return;
        for (int i = 0; i < total; i++)
        {
            var obj = Instantiate(yieldIconPrefab, foodParent);
            obj.GetComponent<Image>().sprite = GameManager.instance.ProductData[0].icons[0];
            foodIconList.Add(obj);
        }
        SetupParentSpacing(total, foodParent, 64, 360);
    }

    public void RemoveAllYieldIcons()
    {
        centerSlot.RemoveYieldIcons();
        foreach (var slot in areaSlots) slot.RemoveYieldIcons();
        foreach (var obj in foodIconList) if (obj != null) Destroy(obj);
        foodIconList.Clear();
    }

    public void SelectProfession(TerrainSlot slot, UnitDrag drag)
    {
        if (IsProfessionOpen || slot == null || !slot.CanAssign(drag)) return;

        pendingWorker = drag;
        PreviewTerrain(slot);
        blockImage.SetActive(true);
        professionPanel.SetActive(true);
    }

    public void PreviewTerrain(TerrainSlot slot)
    {
        var drag = pendingWorker;
        if (!slot || !drag || !slot.CanAssign(drag)) return;
        currentSlot = slot;
        if (fieldPlanner) fieldPlanner.Present(areaSlots, slot, drag);
        var worker = drag.LandUnit;
        var products = GameManager.instance.ProductData;
        labelQuestionText.text = "เลือกงานให้" + worker.UnitName;

        if (professionContextText != null)
        {
            string terrain = TerrainName(slot.Hex);
            var previous = drag.AssignedTerrain != null ? drag.AssignedTerrain.Hex : null;
            if (previous != null && previous.Labor == worker && previous.YieldID >= 0 &&
                previous.YieldID < YieldRules.RawProductCount)
            {
                int id = previous.YieldID;
                int currentYield = YieldRules.FieldYield(previous, id, worker);
                professionContextText.text = $"{terrain}  |  งานเดิม {currentYield} {products[id].productName} ต่อเทิร์น ที่{TerrainName(previous)}";
            }
            else
            {
                string instruction = worker.UnitStatus == UnitStatus.WorkInTown
                    ? "การเลือกทรัพยากรจะย้ายคนงานออกจากโรงงาน"
                    : "เลือกทรัพยากรที่จะผลิตในแต่ละเทิร์น";
                professionContextText.text = $"{terrain}  |  {instruction}";
            }
        }

        for (int i = 0; i < YieldRules.RawProductCount; i++)
        {
            int baseline = YieldRules.NormalYield(slot.Hex, i);
            int amount = YieldRules.FieldYield(slot.Hex, i, worker);
            string role = i == 0 && slot.Hex.HexType == HexType.Ocean ? "ชาวประมง" : Professions[i];
            string yieldLine = amount > 0 ? $"{amount} {products[i].productName} ต่อเทิร์น" : "พื้นที่นี้ผลิตไม่ได้";
            if (amount > baseline) yieldLine += $"  <color=#A1DBB8>(พื้นฐาน {baseline} ×2)</color>";
            if (amount > 0 && GameManager.instance.AwaitsExport(i))
                role += "   <color=#F7D18E>ราชสำนักรอรับ</color>";
            btnYieldTexts[i].text = $"{role}\n{yieldLine}";
            bool available = amount > 0;
            btnYieldTexts[i].color = available ? new Color32(244, 235, 218, 255) : new Color32(163, 180, 181, 255);
            professionButtons[i].interactable = available;
            professionImages[i].color = available ? Color.white : new Color(1f, 1f, 1f, .48f);
            professionImages[i].sprite = products[i].IconFor(slot.Hex);
        }
    }

    private static string TerrainName(Hex hex) =>
        string.IsNullOrWhiteSpace(hex.HexName) ? "พื้นที่รอบเมือง" : hex.HexName;

    public void SelectYield(int id)
    {
        if (currentSlot == null || !currentSlot.TryAssignYield(pendingWorker, id)) return;
        if (FrontierJournal.Instance)
            FrontierJournal.Instance.Assigned(GameManager.instance.CurTown, currentSlot.Hex, pendingWorker.LandUnit, id);

        CloseProfession();
        RebuildWorkerIcons();
        RefreshProduction();
    }

    public void CancelProfession() => CloseProfession();

    private void CloseProfession()
    {
        if (blockImage != null) blockImage.SetActive(false);
        if (professionPanel != null) professionPanel.SetActive(false);
        currentSlot = null;
        pendingWorker = null;
    }

    private void RefreshPort()
    {
        if (portImages == null) return;
        var town = GameManager.instance.CurTown;
        var hexes = HexCalculator.GetHexAround(GameManager.instance.AllHexes, town.CurHex);
        hexes.Add(town.CurHex);
        int count = 0;
        foreach (var hex in hexes)
            foreach (var unit in hex.UnitsInHex)
                if (unit.UnitType == UnitType.Naval && unit.Faction == town.Faction && count < portImages.Length)
                {
                    portImages[count].sprite = unit.UnitSprite.sprite;
                    portImages[count].gameObject.SetActive(true);
                    count++;
                }
        for (int i = count; i < portImages.Length; i++) portImages[i].gameObject.SetActive(false);
        bool docked = town.CurHex.UnitsInHex.Exists(u => u.UnitType == UnitType.Naval && u.Faction == town.Faction);
        if (docked) foreach (var image in portImages) image.gameObject.SetActive(false);
        if (portText != null) portText.text = count == 0 ? "ยังไม่มีเรือใกล้เมือง" : count + " ลำใกล้เมือง";
    }
    private void SetupYieldInTerrain()
    {
        foreach (TerrainSlot terrainSlot in areaSlots)
        {
            if (terrainSlot.Hex == null)
                continue;

            if (terrainSlot.Hex.Labor != null && terrainSlot.Hex.YieldID != -1)
            {
                terrainSlot.AdjustActualYield();
            }
        }
    }
    public GameObject GenerateFoodIcon()
    {
        GameObject foodObj = Instantiate(yieldIconPrefab, foodParent);
        Image iconImg = foodObj.GetComponent<Image>();

        iconImg.sprite = GameManager.instance.ProductData[0].icons[0];

        return foodObj;
    }
    public void CheckActiveUIPanel()
    {
        if (townPanel.activeInHierarchy)
            ToggleTownPanel(false);

        if (europePanel.activeInHierarchy)
            ToggleEuropePanel(false);
    }
    public void SetupStockSlots(Hex hex)
    {
        for (int i = 0; i < stockSlots.Length; i++)
        {
            stockSlots[i].StockInit(i, hex.Town, inEurope);
        }
    }
    private void SetupShipsInPort(Hex hex)
    {
        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit.UnitType == UnitType.Naval)
            {
                GameObject unitObj = Instantiate(shipInPortPrefab, portShipsParent.transform);
                allShipIcons.Add(unitObj);

                ShipInPort shipIcon = unitObj.GetComponent<ShipInPort>();
                shipIcon.UnitInit((NavalUnit)unit, false);
            }
        }
    }
    public void SetupCargoSlot(NavalUnit ship, CargoSlot[] cargoSlots)
    {
        if (cargoSlots == cargoSlotsEurope && tradePreview) tradePreview.SelectShip(ship);
        for (int i = 0; i < cargoSlots.Length; i++)
        {
            if (i < ship.CargoHoldNum)
            {
                cargoSlots[i].gameObject.SetActive(true);
                cargoSlots[i].SlotInit(ship, i);
            }
            else
                cargoSlots[i].gameObject.SetActive(false);
        }
    }
    private void SetupShipsCargoSlot(Hex hex)
    {
        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit.UnitType == UnitType.Naval)
            {
                //first ship
                NavalUnit firstShip = unit.gameObject.GetComponent<NavalUnit>();
                SetupCargoSlot(firstShip, cargoSlots);
                UpdateCargoSlots(firstShip, cargoSlots);

                break;
            }
        }
    }
    private void SetupShipsCargoSlotEurope(List<NavalUnit> ships)
    {
        foreach (Unit unit in ships)
        {
            if (unit.UnitType == UnitType.Naval)
            {
                //first ship
                NavalUnit firstShip = unit.gameObject.GetComponent<NavalUnit>();
                SetupCargoSlot(firstShip, cargoSlotsEurope);
                UpdateCargoSlots(firstShip, cargoSlotsEurope);

                break;
            }
        }
    }
    public void SetupStockSlotsEurope()
    {
        for (int i = 0; i < stockSlotsEurope.Length; i++)
        {
            stockSlotsEurope[i].StockInitEurope(i);
        }
    }
    private void DestroyAllShipIcons()
    {
        foreach (GameObject obj in allShipIcons)
        {
            Destroy(obj);
        }
        allShipIcons.Clear();
    }
    private void DisableAllCargoSlots(CargoSlot[] cargoSlots)
    {
        foreach (CargoSlot slot in cargoSlots)
        {
            slot.gameObject.SetActive(false);
        }
    }
    public void ToggleStockDragRaycast(bool flag)
    {
        foreach (StockSlot slot in inEurope ? stockSlotsEurope : stockSlots)
        {
            slot.ToggleRayCastStockDrag(flag);
        }
    }
    private void DeleteAllCargoDragsInSlots(CargoSlot[] cargoSlots)
    {
        foreach (CargoSlot slot in cargoSlots)
        {
            if (slot.CargoDrag != null)
            {
                Destroy(slot.CargoDrag.gameObject);
                slot.CargoDrag = null;
            }
        }
    }
    public void UpdateCargoSlots(NavalUnit ship, CargoSlot[] cargoSlots) //Update icon in ship's hold
    {
        DeleteAllCargoDragsInSlots(cargoSlots);

        for (int i = 0; i < ship.CargoList.Count; i++)
        {
            GameObject cargoDragObj =
                Instantiate(cargoDragPrefab, cargoSlots[i].transform.position, Quaternion.identity, cargoSlots[i].transform);

            CargoDrag cargoDrag = cargoDragObj.GetComponent<CargoDrag>();
            cargoSlots[i].CargoDrag = cargoDrag;

            int productId = ship.CargoList[i].ProductID;
            Sprite icon = GameManager.instance.ProductData[productId].icons[0];

            cargoDrag.CargoDragInit(ship, icon, i);
        }
    }
    public void RefreshRoyalOrders()
    {
        var game = GameManager.instance;
        bool active = game != null && game.HasRoyalOrders;
        if (worldRoyalOrders != null) worldRoyalOrders.transform.parent.gameObject.SetActive(active);
        if (europeRoyalOrders != null) europeRoyalOrders.gameObject.SetActive(active);
        if (!active || (worldRoyalOrders == null && europeRoyalOrders == null)) return;

        var exports = GameManager.RoyalExportProducts;
        var quantities = new string[exports.Count];
        int distinctSold = 0;
        for (int i = 0; i < exports.Count; i++)
        {
            int id = exports[i];
            int sold = game.GetRoyalExportTotal(id);
            if (sold > 0) distinctSold++;
            quantities[i] = $"{game.ProductData[id].productName} {sold}";
        }

        string progress = distinctSold == exports.Count ? "ขายครบทุกชนิดแล้ว" : $"ขายแล้ว {distinctSold}/{exports.Count} ชนิด";
        string caption = $"<color=#F2D49D>คำสั่งพระราชา</color>   {progress}   |   อาณานิคม {game.PlayerFaction.Towns.Count}\n" +
            string.Join("   |   ", quantities);
        if (worldRoyalOrders != null) worldRoyalOrders.text = caption;
        if (europeRoyalOrders != null) europeRoyalOrders.text = caption;
    }

    public void ToggleEuropePanel(bool flag)
    {
        if (flag == false)
        {
            ToggleTrainPanel(false);
            TogglePurchasePanel(false);
            DestroyAllShipsEuropeIcons();
            DestroyOldUnitDrag();
            DeleteAllCargoDragsInSlots(cargoSlotsEurope);
            DisableAllCargoSlots(cargoSlotsEurope);
            europePanel.SetActive(false);
            inEurope = false;
        }
        else
        {
            townPanel.SetActive(false);
            europePanel.SetActive(true);
            inEurope = true;

            SetupShipsToEurope(EuropeManager.instance.ShipsToEurope);
            SetupShipsFromEurope(EuropeManager.instance.ShipsFromEurope);
            if (tradePreview) tradePreview.SelectShip(null);
            SetupShipsInEurope(EuropeManager.instance.ShipsInEurope);
            SetupShipsCargoSlotEurope(EuropeManager.instance.ShipsInEurope);
            DestroyOldUnitDrag();
            SetupUnitDragInEuropePort();
            SetupStockSlotsEurope();
            if (FrontierJournal.Instance) FrontierJournal.Instance.AtPort();
            UpdateMoneyEuropeText();
            RefreshRoyalOrders();
        }
        if (campaignHUD != null) campaignHUD.SetActive(!inEurope && !IsTownOpen);
    }
    public void CheckEuropePanel()
    {
        if (europePanel.activeInHierarchy)
            ToggleEuropePanel(false);
        else
            ToggleEuropePanel(true);
    }
    private void SetupShipsToEurope(List<ShipInTransit> shipsToEU)
    {
        foreach (ShipInTransit shipInTransit in shipsToEU)
        {
            GameObject unitObj = Instantiate(shipInPortPrefab, toEuropeShipsParent.transform);
            allShipToEuropeIcons.Add(unitObj);

            ShipInPort shipIcon = unitObj.GetComponent<ShipInPort>();
            shipIcon.UnitInit(shipInTransit.Ship, false);
            shipIcon.UpdateTurnText(shipInTransit.TurnLeft);
        }
    }
    public void DestroyShipIcons(List<GameObject> shipList)
    {
        foreach (GameObject obj in shipList)
        {
            Destroy(obj);
        }
        shipList.Clear();
    }
    private void DestroyAllShipsEuropeIcons()
    {
        DestroyShipIcons(allShipToEuropeIcons);
        DestroyShipIcons(allShipFromEuropeIcons);
        DestroyShipIcons(allShipInEuropeIcons);
    }
    public void SetupShipsInEurope(List<NavalUnit> ships)
    {
        foreach (Unit unit in ships)
        {
            if (unit.UnitType == UnitType.Naval)
            {
                GameObject unitObj = Instantiate(shipInPortPrefab, europePortShipsParent.transform);
                allShipInEuropeIcons.Add(unitObj);

                ShipInPort shipIcon = unitObj.GetComponent<ShipInPort>();
                shipIcon.UnitInit((NavalUnit)unit, true);
            }
        }
    }
    public void UpdateMoneyText()
    {
        var gm=GameManager.instance;
        if(moneyText!=null)moneyText.text=gm.PlayerFaction.Money.ToString();
        if(townNameText!=null && gm.CurTown!=null)townNameText.text=gm.CurTown.TownName+"     "+gm.Year+"     เทิร์น "+gm.GameTurn+"     ทอง "+gm.PlayerFaction.Money;
    }
    public void UpdateMoneyEuropeText()
    {
        moneyEuropeText.text = $"ทอง {GameManager.instance.PlayerFaction.Money:N0}";
    }
    private void SetupShipsFromEurope(List<ShipInTransit> shipsToEU)
    {
        foreach (ShipInTransit shipInTransit in shipsToEU)
        {
            GameObject unitObj = Instantiate(shipInPortPrefab, fromEuropeShipsParent.transform);
            allShipFromEuropeIcons.Add(unitObj);

            ShipInPort shipIcon = unitObj.GetComponent<ShipInPort>();
            shipIcon.UnitInit(shipInTransit.Ship, false);
            shipIcon.UpdateTurnText(shipInTransit.TurnLeft);
        }
    }
    public void UpdateIconsFromEuropeToNewWorld()
    {
        DestroyShipIcons(allShipFromEuropeIcons);
        SetupShipsFromEurope(EuropeManager.instance.ShipsFromEurope);

        DestroyShipIcons(AllShipInEuropeIcons);
        SetupShipsInEurope(EuropeManager.instance.ShipsInEurope);

        DeleteAllCargoDragsInSlots(cargoSlotsEurope);
        DisableAllCargoSlots(cargoSlotsEurope);
        if (tradePreview) tradePreview.SelectShip(null);
        SetupShipsCargoSlotEurope(EuropeManager.instance.ShipsInEurope);
    }
    public void ShowColonyClearLandText()
    {
        DialogManager.instance.ShowColonyClearLandText();
    }
    public void ShowColonyNotEnoughToolsText(int n)
    {
        DialogManager.instance.ShowColonyNotEnoughToolsText(n);
    }
    public void ShowColonyHasOtherTownAroundText()
    {
        DialogManager.instance.ShowColonyHasOtherTownAround();
    }
    public void SetupSelectedShipsCargoSlot(NavalUnit ship)
    {
        SetupCargoSlot(ship, cargoSlots);
        UpdateCargoSlots(ship, cargoSlots);
    }
    public void SetupSelectedShipsCargoSlotEurope(NavalUnit ship)
    {
        SetupCargoSlot(ship, cargoSlotsEurope);
        UpdateCargoSlots(ship, cargoSlotsEurope);
    }
    public void TogglePurchasePanel(bool flag)
    {
        purchaseShipPanel.SetActive(flag);
    }
    public void AddNewShipInEurope(int i)
    {
        if (!GameManager.instance.CheckShipPriceAndMoney(i))
            return;

        NavalUnit ship = GameManager.instance.GenerateHiddenShip(i);
        EuropeManager.instance.ShipsInEurope.Add(ship);

        //Hide ship game object in map01
        ship.gameObject.SetActive(false);

        GameObject unitObj = Instantiate(shipInPortPrefab, europePortShipsParent.transform);
        allShipInEuropeIcons.Add(unitObj);

        ShipInPort shipIcon = unitObj.GetComponent<ShipInPort>();
        shipIcon.UnitInit(ship, true);

        GameManager.instance.PayShipPrice(i);
        UpdateMoneyEuropeText();
        TogglePurchasePanel(false);

        SetupSelectedShipsCargoSlotEurope(ship);
    }
    public void ToggleOrderPanel(bool flag)
    {
        blockImage.SetActive(flag);
        orderPanel.SetActive(flag);
    }
    public void CheckShipArriveWithPassenger(Hex hex)
    {
        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit is not NavalUnit ship || ship.Faction != hex.Town.Faction) continue;
            ship.DisembarkPassengers();
        }
    }
    private void SwapUnitMemberInTownToTheFront(List<Unit> unitList)
    {
        if (curLandUnit == null)
            return;

        int i = unitList.IndexOf(curLandUnit);

        if (i == -1)
            return;

        Unit unit = unitList[i];

        unitList.RemoveAt(i);
        unitList.Insert(0, unit);
    }
    private void SwapUnitMemberInEuropeToTheFront(List<LandUnit> landUnitList)
    {
        if (curLandUnit == null)
            return;

        int i = landUnitList.IndexOf(curLandUnit);

        if (i == -1)
            return;

        LandUnit landUnit = landUnitList[i];

        landUnitList.RemoveAt(i);
        landUnitList.Insert(0, landUnit);
    }
    private void MoveToTheFront()
    {
        if (inEurope)
            SwapUnitMemberInEuropeToTheFront(EuropeManager.instance.LandUnitsInEurope);
        else
            SwapUnitMemberInTownToTheFront(GameManager.instance.CurTown.CurHex.UnitsInHex);
    }
    public void SetOrderForLandUnit(int i) //Map with Order Button
    {
        if (curLandUnit == null)
            return;

        switch (i)
        {
            case 0:
                curLandUnit.UnitStatus = UnitStatus.None;
                curUnitIcon.CheckStatusIcon();
                break;
            case 1:
                curLandUnit.UnitStatus = UnitStatus.ToBoard;
                if (inEurope && FrontierJournal.Instance) FrontierJournal.Instance.PassengerOrder();
                curUnitIcon.CheckStatusIcon();
                break;
            case 2:
                MoveToTheFront();
                DestroyOldUnitDrag();

                if (inEurope)
                    SetupUnitDragInEuropePort();
                else
                {
                    SetupUnitDragOutsideTown(GameManager.instance.CurTown.CurHex);
                    SetupUnitDragWorkingInTerrain();
                }
                break;
        }
        ToggleOrderPanel(false);
    }
    public void ToggleTrainPanel(bool flag)
    {
        trainUnitPanel.SetActive(flag);
    }
    public void CreateUnitDragInEuropePort(int i) //Map with Train Each Unit Button
    {
        if (!GameManager.instance.CheckLandUnitPriceAndMoney(i))
            return;

        LandUnit landUnit = GameManager.instance.GenerateHiddenLandUnit(i);
        EuropeManager.instance.LandUnitsInEurope.Add(landUnit);

        //Hide unit's game object in map01
        landUnit.gameObject.SetActive(false);

        GameObject unitObj = Instantiate(unitDragPrefab, europePortUnitParent.transform);
        waitingLandUnitsInEuropeIcons.Add(unitObj);

        UnitDrag unitDrag = unitObj.GetComponent<UnitDrag>();
        unitDrag.UnitInit(landUnit);

        GameManager.instance.PayUnitPrice(i);
        UpdateMoneyEuropeText();
        ToggleTrainPanel(false);
    }
    public void SetupUnitDragInEuropePort()
    {
        foreach (LandUnit unit in EuropeManager.instance.LandUnitsInEurope)
        {
            if (unit.UnitType == UnitType.Land)
            {
                if (unit.UnitStatus == UnitStatus.None || unit.UnitStatus == UnitStatus.ToBoard
                    || unit.UnitStatus == UnitStatus.Hidden)
                {
                    GameObject unitObj = Instantiate(unitDragPrefab, europePortUnitParent.transform);
                    waitingLandUnitsInEuropeIcons.Add(unitObj);

                    UnitDrag unitDrag = unitObj.GetComponent<UnitDrag>();
                    unitDrag.UnitInit(unit);
                    unitDrag.CheckStatusIcon();
                }
            }
        }
    }
    public void CreateRandomImmigrantsUnitDragInEuropePort(int i) //Create random immigrants to new world
    {
        LandUnit landUnit = GameManager.instance.GenerateHiddenLandUnit(i);
        EuropeManager.instance.LandUnitsInEurope.Add(landUnit);

        //Hide unit's game object in map01
        landUnit.gameObject.SetActive(false);

        GameObject unitObj = Instantiate(unitDragPrefab, europePortUnitParent.transform);
        waitingLandUnitsInEuropeIcons.Add(unitObj);

        UnitDrag unitDrag = unitObj.GetComponent<UnitDrag>();
        unitDrag.UnitInit(landUnit);
    }
}
