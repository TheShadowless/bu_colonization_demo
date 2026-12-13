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

    public static (int bid, int ask) LimitPrices(int bid, int ask)
    {
        ask = Mathf.Clamp(ask, 1, 20);
        return (Mathf.Clamp(bid, 0, ask - 1), ask);
    }

    public void SetPrices(int bid, int ask) => (bidPrice, askPrice) = LimitPrices(bid, ask);

    public void UpdateQuantity(int increment)
    {
        quantity += increment;
        if (quantity < 0)
            quantity = 0;
    }
}
