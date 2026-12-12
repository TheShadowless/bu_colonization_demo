using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class UnitDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    private bool dragging;
    private Vector3 originalScale;
    private Transform originParent;
    private Vector2 originPosition;
    [SerializeField] private Image statusIcon;
    [SerializeField]
    private Image unitImage;

    [SerializeField]
    private LandUnit landUnit;
    public LandUnit LandUnit { get { return landUnit; } set { landUnit = value; } }

    [SerializeField]
    private Transform iconParent;
    public Transform IconParent { get { return iconParent; } set { iconParent = value; } }

    [SerializeField]
    private TerrainSlot terrainSlot;
    public TerrainSlot AssignedTerrain => terrainSlot;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UnitInit(LandUnit landUnit)
    {
        unitImage.sprite = landUnit.UnitSprite.sprite;
        this.landUnit = landUnit;
        originalScale = transform.localScale;
        UpdateWorkplaceLayout();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (UIManager.instance.IsProfessionOpen || UIManager.instance.InEurope) return;
        dragging = true;
        originParent = iconParent = transform.parent;
        originPosition = ((RectTransform)transform).anchoredPosition;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        unitImage.raycastTarget = false;
        UIManager.instance.PreviewWorkshopDrop(landUnit);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (dragging) transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!dragging) return;
        dragging = false;
        transform.SetParent(iconParent);
        if (iconParent == originParent)
            ((RectTransform)transform).anchoredPosition = originPosition;
        UpdateWorkplaceLayout();
        unitImage.raycastTarget = true;
        UIManager.instance.PreviewWorkshopDrop(null);
    }

    private void UpdateWorkplaceLayout()
    {
        transform.localScale = originalScale;
        var workshop = transform.parent.GetComponentInParent<TownWorkshopSlot>();
        if (workshop == null || transform.parent != workshop.WorkerAnchor) return;

        var rect = (RectTransform)transform;
        var size = workshop.WorkerAnchor.rect.size;
        float scale = Mathf.Min(1f, size.x / rect.rect.width, size.y / rect.rect.height);
        rect.localScale = originalScale * scale;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = Vector2.zero;
    }

    public void QuitOldWorkplace()
    {
        var town = GameManager.instance.CurTown;
        if (town != null) town.ReleaseWorkshopWorker(landUnit);
        QuitOldTerrainSlot();
    }

    private void QuitOldTerrainSlot()
    {
        if (terrainSlot != null)
        {
            if (terrainSlot.Hex != null && terrainSlot.Hex.Labor == landUnit)
            {
                terrainSlot.Hex.Labor = null;
                terrainSlot.Hex.YieldID = -1;
            }
            terrainSlot = null;
        }
    }

    public void WorkAtNewTerrainSlot(TerrainSlot terrainSlot)
    {
        this.terrainSlot = terrainSlot;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right && (landUnit.UnitStatus == UnitStatus.None || landUnit.UnitStatus == UnitStatus.ToBoard || landUnit.UnitStatus == UnitStatus.Hidden))
        { UIManager.instance.CurLandUnit=landUnit; UIManager.instance.CurUnitIcon=this; UIManager.instance.ToggleOrderPanel(true); return; }
        if (!dragging && terrainSlot != null && eventData.button == PointerEventData.InputButton.Left &&
            !UIManager.instance.IsProfessionOpen) UIManager.instance.SelectProfession(terrainSlot, this);
    }
    public void CheckStatusIcon()
    {
        if(statusIcon==null)return;
        bool boarding=landUnit.UnitStatus==UnitStatus.ToBoard;
        statusIcon.gameObject.SetActive(boarding);
        if(boarding && landUnit.StatusSpritesList.Length>2) statusIcon.sprite=landUnit.StatusSpritesList[2];
    }

}
