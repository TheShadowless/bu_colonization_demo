using UnityEngine;
using UnityEngine.EventSystems;

public sealed class YieldChoice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    [SerializeField] private FieldPlanner planner;
    [SerializeField] private int product;
    public void OnPointerEnter(PointerEventData e) => planner.Inspect(product);
    public void OnPointerExit(PointerEventData e) => planner.Leave(product);
    public void OnSelect(BaseEventData e) => planner.Inspect(product);
    public void OnDeselect(BaseEventData e) => planner.Leave(product);
}
