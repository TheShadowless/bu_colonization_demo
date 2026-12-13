using UnityEngine;
using UnityEngine.EventSystems;

public class Town : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private string townName;
    public string TownName => townName;
    [SerializeField] private int[] warehouse = new int[16];
    public int[] Warehouse { get => warehouse; set => warehouse = value; }
    [SerializeField] private int[] totalYieldThisTurn = new int[16];
    public int[] TotalYieldThisTurn { get => totalYieldThisTurn; set => totalYieldThisTurn = value; }
    public readonly struct WorkshopRecipe
    {
        public readonly int Input;
        public readonly int Output;
        public readonly int InputPerBatch;
        public readonly LandUnitType Specialist;
        public readonly string InputName;
        public readonly string OutputName;

        public WorkshopRecipe(int input, int output, LandUnitType specialist, string inputName, string outputName)
        {
            Input = input;
            Output = output;
            InputPerBatch = 2;
            Specialist = specialist;
            InputName = inputName;
            OutputName = outputName;
        }
    }

    public static readonly WorkshopRecipe[] WorkshopRecipes =
    {
        new WorkshopRecipe(6, 14, LandUnitType.Blacksmiths, "แร่เหล็ก", "เครื่องมือ"),
        new WorkshopRecipe(14, 15, LandUnitType.Gunsmiths, "เครื่องมือ", "ปืน")
    };

    private readonly int[] lastProduction = new int[YieldRules.ProductCount];
    public bool HasCompletedProduction { get; private set; }
    public int GetLastProductionChange(int productId) => lastProduction[productId];

    private readonly LandUnit[] workshopWorkers = new LandUnit[WorkshopRecipes.Length];
    private readonly int[] fieldYieldThisTurn = new int[YieldRules.RawProductCount];
    [SerializeField] private int crossNum;
    public int CrossNum { get => crossNum; set => crossNum = value; }
    [SerializeField] private int bellNum;
    public int BellNum { get => bellNum; set => bellNum = value; }
    [SerializeField]
    protected Faction faction;
    public Faction Faction { get { return faction; } }

    [SerializeField]
    protected int visualRange;
    public int VisualRange { get { return visualRange; } }

    [SerializeField]
    private Vector2 curPos;
    public Vector2 CurPos { get { return curPos; } set { curPos = value; } }

    [SerializeField]
    protected Hex curHex;
    public Hex CurHex { get { return curHex; } set { curHex = value; } }

    [Header("Town")]
    [SerializeField]
    protected SpriteRenderer townSprite;
    public SpriteRenderer TownSprite { get { return townSprite; } }

    [Header("Border")]
    [SerializeField]
    protected SpriteRenderer borderSprite;

    [Header("Flag")]
    [SerializeField]
    protected SpriteRenderer flagSprite;

    [SerializeField]
    protected GameManager gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TownInit(GameManager gameMgr, Faction fact)
    {
        gameManager = gameMgr;
        faction = fact;
        flagSprite.sprite = fact.FlagIcon;
        townSprite.sprite = fact.TownIcon;
        townName = fact.DisplayName + (fact.IsEuropean ? " อาณานิคม " : " หมู่บ้าน ") + (fact.Towns.Count + 1);
    }

    public void RecalculateProduction()
    {
        if (totalYieldThisTurn == null || totalYieldThisTurn.Length != YieldRules.ProductCount)
            totalYieldThisTurn = new int[YieldRules.ProductCount];
        if (curHex != null) curHex.YieldID = 0;
        CalculateProduction(totalYieldThisTurn, fieldYieldThisTurn, null, null, -1);
    }

    // Use the settlement calculation without moving a worker or writing to the warehouse.
    public int[] PreviewField(LandUnit worker, Hex target, int product)
    {
        var net = new int[YieldRules.ProductCount];
        CalculateProduction(net, new int[YieldRules.RawProductCount], worker, target, product);
        return net;
    }

    private void CalculateProduction(int[] net, int[] harvest, LandUnit moving, Hex target, int product)
    {
        System.Array.Clear(net, 0, net.Length);
        System.Array.Clear(harvest, 0, harvest.Length);
        if (curHex == null || gameManager == null) return;
        net[0] = YieldRules.NormalYield(curHex, 0);
        foreach (var hex in HexCalculator.GetHexAround(gameManager.AllHexes, curHex))
        {
            var worker = hex.Labor;
            if (worker == null || worker.CurHex != curHex || worker.Faction != faction ||
                worker.UnitStatus != UnitStatus.WorkInField || hex.YieldID < 0 ||
                hex.YieldID >= YieldRules.RawProductCount) continue;
            if (worker != moving)
                net[hex.YieldID] += YieldRules.FieldYield(hex, hex.YieldID, worker as LandUnit);
        }
        if (moving != null && target != null && product >= 0 && product < harvest.Length)
            net[product] += YieldRules.FieldYield(target, product, moving);
        System.Array.Copy(net, harvest, harvest.Length);
        for (int i = 0; i < workshopWorkers.Length; i++)
        {
            var worker = GetWorkshopWorker(i);
            if (worker == null || worker == moving) continue;
            var recipe = WorkshopRecipes[i];
            int batches = Batches(recipe, worker, harvest);
            net[recipe.Input] -= batches * recipe.InputPerBatch;
            net[recipe.Output] += batches;
        }
    }

    public LandUnit GetWorkshopWorker(int index)
    {
        var worker = workshopWorkers[index];
        return worker != null && worker.CurHex == curHex && worker.Faction == faction &&
            worker.UnitStatus == UnitStatus.WorkInTown ? worker : null;
    }

    public void ReleaseWorkshopWorker(LandUnit worker)
    {
        for (int i = 0; i < workshopWorkers.Length; i++)
            if (workshopWorkers[i] == worker) workshopWorkers[i] = null;
    }

    public void AssignWorkshopWorker(int index, LandUnit worker)
    {
        ReleaseWorkshopWorker(worker);
        workshopWorkers[index] = worker;
        worker.UnitStatus = UnitStatus.WorkInTown;
    }

    public int GetWorkshopBatches(int index)
    {
        var worker = GetWorkshopWorker(index);
        if (worker == null) return 0;
        return Batches(WorkshopRecipes[index], worker, fieldYieldThisTurn);
    }

    private int Batches(WorkshopRecipe recipe, LandUnit worker, int[] harvest)
    {
        int capacity = worker.LandUnitType == recipe.Specialist ? 2 : 1;
        return Mathf.Clamp(GetAvailableWorkshopInput(recipe, harvest) / recipe.InputPerBatch, 0, capacity);
    }

    public int GetMissingWorkshopInput(int index)
    {
        var recipe = WorkshopRecipes[index];
        return Mathf.Max(0, recipe.InputPerBatch - GetAvailableWorkshopInput(recipe, fieldYieldThisTurn));
    }

    private int GetAvailableWorkshopInput(WorkshopRecipe recipe, int[] harvest)
    {
        int harvested = recipe.Input < harvest.Length ? harvest[recipe.Input] : 0;
        return warehouse[recipe.Input] + harvested;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left &&
            gameManager != null && gameManager.PlayerTurn && faction == gameManager.PlayerFaction &&
            UIManager.instance != null && !UIManager.instance.IsTownOpen)
            gameManager.SetupCurrentTown(this);
    }
    public void AccumulateToWarehouse()
    {
        RecalculateProduction();
        for (int i = 0; i < YieldRules.ProductCount; i++)
        {
            lastProduction[i] = totalYieldThisTurn[i];
            warehouse[i] += lastProduction[i];
        }
        HasCompletedProduction = true;
    }

}
