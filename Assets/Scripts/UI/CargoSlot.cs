using UnityEngine;
using UnityEngine.EventSystems;

public class CargoSlot : MonoBehaviour, IDropHandler
{
    [SerializeField]
    private NavalUnit ship;

    [SerializeField]
    private int holdId;

    [SerializeField]
    private CargoDrag cargoDrag;
    public CargoDrag CargoDrag { get { return cargoDrag; } set { cargoDrag = value; } }

    [SerializeField]
    private UIManager uiMgr;

    [SerializeField]
    private GameManager gameMgr;

    [SerializeField]
    private EuropeManager EUMgr;

    void Awake()
    {
        uiMgr = UIManager.instance;
        gameMgr = GameManager.instance;
        EUMgr = EuropeManager.instance;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SlotInit(NavalUnit ship, int holdId)
    {
        this.ship = ship;
        this.holdId = holdId;
    }

    public void OnDrop(PointerEventData eventData)
    {
        //Debug.Log($"Drop on Slot:{holdId}");

        if (ship == null || eventData.pointerDrag == null) return;
        if (ship.CargoList.Count > holdId)//there's something in this hold
        {
            if (ship.CargoList[holdId].Quantity >= 100)
                return;
        }
        GameObject obj = eventData.pointerDrag;
        StockDrag stockDrag = obj.GetComponent<StockDrag>();

        if (stockDrag == null)
            return;

        /*cargoDrag.IconParent = transform;
        cargoObj.transform.position = transform.position;*/

        if (stockDrag.Cargo == null || stockDrag.Cargo.Quantity <= 0) return;
        int requested = stockDrag.Cargo.Quantity;
        int askPrice = 0;
        if (uiMgr.InEurope)
        {
            askPrice = EUMgr.EuropeStocks[stockDrag.Cargo.ProductID].AskPrice;
            requested = Mathf.Min(requested, gameMgr.PlayerFaction.Money / askPrice);
        }
        if (requested <= 0) return;
        int cargoLeft = ship.AddCargo(holdId, new Cargo(stockDrag.Cargo.ProductID, requested));
        int accepted = requested - cargoLeft;
        stockDrag.Cargo.Quantity -= accepted;
        
        if (uiMgr.InEurope)
        {
            uiMgr.UpdateCargoSlots(ship, uiMgr.CargoSlotsEurope);
            //Buy from market
            gameMgr.PlayerFaction.Money -= accepted * askPrice;

            uiMgr.UpdateMoneyEuropeText();

        }
        else
        {
            uiMgr.UpdateCargoSlots(ship, uiMgr.CargoSlots);
            if (FrontierJournal.Instance) FrontierJournal.Instance.Loaded(ship, stockDrag.Cargo.ProductID, accepted);
        }

    }
}
