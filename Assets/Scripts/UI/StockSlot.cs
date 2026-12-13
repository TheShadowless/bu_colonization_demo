using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;

public class StockSlot : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    private Town town;

    [SerializeField]
    private int productId;
    public int ProductId { get { return productId; } }

    [SerializeField]
    private int quantity;
    public int Quantity { get { return quantity; } set { quantity = value; } }

    [SerializeField]
    private TMP_Text stockText;
    public TMP_Text StockText { get { return stockText; } set { stockText = value; } }
    [SerializeField] private TMP_Text marketProductName;
    [SerializeField] private TMP_Text turnChangeText;
    public TMP_Text TurnChangeText => turnChangeText;

    private static readonly Color SurplusColor = new Color32(161, 219, 184, 255);
    private static readonly Color ConsumptionColor = new Color32(255, 184, 161, 255);
    private static readonly Color NoChangeColor = new Color32(170, 187, 194, 255);

    [SerializeField]
    private Image image;
    public Image Image { get { return image; } }

    [SerializeField]
    private StockDrag stockDrag;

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

    public void OnDrop(PointerEventData eventData)
    {
        GameObject obj = eventData.pointerDrag;
        if (obj == null) return;
        CargoDrag cargoDrag = obj.GetComponent<CargoDrag>();

        if (cargoDrag == null || cargoDrag.Cargo == null || cargoDrag.Cargo.Quantity <= 0)
            return;

        if (cargoDrag.Cargo.ProductID != productId)
            return;

        int sold = cargoDrag.Cargo.Quantity;
        UpdateQuantityStock(sold);

        cargoDrag.RemoveCargoListFromShip();

        if (uiMgr.InEurope)
        {
            uiMgr.UpdateCargoSlots(cargoDrag.Ship, uiMgr.CargoSlotsEurope);
            //Sell to market
            int bid = EUMgr.EuropeStocks[productId].BidPrice;
            gameMgr.PlayerFaction.Money += sold * bid;

            uiMgr.UpdateMoneyEuropeText();

            EUMgr.UpdateEuropePrice(productId);
            gameMgr.RecordRoyalExport(productId, sold);

            if (FrontierJournal.Instance)
                FrontierJournal.Instance.Sold(productId, sold, bid, EUMgr.EuropeStocks[productId].BidPrice);
            else if (FrontierOverlay.Instance != null)
                FrontierOverlay.Instance.ShowStoryOnce(FrontierStory.FirstEuropeSale);
        }
        else
        {
            uiMgr.UpdateCargoSlots(cargoDrag.Ship, uiMgr.CargoSlots);
        }
        Debug.Log("CargoDrag - On Drop - on StockSlot");
        uiMgr.ToggleStockDragRaycast(true);

        Destroy(obj);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StockInit(int i, Town t, bool Europe)
    {
        //Debug.Log($"stock Init:{i}");

        town = t;
        productId = i;
        quantity = town.Warehouse[productId];
        
        image.sprite = gameMgr.ProductData[i].icons[0];

        if (Europe)
            RefreshEuropePrice();
        else
            UpdateStockText();

        if (stockDrag == null)
        {
            stockDrag = GenerateStockDrag(productId, this);
        }
    }

    public void UpdateStockText(bool showLastTurn = false)
    {
        if (town == null) return;
        int stored = town.Warehouse[productId];
        int change = showLastTurn && town.HasCompletedProduction
            ? town.GetLastProductionChange(productId)
            : town.TotalYieldThisTurn[productId];
        string perTurn = change.ToString("+0;-0;0");
        if (turnChangeText == null)
        {
            stockText.text = $"{stored} ({perTurn})";
            return;
        }

        stockText.text = stored.ToString();
        turnChangeText.text = change == 0 ? "—" : perTurn;
        turnChangeText.color = change > 0 ? SurplusColor : change < 0 ? ConsumptionColor : NoChangeColor;
    }

    public void UpdateQuantityStock(int n)
    {
        if (uiMgr.InEurope)
        {
            EUMgr.EuropeStocks[productId].Quantity += n;
            quantity = EUMgr.EuropeStocks[productId].Quantity;

            RefreshEuropePrice();

        }
        else
        {
            town.Warehouse[productId] += n;
            quantity = town.Warehouse[productId];
            town.RecalculateProduction();
            uiMgr.RefreshWarehouse(town);
        }
    }

    public StockDrag GenerateStockDrag(int id, StockSlot slot)
    {
        //Debug.Log($"Generate Cargo Init:{id}");

        GameObject stockDragObj =
            Instantiate(uiMgr.StockDragPrefab, slot.Image.transform.position, Quaternion.identity, slot.transform);

        StockDrag stockDrag = stockDragObj.GetComponent<StockDrag>();
        stockDrag.StockDragInit(slot);
        stockDrag.transform.SetParent(slot.Image.transform, false);
        var rect = (RectTransform)stockDrag.transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f,.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = slot.Image.rectTransform.rect.size;

        return stockDrag;
    }

    public void ToggleRayCastStockDrag(bool flag)
    {
        if (stockDrag != null)
            stockDrag.Image.raycastTarget = flag;
    }

    public void OnPointerEnter(PointerEventData e)
    {
        if (marketProductName && uiMgr.InEurope && uiMgr.TradePreview)
            uiMgr.TradePreview.Buy(productId, false);
    }

    public void OnPointerExit(PointerEventData e)
    {
        if (marketProductName && uiMgr && uiMgr.TradePreview)
            uiMgr.TradePreview.ClearHover();
    }

    public void RefreshEuropePrice()
    {
        var stock = EUMgr.EuropeStocks[productId];
        stockText.text = $"{stock.BidPrice} / {stock.AskPrice}";
    }

    public void StockInitEurope(int i)
    {
        productId = i;
        var product = gameMgr.ProductData[i];
        image.sprite = product.icons[0];
        if (marketProductName != null) marketProductName.text = product.productName;

        quantity = EUMgr.EuropeStocks[productId].Quantity;
        RefreshEuropePrice();

        if (stockDrag == null)
        {
            stockDrag = GenerateStockDrag(productId, this);
        }
    }
}
