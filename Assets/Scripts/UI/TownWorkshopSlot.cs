using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public sealed class TownWorkshopSlot : MonoBehaviour, IDropHandler
{
    [SerializeField] private int recipeIndex;
    [SerializeField] private RectTransform workerAnchor;
    [SerializeField] private TMP_Text productionText;

    public int RecipeIndex => recipeIndex;
    public RectTransform WorkerAnchor => workerAnchor;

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
        int batches = town.GetWorkshopBatches(recipeIndex);
        productionText.text = worker == null
            ? $"Drop worker: {recipe.InputPerBatch} {recipe.InputName} > 1 {recipe.OutputName}"
            : batches > 0
                ? $"-{batches * recipe.InputPerBatch} {recipe.InputName} / +{batches} {recipe.OutputName}"
                : $"Needs {recipe.InputName}";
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
        if (existing != null && existing != unit) return;

        drag.QuitOldWorkplace();
        town.AssignWorkshopWorker(recipeIndex, unit);
        drag.IconParent = workerAnchor;
        drag.transform.position = workerAnchor.position;
        ui.RefreshProduction();
    }
}
