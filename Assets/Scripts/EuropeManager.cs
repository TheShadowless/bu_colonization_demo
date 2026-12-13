using UnityEngine;
using System.Collections.Generic;

public class EuropeManager : MonoBehaviour
{
    private const int EUROPE_DISTANCE = 3;

    [SerializeField] //Ships To Europe
    private List<ShipInTransit> shipsToEurope = new List<ShipInTransit>();
    public List<ShipInTransit> ShipsToEurope { get { return shipsToEurope; } set { shipsToEurope = value; } }

    [SerializeField] //Ships From Europe
    private List<ShipInTransit> shipsFromEurope = new List<ShipInTransit>();
    public List<ShipInTransit> ShipsFromEurope { get { return shipsFromEurope; } set { shipsFromEurope = value; } }

    [SerializeField]
    private List<NavalUnit> shipsInEurope = new List<NavalUnit>();
    public List<NavalUnit> ShipsInEurope { get { return shipsInEurope; } set { shipsInEurope = value; } }

    [SerializeField]
    private EUStock[] europeStocks = new EUStock[16];
    public EUStock[] EuropeStocks { get { return europeStocks; } set { europeStocks = value; } }

    [SerializeField]
    private NavalUnit curShip;
    public NavalUnit CurShip { get { return curShip; } set { curShip = value; } }

    [SerializeField]
    private List<LandUnit> landUnitsInEurope = new List<LandUnit>(); //people waiting at the port
    public List<LandUnit> LandUnitsInEurope { get { return landUnitsInEurope; } set { landUnitsInEurope = value; } }

    private const int NormalStock = 500;
    private const int StockPerPriceStep = 100;

    public static EuropeManager instance;

    void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitStartPrice();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void InitStartPrice()
    {
        GameManager gameMgr = GameManager.instance;

        for (int i = 0; i < europeStocks.Length; i++)
        {
            europeStocks[i] =
                new EUStock(i,
                gameMgr.ProductData[i].startBid, gameMgr.ProductData[i].startAsk,
                NormalStock);
        }
    }

    public void QuestionGoToEurope(NavalUnit ship)
    {
        curShip = ship;
        DialogManager.instance.GoToEuropeQuestion();
    }

    public void AllowToGoToEurope()
    {
        if (curShip == null || curShip.CurHex == null) return;
        shipsToEurope.Add(new ShipInTransit(curShip, EUROPE_DISTANCE));
        GameManager.instance.LeaveSeenFogAroundUnit(curShip);
        curShip.LeaveMap();
        curShip = null;
    }

    public void UpdateShipInTransitTurn()
    {
        //To Europe
        List<ShipInTransit> shipsReachEurope = new List<ShipInTransit>();

        foreach (ShipInTransit shipInTransit in shipsToEurope)
        {
            if (shipInTransit.TurnLeft == 1)
            {
                shipsInEurope.Add(shipInTransit.Ship);
                if (FrontierJournal.Instance) FrontierJournal.Instance.Arrived(shipInTransit.Ship);
                shipsReachEurope.Add(shipInTransit);

                //Passenger arrives Europe
                landUnitsInEurope.AddRange(shipInTransit.Ship.DisembarkPassengers());
            }
            else
            {
                shipInTransit.TurnLeft--;
                if (shipInTransit.TurnLeft < 1)
                    shipInTransit.TurnLeft = 1;
            }
        }
        //Remove from Transit
        foreach (ShipInTransit shipReachEU in shipsReachEurope)
        {
            if (shipsToEurope.Contains(shipReachEU))
                shipsToEurope.Remove(shipReachEU);
        }
        shipsReachEurope.Clear();

        //--------------

        //From Europe
        List<ShipInTransit> shipsReachNewWorld = new List<ShipInTransit>();

        foreach (ShipInTransit shipInTransit in shipsFromEurope)
        {
            if (shipInTransit.TurnLeft == 1)
            {
                NavalUnit ship = shipInTransit.Ship;

                //Show up in Map01
                GameManager.instance.ReceiveReturningShip(ship);
                shipsReachNewWorld.Add(shipInTransit);
            }
            else
            {
                shipInTransit.TurnLeft--;
                if (shipInTransit.TurnLeft < 1)
                    shipInTransit.TurnLeft = 1;
            }
        }
        //Remove from Transit
        foreach (ShipInTransit shipReachNW in shipsReachNewWorld)
        {
            if (shipsFromEurope.Contains(shipReachNW))
                shipsFromEurope.Remove(shipReachNW);
        }
        shipsReachEurope.Clear();
    }

