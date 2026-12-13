using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class StockDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField]
    private StockSlot stockSlot;

    [SerializeField]
    private Image image;
    public Image Image { get { return image; } set { image = value; } }

    [SerializeField]
    private Cargo cargo;
    private int reservedQuantity;
    public Cargo Cargo { get { return cargo; } set { cargo = value; } }

    [SerializeField]
    private Transform iconParent;
    public Transform IconParent { get { return iconParent; } set { iconParent = value; } }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StockDragInit(StockSlot slot)
    {
        stockSlot = slot;
        image.sprite = stockSlot.Image.sprite;
    }

    public void StockDragSetQuantity()
    {
        int qnty = 0;

        if (stockSlot.Quantity >= 100)
            qnty = 100;
        else
            qnty = stockSlot.Quantity;

        stockSlot.UpdateQuantityStock(-qnty);

        reservedQuantity = qnty;
        cargo = new Cargo(stockSlot.ProductId, qnty);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        //Debug.Log("Begin Drag");
        iconParent = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        image.raycastTarget = false;

        var ui = UIManager.instance;
        if (ui.InEurope && ui.TradePreview) ui.TradePreview.Buy(stockSlot.ProductId, true);
        StockDragSetQuantity();
    }

    public void OnDrag(PointerEventData eventData)
    {
        //Debug.Log("On Drag");
        transform.position = Mouse.current.position.value;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        //Debug.Log("End Drag");
        transform.SetParent(iconParent);
        image.raycastTarget = true;
        transform.position = stockSlot.Image.transform.position;

        if (cargo == null) return;
        stockSlot.UpdateQuantityStock(cargo.Quantity);
        if (UIManager.instance.InEurope && cargo.Quantity < reservedQuantity)
            EuropeManager.instance.UpdateEuropePrice(stockSlot.ProductId);
        var ui = UIManager.instance;
        if (ui.InEurope && ui.TradePreview)
            ui.TradePreview.FinishPurchase(stockSlot.ProductId, reservedQuantity - cargo.Quantity);
        reservedQuantity = 0;
        cargo.Quantity = 0;
    }
}
