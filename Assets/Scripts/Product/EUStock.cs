using UnityEngine;

[System.Serializable]
public class EUStock
{
    [SerializeField]
    private int id;

    [SerializeField]
    private int bidPrice; //market's buying price
    public int BidPrice { get { return bidPrice; } }

    [SerializeField]
    private int askPrice; //market's selling price
    public int AskPrice { get { return askPrice; } }

    [SerializeField]
    private int quantity;
    public int Quantity { get { return quantity; } set { quantity = value; } }

    public EUStock(int i, int bid, int ask, int q)
    {
        id = i;
        bidPrice = bid;
        askPrice = ask;
        quantity = q;
    }

    public void SetPrices(int bid, int ask)
    {
        askPrice = Mathf.Clamp(ask, 1, 20);
        bidPrice = Mathf.Clamp(bid, 0, askPrice - 1);
    }

    public void UpdateQuantity(int increment)
    {
        quantity += increment;
        if (quantity < 0)
            quantity = 0;
    }
}
