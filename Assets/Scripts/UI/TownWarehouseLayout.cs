using TMPro;
using UnityEngine;

public sealed class TownWarehouseLayout : MonoBehaviour
{
    [SerializeField] private RectTransform warehouse;
    [SerializeField] private RectTransform workerPanels;
    [SerializeField] private StockSlot[] cells;

    private const int CompactWidth = 1100;
    private const int CompactColumns = 8;

    private RectLayout originalWarehouse;
    private RectLayout[] originalWorkerPanels;
    private RectLayout[] originalCells;
    private RectLayout[] originalNames;
    private RectLayout[] originalQuantities;
    private RectLayout[] originalTurnChanges;
    private TMP_Text[] names;
    private float[] nameSizes;
    private float[] quantitySizes;
    private float[] turnChangeSizes;
    private bool isCompact;

    private readonly struct RectLayout
    {
        private readonly Vector2 position;
        private readonly Vector2 size;

        public RectLayout(RectTransform rect)
        {
            position = rect.anchoredPosition;
            size = rect.sizeDelta;
        }

        public void Restore(RectTransform rect)
        {
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }
    }

    private void Awake()
    {
        originalWarehouse = new RectLayout(warehouse);
        originalWorkerPanels = new RectLayout[workerPanels.childCount];
        for (int i = 0; i < originalWorkerPanels.Length; i++)
            originalWorkerPanels[i] = new RectLayout((RectTransform)workerPanels.GetChild(i));

        originalCells = new RectLayout[cells.Length];
        originalNames = new RectLayout[cells.Length];
        originalQuantities = new RectLayout[cells.Length];
        originalTurnChanges = new RectLayout[cells.Length];
        names = new TMP_Text[cells.Length];
        nameSizes = new float[cells.Length];
        quantitySizes = new float[cells.Length];
        turnChangeSizes = new float[cells.Length];

        for (int i = 0; i < cells.Length; i++)
        {
            var stock = cells[i];
            foreach (var text in stock.GetComponentsInChildren<TMP_Text>(true))
                if (text != stock.StockText && text != stock.TurnChangeText) names[i] = text;

            originalCells[i] = new RectLayout((RectTransform)stock.transform);
            originalNames[i] = new RectLayout(names[i].rectTransform);
            originalQuantities[i] = new RectLayout(stock.StockText.rectTransform);
            nameSizes[i] = names[i].fontSize;
            quantitySizes[i] = stock.StockText.fontSize;
            if (stock.TurnChangeText == null) continue;
            originalTurnChanges[i] = new RectLayout(stock.TurnChangeText.rectTransform);
            turnChangeSizes[i] = stock.TurnChangeText.fontSize;
        }
    }

    private void OnEnable() => UpdateLayout();
    private void LateUpdate() => UpdateLayout();

    private void UpdateLayout()
    {
        bool compact = Screen.safeArea.width < CompactWidth;
        if (compact == isCompact) return;
        isCompact = compact;

        originalWarehouse.Restore(warehouse);
        if (compact)
        {
            warehouse.anchoredPosition += new Vector2(0f, 44f);
            warehouse.sizeDelta += new Vector2(0f, 44f);
        }

        for (int i = 0; i < originalWorkerPanels.Length; i++)
        {
            var panel = (RectTransform)workerPanels.GetChild(i);
            originalWorkerPanels[i].Restore(panel);
            if (compact) panel.sizeDelta -= new Vector2(0f, 38f);
        }

        const float gap = 4f;
        float width = (warehouse.rect.width - 16f - (CompactColumns - 1) * gap) / CompactColumns;
        for (int i = 0; i < cells.Length; i++)
        {
            var cell = (RectTransform)cells[i].transform;
            var quantity = cells[i].StockText;
            var turnChange = cells[i].TurnChangeText;
            var name = names[i];
            originalCells[i].Restore(cell);
            originalNames[i].Restore(name.rectTransform);
            originalQuantities[i].Restore(quantity.rectTransform);
            name.fontSize = compact ? 24f : nameSizes[i];
            quantity.fontSize = compact ? 22f : quantitySizes[i];
            if (turnChange != null)
            {
                originalTurnChanges[i].Restore(turnChange.rectTransform);
                turnChange.fontSize = compact ? 21f : turnChangeSizes[i];
                turnChange.fontSizeMax = turnChange.fontSize;
                quantity.fontSizeMax = quantity.fontSize;
            }
            if (!compact) continue;

            cell.sizeDelta = new Vector2(width, 64f);
            cell.anchoredPosition = new Vector2(8f + i % CompactColumns * (width + gap), -28f - i / CompactColumns * 66f);
            name.rectTransform.anchoredPosition = new Vector2(58f, -1f);
            name.rectTransform.sizeDelta = new Vector2(width - 65f, 34f);
            quantity.rectTransform.anchoredPosition = new Vector2(58f, -29f);
            quantity.rectTransform.sizeDelta = new Vector2(turnChange == null ? width - 65f : 78f, 33f);
            if (turnChange == null) continue;

            turnChange.rectTransform.anchoredPosition = new Vector2(141f, -29f);
            turnChange.rectTransform.sizeDelta = new Vector2(width - 148f, 33f);
        }
    }
}
