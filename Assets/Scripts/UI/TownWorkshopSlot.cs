using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class TownWorkshopSlot : MonoBehaviour, IDropHandler
{
    [SerializeField] private int recipeIndex;
    [SerializeField] private RectTransform workerAnchor;
    [SerializeField] private TMP_Text productionText;
    private Graphic surface;
    private Color defaultSurface;
    private Color defaultText;
    private LandUnit draggedWorker;
    private bool rejectedDrop;

    private static readonly Color DropSurface = new Color32(81, 66, 39, 255);
    private static readonly Color DropText = new Color32(255, 225, 162, 255);

    public int RecipeIndex => recipeIndex;
    public RectTransform WorkerAnchor => workerAnchor;

    private void Awake()
    {
        surface = GetComponent<Graphic>();
        if (surface != null) defaultSurface = surface.color;
        defaultText = productionText.color;
    }

    private void OnDisable()
    {
        draggedWorker = null;
        rejectedDrop = false;
        SetHighlight(false);
    }

    public void Configure(int index, RectTransform anchor, TMP_Text text)
    {
        recipeIndex = index;
        workerAnchor = anchor;
        productionText = text;
    }

    public void Refresh(Town town)
    {
        var recipe = Town.WorkshopRecipes[recipeIndex];
        var worker = town.GetWorkshopWorker(recipeIndex);
        bool occupied = worker != null && worker != draggedWorker;
        SetHighlight(draggedWorker != null && !occupied);

        if (occupied && (draggedWorker != null || rejectedDrop))
        {
            productionText.text = "มีคนงานแล้ว · ย้ายคนเดิมก่อน";
            return;
        }

        int batches = town.GetWorkshopBatches(recipeIndex);
        productionText.text = worker == null
            ? $"{recipe.InputPerBatch} {recipe.InputName} → 1 {recipe.OutputName}"
            : batches > 0
                ? $"−{batches * recipe.InputPerBatch} {recipe.InputName}  ·  +{batches} {recipe.OutputName}"
                : $"ขาด{recipe.InputName}อีก {town.GetMissingWorkshopInput(recipeIndex)}";
    }

    public void PreviewDrop(Town town, LandUnit worker)
    {
        draggedWorker = worker;
        if (worker != null) rejectedDrop = false;
        Refresh(town);
    }

    private void SetHighlight(bool highlighted)
    {
        if (surface != null) surface.color = highlighted ? DropSurface : defaultSurface;
        productionText.color = highlighted ? DropText : defaultText;
    }

    public void OnDrop(PointerEventData eventData)
    {
        var ui = UIManager.instance;
        if (ui == null || !ui.IsTownOpen || ui.IsProfessionOpen || ui.InEurope) return;
        var town = GameManager.instance.CurTown;
        var drag = eventData.pointerDrag != null ? eventData.pointerDrag.GetComponent<UnitDrag>() : null;
        if (town == null || drag == null || drag.LandUnit == null) return;
        var unit = drag.LandUnit;
        if (unit.CurHex != town.CurHex || unit.Faction != town.Faction) return;
        var existing = town.GetWorkshopWorker(recipeIndex);
        if (existing != null && existing != unit)
        {
            rejectedDrop = true;
            Refresh(town);
            return;
        }

        drag.QuitOldWorkplace();
        town.AssignWorkshopWorker(recipeIndex, unit);
        drag.IconParent = workerAnchor;
        drag.transform.position = workerAnchor.position;
        ui.RefreshProduction();
        if (FrontierJournal.Instance) FrontierJournal.Instance.Workshop(town, recipeIndex);
    }
}
