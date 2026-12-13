using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Scene-local log. Notifications never pause play or acquire keyboard focus.
public sealed class FrontierJournal : MonoBehaviour
{
    [SerializeField] private FrontierArt art;
    [SerializeField] private RectTransform ribbon, mapAnchor, townAnchor, portAnchor;
    [SerializeField] private GameObject content;
    [SerializeField] private Image portrait;
    [SerializeField] private TMP_Text message;
    [SerializeField] private Button earlier, latest, hide, reopen;
    [SerializeField] private GameObject workerCue;
    [SerializeField] private RectTransform fieldCue;
    [SerializeField] private TerrainSlot[] fields;

    private readonly List<(FrontierRole role, string text)> entries = new();
    private readonly HashSet<string> learned = new();
    private readonly Dictionary<Town, (int product, int forecast, int? previous)> plans = new();
    private readonly Dictionary<Town, int> tracked = new();
    private readonly Dictionary<Town, string> reports = new();
    private Town firstTown;
    private bool letterPending, letterSent, muted, sailing;
    private NavalUnit loadedShip;
    private RectTransform noteContext;
    private RectTransform Context => UI.IsTownOpen ? townAnchor : UI.InEurope ? portAnchor : mapAnchor;
    private int cursor = -1, active = -1;
    private RectTransform destination;
    private TerrainSlot suggested;
    private GameManager Game => GameManager.instance;
    private UIManager UI => UIManager.instance;
    public static FrontierJournal Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
        earlier.onClick.AddListener(() => Read(cursor - 1));
        latest.onClick.AddListener(() => Read(entries.Count - 1));
        hide.onClick.AddListener(() => { muted = true; Display(); });
        reopen.onClick.AddListener(() => { muted = false; Read(entries.Count - 1); });
    }

    private void OnDestroy() { if (Instance == this) Instance = null; }

    private void LateUpdate()
    {
        if (!Game || !UI) return;
        var overlay = FrontierOverlay.Instance;
        bool busy = !Game.PlayerTurn || Game.IsCombatInProgress || FrontierHelp.IsOpen ||
            UI.IsProfessionOpen || UI.OrderPanel.activeSelf || UI.TrainUnitPanel.activeSelf ||
            UI.PurchaseShipPanel.activeSelf || (overlay && overlay.IsOpen) ||
            (DialogManager.instance && DialogManager.instance.IsOpen) ||
            (FrontierProductionGuide.Instance && FrontierProductionGuide.Instance.IsOpen);

        // Town construction resolves while AI factions are still moving. Wait for control.
        if (!busy && overlay && !UI.IsTownOpen && firstTown)
        {
            var town = firstTown;
            firstTown = null;
            if (town.Faction == Game.PlayerFaction)
                busy = overlay.ShowStoryOnce(FrontierStory.FirstColony,
                    () => { if (town && town.Faction == Game.PlayerFaction) Game.SetupCurrentTown(town); },
                    () => Note(FrontierRole.ColonyAdviser, "ที่ปรึกษา", "คลิกเมืองเมื่อท่านพร้อมจัดงานให้ชาวเมือง"));
        }
        if (!busy && overlay && letterPending && !UI.IsTownOpen)
        {
            letterPending = false;
            letterSent = true;
            const string text = "น้ำตาล ยาสูบ และฝ้ายมาถึงครบแล้ว กัปตัน เมืองของท่านเปิดเส้นทางค้าขายกับยุโรปสำเร็จ";
            Note(FrontierRole.RoyalCourt, "พระราชา", text);
            overlay.ShowDialog(FrontierRole.RoyalCourt, "จดหมายจากราชสำนัก", text, "รับพระราชสาส์น");
            busy = true;
        }
        var anchor = Context;
        if (anchor != destination)
        {
            destination = anchor;
            ribbon.SetParent(anchor, false);
            ribbon.anchoredPosition = Vector2.zero;
            if (noteContext != anchor) cursor = -1;
            if (anchor == mapAnchor && loadedShip)
            {
                if (loadedShip.CurHex && loadedShip.CargoList.Count > 0)
                    Tip("east", FrontierRole.NavalOfficer, "นายเรือ", "นำเรือบรรทุกไปขอบขวาของแผนที่ แล้วเลือกเดินทางไปยุโรป");
                loadedShip = null;
            }
            Display();
        }
        bool visible = !busy && entries.Count > 0;
        if (ribbon.gameObject.activeSelf != visible) ribbon.gameObject.SetActive(visible);
        bool cue = visible && !muted && UI.IsTownOpen && suggested && cursor == active;
        if (workerCue.activeSelf != cue) workerCue.SetActive(cue);
        if (fieldCue.gameObject.activeSelf != cue) fieldCue.gameObject.SetActive(cue);
    }

    private void Display()
    {
        bool show = !muted && cursor >= 0;
        content.SetActive(show);
        reopen.gameObject.SetActive(!show && entries.Count > 0);
        if (!show) return;
        var entry = entries[cursor];
        portrait.sprite = art.portraits[(int)entry.role];
        message.text = entry.text;
        earlier.interactable = cursor > 0;
        latest.interactable = cursor < entries.Count - 1;
    }

    private void Read(int index)
    {
        if (index < 0 || index >= entries.Count) return;
        cursor = index;
        Display();
    }

    private void Note(FrontierRole role, string author, string text, bool announce = true)
    {
        if (entries.Count == 64)
        {
            entries.RemoveAt(0);
            if (cursor >= 0) cursor = Mathf.Max(0, cursor - 1);
            active--;
        }
        entries.Add((role, $"<color=#F5CD84>{author}  ·  เทิร์น {Game.GameTurn}</color>   {text}"));
        if (announce)
        {
            noteContext = Context;
            suggested = null;
            active = cursor = entries.Count - 1;
        }
        Display();
    }

    private void Tip(string key, FrontierRole role, string author, string text)
    {
        if (learned.Add(key)) Note(role, author, text);
    }

    private string NameOf(int id) => Game.ProductData[id].productName;

    public void Depart()
    {
        sailing = true;
        Tip("west", FrontierRole.NavalOfficer, "นายเรือ", "ยังไม่เห็นฝั่ง ลองคลิกขวาที่ช่องทะเลทางซ้ายเพื่อสำรวจ");
    }

    public void Moved(Unit unit)
    {
        if (unit.Faction != Game.PlayerFaction || unit.CurHex == null) return;
        if (sailing && unit is NavalUnit && active == 0)
        {
            sailing = false;
            active = cursor = -1;
            Display();
        }
        if (!Game.FirstTimeMakeLandfall || unit is not LandUnit pioneer || pioneer.LandUnitType != LandUnitType.HardyPioneers ||
            pioneer.CurHex.HasTown || pioneer.CurHex.HexType == HexType.Ocean) return;
        var hex = pioneer.CurHex;
        string advice;
        if (hex.HexType == HexType.Mountains || Game.CheckIfAroundHexHasTown(hex))
            advice = "ที่นี่ตั้งเมืองไม่ได้ ลองหาที่โล่งห่างจากเมืองอื่น";
        else if (hex.HasForest && hex.HexType == HexType.Hills)
            advice = "เนินป่านี้ถางไม่ได้ ลองหาพื้นที่โล่ง";
        else if (hex.HasForest && pioneer.ToolsNum >= 20)
            advice = $"มีเครื่องมือ {pioneer.ToolsNum} ชิ้น ถางป่าใช้ 20 (P) ตั้งเมืองใช้อีก 20 (B) หรือหาที่โล่ง";
        else if (pioneer.ToolsNum < 20)
            advice = "ข้าต้องมีเครื่องมืออย่างน้อย 20 ชิ้นจึงจะถางป่าหรือตั้งเมืองได้";
        else advice = "ที่นี่ตั้งเมืองได้ กด B แล้วจบเทิร์น หรือสำรวจทำเลอื่นก่อน";
        Tip("site:" + advice, FrontierRole.ColonyAdviser, "นักบุกเบิก", advice);
    }

    public void Founded(Town town)
    {
        if (town.Faction.Towns.Count == 1) firstTown = town;
        CheckOrders();
    }

    private void CheckOrders()
    {
        if (letterSent || !Game.HasRoyalOrders || Game.PlayerFaction.Towns.Count == 0) return;
        foreach (int id in GameManager.RoyalExportProducts)
            if (Game.GetRoyalExportTotal(id) <= 0) return;
        letterPending = true;
    }

    public void EnterTown(Town town)
    {
        suggested = null;
        if (reports.Remove(town, out string report))
            Note(FrontierRole.ColonyAdviser, "ผู้ดูแลเมือง", report + " • ดูรายละเอียดที่คลัง");
        if (Shipping(town)) return;
        if (tracked.ContainsKey(town)) return;
        bool idle = town.CurHex.UnitsInHex.Exists(u => u is LandUnit && u.Faction == town.Faction && u.UnitStatus == UnitStatus.None);
        if (!idle)
        {
            Tip("empty", FrontierRole.ColonyAdviser, "ที่ปรึกษา", "ยังไม่มีคนว่าง ลองย้ายคนงานเดิมหรือนำผู้โดยสารมาขึ้นฝั่ง");
            return;
        }
        TerrainSlot best = null;
        int bestId = -1, score = 0;
        foreach (var field in fields)
        {
            if (!field.Hex || field.Hex.Labor) continue;
            for (int id = 0; id < YieldRules.RawProductCount; id++)
            {
                int amount = field.NormalYield[id];
                if (amount <= 0) continue;
                int priority = amount + (Game.AwaitsExport(id) ? 100 : id == 0 ? 50 : 0);
                if (priority <= score) continue;
                best = field;
                bestId = id;
                score = priority;
            }
        }
        if (!best)
        {
            Note(FrontierRole.ColonyAdviser, "ที่ปรึกษา", "ยังไม่มีพื้นที่ว่างที่ผลิตได้ ลองจัดคนเข้าโรงตีเหล็กหรือย้ายคนงานเดิม");
            return;
        }
        string goal = Game.AwaitsExport(bestId) ? $"ราชสำนักรอ{NameOf(bestId)}" : $"เมืองต้องการ{NameOf(bestId)}";
        Note(FrontierRole.ColonyAdviser, "ที่ปรึกษา", $"{goal} ลากคนว่างไปช่องที่ชี้ หรือเลือกทำเลอื่นได้");
        suggested = best;
        fieldCue.SetParent(best.transform, false);
        fieldCue.anchoredPosition = Vector2.zero;
    }

    public void Assigned(Town town, Hex hex, LandUnit worker, int id)
    {
        tracked[town] = id;
        int normal = YieldRules.NormalYield(hex, id);
        int actual = YieldRules.FieldYield(hex, id, worker);
        string text = actual > normal
            ? $"งานนี้ข้าถนัด! ช่องนี้ให้{NameOf(id)} {normal} × 2 = {actual} หน่วย ลองจบเทิร์นแล้วดูคลัง"
            : $"ช่องนี้ให้{NameOf(id)} {actual} หน่วย ออกจากเมืองแล้วจบเทิร์นเพื่อเก็บผลผลิต";
        Note(FrontierRole.ColonyAdviser, worker.UnitName, text);
    }

    public void Workshop(Town town, int index)
    {
        var recipe = Town.WorkshopRecipes[index];
        tracked[town] = recipe.Output;
        int need = town.GetMissingWorkshopInput(index);
        bool local = recipe.Input == 6 && System.Array.Exists(fields, slot => slot.Hex && slot.NormalYield[6] > 0);
        string source = local ? "จัดคนไปหาแร่รอบเมือง" : recipe.Input == 14 ? "ลองผลิตที่โรงตีเหล็กก่อน" : "ลองซื้อจากยุโรป";
        string text = need > 0 ? $"ยังขาด{recipe.InputName} {need} หน่วย {source}"
            : $"วัตถุดิบพร้อมแล้ว เทิร์นนี้เราทำ{recipe.OutputName}ได้ {town.GetWorkshopBatches(index)} หน่วย";
        Note(FrontierRole.ColonyAdviser, "ช่างประจำเมือง", text);
    }

    public void BeforeTurn()
    {
        plans.Clear();
        foreach (var town in Game.PlayerFaction.Towns)
        {
            if (!town || !tracked.TryGetValue(town, out int id)) continue;
            town.RecalculateProduction();
            plans[town] = (id, town.TotalYieldThisTurn[id], town.HasCompletedProduction ? town.GetLastProductionChange(id) : (int?)null);
        }
    }

    public void AfterTurn()
    {
        foreach (var pair in plans)
        {
            var town = pair.Key;
            if (!town || town.Faction != Game.PlayerFaction) continue;
            var (id, forecast, previous) = pair.Value;
            int actual = town.GetLastProductionChange(id);
            string report = $"{town.TownName} • {NameOf(id)}สุทธิ คาด {forecast} ได้จริง {actual}";
            if (previous.HasValue)
            {
                int delta = actual - previous.Value;
                report += delta == 0 ? " • เท่าเทิร์นก่อน" : $" • เทียบเทิร์นก่อน {delta:+0;-0}";
            }
            reports[town] = report;
            Note(FrontierRole.ColonyAdviser, "ผู้ดูแลเมือง", report, learned.Add("report:" + town.TownName + ":" + id));
        }
        plans.Clear();
        foreach (var town in Game.PlayerFaction.Towns)
        {
            if (!town) continue;
            foreach (int id in GameManager.RoyalExportProducts)
                if (town.Warehouse[id] > 0 && Game.GetRoyalExportTotal(id) == 0)
                    Tip("export:" + id, FrontierRole.NavalOfficer, "นายท่า", $"{town.TownName} มี{NameOf(id)}พร้อมส่ง เปิดเมืองเพื่อเตรียมเรือ");
        }
    }

    private bool Shipping(Town town)
    {
        foreach (int id in GameManager.RoyalExportProducts)
        {
            if (town.Warehouse[id] <= 0 || Game.GetRoyalExportTotal(id) > 0) continue;
            var ship = town.CurHex.UnitsInHex.Find(u => u is NavalUnit && u.Faction == town.Faction) as NavalUnit;
            string action = !ship ? "นำเรือเข้าช่องเมืองเพื่อรับสินค้า"
                : HasSpace(ship, id) ? "เลือกเรือแล้วลากสินค้าจากคลังลงเรือ" : "เรือเต็มแล้ว ขนของลงหรือเลือกเรือลำอื่น";
            Note(FrontierRole.NavalOfficer, "นายท่า", $"{NameOf(id)}พร้อมส่ง {town.Warehouse[id]} หน่วย {action}");
            return true;
        }
        return false;
    }

    private static bool HasSpace(NavalUnit ship, int id) =>
        ship.Passengers.Count + ship.CargoList.Count < ship.CargoHoldNum ||
        ship.CargoList.Exists(c => c.ProductID == id && c.Quantity < 100);

    public void Loaded(NavalUnit ship, int id, int quantity)
    {
        if (quantity <= 0)
        {
            Note(FrontierRole.NavalOfficer, "นายท่า", HasSpace(ship, id) ? "ลองช่องว่างหรือช่องที่เก็บสินค้าชนิดเดียวกัน" : "เรือเต็มแล้ว ลองขนของลงก่อน");
            return;
        }
        loadedShip = ship;
        Note(FrontierRole.NavalOfficer, "นายท่า", $"รับ{NameOf(id)} {quantity} หน่วยแล้ว ปิดหน้าเมืองแล้วนำเรือไปทางขวาสุดเพื่อกลับยุโรป");
    }

    public void Arrived(NavalUnit ship)
    {
        if (ship.CargoList.Count != 0)
            Note(FrontierRole.TradeAdviser, "พ่อค้า", $"{ship.UnitName} เข้าเทียบท่าแล้ว เปิดยุโรปเพื่อขายสินค้า");
    }

    public void AtPort()
    {
        var port = EuropeManager.instance;
        if (port.ShipsInEurope.Exists(s => s.CargoList.Count > 0))
            Note(FrontierRole.TradeAdviser, "พ่อค้า", "เลือกเรือที่บรรทุกสินค้า ลากของไปยังสินค้าชนิดเดียวกันในตลาด ราคาซ้ายคือราคารับซื้อ");
        else if (port.LandUnitsInEurope.Count > 0)
            Note(FrontierRole.NavalOfficer, "นายท่า", "คลิกขวาที่ผู้โดยสารเพื่อสั่งขึ้นเรือ แล้วลากเรือไปช่องโลกใหม่ คนกับสินค้าใช้พื้นที่ร่วมกัน");
        else if (port.ShipsInEurope.Count > 0)
            Note(FrontierRole.TradeAdviser, "พ่อค้า", "เลือกเรือแล้วลากสินค้าลงเรือ ราคาขวาคือราคาที่ท่านต้องจ่าย");
        else Note(FrontierRole.NavalOfficer, "นายท่า", "ยังไม่มีเรือในท่า ลองซื้อเรือหรือนำเรือไปขอบขวาของแผนที่โลกใหม่");
    }

    public void Departed(int remaining)
    {
        string text = remaining > 0 ? $"เรือออกแล้ว ยังมีผู้โดยสารรออีก {remaining} คน ลองส่งเรือมารับเพิ่ม" :
            "เรือออกจากยุโรปแล้ว เมื่อถึงโลกใหม่ให้นำเรือเข้าช่องเมืองเพื่อส่งคนและสินค้า";
        Note(FrontierRole.NavalOfficer, "นายท่า", text);
    }

    public void PassengerOrder()
    {
        var port = EuropeManager.instance;
        int waiting = port.WaitingPassengers;
        bool fits = port.ShipsInEurope.Exists(s => s.FreeHolds >= waiting);
        Note(FrontierRole.NavalOfficer, "นายท่า", fits ? $"ผู้โดยสารรอ {waiting} คน ลากเรือที่มีที่พอไปช่องโลกใหม่" :
            $"ผู้โดยสารรอ {waiting} คน ไม่มีเรือลำเดียวที่รับได้ครบ ลองขนของลงหรือแบ่งเที่ยว");
    }

    public void Sold(int id, int amount, int bid, int nextBid)
    {
        string price = nextBid == bid ? "ราคารับซื้อยังเท่าเดิม" : $"ของในตลาดเพิ่ม ราคารับซื้อเปลี่ยนจาก {bid} เป็น {nextBid} ทอง";
        string receipt = $"ขาย{NameOf(id)} {amount} หน่วย ได้ {amount * bid:N0} ทอง";
        Note(FrontierRole.TradeAdviser, "พ่อค้า", receipt + " • " + price);
        if (FrontierOverlay.Instance)
            FrontierOverlay.Instance.ShowStoryOnce(FrontierStory.FirstEuropeSale, body: receipt + " • " + price);
        CheckOrders();
    }

    public void Scout()
    {
        Note(FrontierRole.Scout, "หน่วยลาดตระเวน", "กด Tab เลือกผู้โดยสาร แล้วคลิกขวาที่ช่องชายฝั่งติดเรือเพื่อขึ้นบก");
    }

    public void Landfall()
    {
        Note(FrontierRole.ColonyAdviser, "ที่ปรึกษา", "เลือกนักบุกเบิก ถ้ามีป่าใช้ P แล้วจบเทิร์น เมื่อลานโล่งใช้ B แล้วจบเทิร์นเพื่อตั้งเมือง");
    }

    public void Market(int up, int down, string product, int bid, int ask)
    {
        Note(FrontierRole.TradeAdviser, "ข่าวตลาด", $"ขึ้น {up} ชนิด ลง {down} ชนิด • {product} ขาย {bid} ซื้อ {ask} ทอง", false);
    }

    public void Immigrant(string profession)
    {
        Note(FrontierRole.Missionary, "จดหมายจากยุโรป", $"ข้าเป็น{profession} อยากเริ่มชีวิตใหม่ เปิดยุโรปเพื่อรับข้าที่ท่าเรือ");
    }

    public void Treaty(string nation, bool peace)
    {
        Note(FrontierRole.RoyalCourt, "ราชสำนัก", peace ? $"เราตกลงอยู่ร่วมกับฝ่าย{nation}อย่างสันติแล้ว" : $"การเจรจาล้มเหลว ขณะนี้เราอยู่ในสงครามกับฝ่าย{nation}");
    }
}