    public (int bid, int ask) PricesAt(int i, int quantity)
    {
        var product = GameManager.instance.ProductData[i];
        int adjustment = (NormalStock - quantity) / StockPerPriceStep;
        return EUStock.LimitPrices(product.startBid + adjustment, product.startAsk + adjustment);
    }

    public int UpdateEuropePrice(int i)
    {
        var stock = europeStocks[i];
        var price = PricesAt(i, stock.Quantity);
        int previousBid = stock.BidPrice;
        int previousAsk = stock.AskPrice;
        stock.SetPrices(price.bid, price.ask);
        int change = stock.AskPrice - previousAsk;
        if (change == 0) change = stock.BidPrice - previousBid;
        if (change != 0) UIManager.instance.RefreshEuropePrice(i);
        return change;
    }

    public void AllowToGoToNewWorld(NavalUnit ship)
    {
        if (!shipsInEurope.Remove(ship)) return;
        ship.LeaveMap();
        shipsFromEurope.Add(new ShipInTransit(ship, EUROPE_DISTANCE));
        UIManager.instance.UpdateIconsFromEuropeToNewWorld();
    }

    private static bool ReadyToBoard(LandUnit unit) =>
        unit.UnitType == UnitType.Land && unit.UnitStatus == UnitStatus.ToBoard;

    public int WaitingPassengers
    {
        get
        {
            int count = 0;
            foreach (var unit in landUnitsInEurope)
                if (ReadyToBoard(unit)) count++;
            return count;
        }
    }

    public void CheckIfPassengerInEuropeReadyToBoardShip(NavalUnit ship)
    {
        List<LandUnit> unitsToRemove = new List<LandUnit>();

        foreach (LandUnit landUnit in landUnitsInEurope)
        {
            if (ReadyToBoard(landUnit))
            {
                if (ship.FreeHolds > 0)
                {
                    landUnit.BoardingShip(ship);
                    landUnit.gameObject.SetActive(false);
                    unitsToRemove.Add(landUnit);
                }
            }
        }

        foreach (LandUnit unit in unitsToRemove)
            landUnitsInEurope.Remove(unit);
    }

    public void ConsumeEUStock()
    {
        int increased = 0;
        int decreased = 0;
        int largestChange = 0;
        int largestChangeProduct = -1;
        for (int i = 0; i < europeStocks.Length; i++)
        {
            europeStocks[i].UpdateQuantity(-Random.Range(1, 26));
            int change = UpdateEuropePrice(i);
            if (change > 0) increased++;
            if (change < 0) decreased++;
            if (Mathf.Abs(change) <= Mathf.Abs(largestChange)) continue;
            largestChange = change;
            largestChangeProduct = i;
        }

        if (largestChangeProduct < 0) return;

        string product = GameManager.instance.ProductData[largestChangeProduct].productName;
        var stock = europeStocks[largestChangeProduct];
        DialogManager.instance.ShowMarketSummary(increased, decreased, product, stock.BidPrice, stock.AskPrice);
    }

    public void RandomImmigrantsToNewWorld()
    {
        int n = Random.Range(0, 100);

        if (n < 10)
        {
            int max = GameManager.instance.LandUnitData.Length;
            int id = Random.Range(0, max);
            if (id == 3 || id == 4)//Indian
                return;
            UIManager.instance.CreateRandomImmigrantsUnitDragInEuropePort(id);
            DialogManager.instance.ImmigrantsNotification(id);
        }
    }
}
