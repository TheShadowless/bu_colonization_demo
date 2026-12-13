using TMPro;
using UnityEngine;

/// <summary>Display a quote for one drag, before StockDrag reserves the stock.</summary>
public sealed class TradePreview : MonoBehaviour
{
    [SerializeField] private TMP_Text line;
    private NavalUnit ship;
    private bool dragging;
    private int quotedPrice;
    private const string Help = "ชี้สินค้าเพื่อดูงบและพื้นที่เรือ   •   ลากของจากเรือเพื่อดูรายได้ก่อนขาย";

    public void SelectShip(NavalUnit selected)
    {
        ship = selected;
        dragging = false;
        line.text = Help;
    }

    public void ClearHover()
    {
        if (!dragging) line.text = Help;
    }

    public void Buy(int id, bool beginDrag)
    {
        if (dragging) return;
        dragging = beginDrag;
        var game = GameManager.instance;
        var market = EuropeManager.instance;
        var stock = market.EuropeStocks[id];
        int money = game.PlayerFaction.Money;
        quotedPrice = stock.AskPrice;
        string name = game.ProductData[id].productName;
        string price = $"<color=#F7D18E>{name}  •  ซื้อหน่วยละ {quotedPrice} ทอง</color>     ";
        if (!ship || !market.ShipsInEurope.Contains(ship))
        {
            line.text = price + "เลือกเรือในท่าก่อนรับสินค้า";
            return;
        }

        int space = 0, bestHold = -1;
        for (int i = 0; i < ship.CargoHoldNum; i++)
        {
            int available = ship.CargoSpace(i, id);
            if (available <= space) continue;
            space = available;
            bestHold = i;
        }
        int count = Mathf.Min(space, Mathf.Min(stock.Quantity, money / quotedPrice));
        if (count <= 0)
        {
            line.text = price + (stock.Quantity <= 0 ? "ตลาดไม่มีสินค้าชนิดนี้เหลือ" :
                space == 0 ? "เรือไม่มีที่สำหรับสินค้านี้ ลองขนของลงก่อน" : $"ยังขาดอีก {quotedPrice - money} ทองสำหรับ 1 หน่วย");
            return;
        }
        int cost = count * quotedPrice;
        int next = market.PricesAt(id, stock.Quantity - count).ask;
        string change = next == quotedPrice ? "" : $"   •   หลังซื้อราคา {next} ทอง";
        line.text = price + $"ช่องที่ {bestHold + 1} ซื้อได้สูงสุด {count} หน่วย   •   จ่าย {cost:N0} ทอง   •   เหลือ {money - cost:N0} ทอง" + change;
    }

    public void FinishPurchase(int id, int amount)
    {
        dragging = false;
        if (amount <= 0) { line.text = Help; return; }
        var game = GameManager.instance;
        line.text = $"ซื้อ{game.ProductData[id].productName} {amount} หน่วย   •   จ่าย {amount * quotedPrice:N0} ทอง   •   เหลือ {game.PlayerFaction.Money:N0} ทอง";
    }

    public void Sell(int id, int amount)
    {
        dragging = true;
        var market = EuropeManager.instance;
        var stock = market.EuropeStocks[id];
        int bid = stock.BidPrice;
        int next = market.PricesAt(id, stock.Quantity + amount).bid;
        string effect = next < bid ? $"ของในตลาดเพิ่ม ราคารับซื้อจะลดจาก {bid} เป็น {next} ทอง" : "ราคารับซื้อคงเดิม";
        string product = GameManager.instance.ProductData[id].productName;
        string value = bid == 0 ? "<color=#FFBAA2>ขายแล้วไม่ได้ทอง</color>" : $"รับ {amount * bid:N0} ทอง";
        line.text = $"ขาย{product} {amount} หน่วย   •   {value}   •   {effect}   •   วางที่{product}ในตลาดเพื่อขาย";
    }

    public void Departure(NavalUnit vessel)
    {
        dragging = true;
        int waiting = EuropeManager.instance.WaitingPassengers;
        int boarding = Mathf.Min(waiting, vessel.FreeHolds);
        string result = waiting > boarding
            ? $"<color=#FFBAA2>จะเหลือที่ท่า {waiting - boarding} คน ลองขนของลงหรือแบ่งเที่ยว</color>"
            : waiting > 0 ? "รับผู้โดยสารได้ครบ" : "คลิกขวาที่คนในท่าเพื่อสั่งขึ้นเรือ";
        line.text = $"{vessel.UnitName}   •   ว่าง {vessel.FreeHolds} จาก {vessel.CargoHoldNum} ช่อง   •   รับได้ {boarding} จาก {waiting} คนที่รอ   •   {result}";
    }

    public void EndDrag()
    {
        dragging = false;
        line.text = Help;
    }
}
