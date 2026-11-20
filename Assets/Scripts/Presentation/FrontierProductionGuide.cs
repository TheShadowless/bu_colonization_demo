using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FrontierProductionGuide : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Image page;
    [SerializeField] private TMP_Text pageNumber;
    [SerializeField] private Sprite[] diagrams;
    private int index;
    public static FrontierProductionGuide Instance { get; private set; }
    private void Awake() => Instance = this;
    private void OnDestroy() { if (Instance == this) Instance = null; }
    public bool IsOpen => panel != null && panel.activeSelf;
    public void Open() { index = 0; panel.SetActive(true); Refresh(); }
    public void Close() => panel.SetActive(false);
    public void Next() { index = (index + 1) % diagrams.Length; Refresh(); }
    public void Previous() { index = (index + diagrams.Length - 1) % diagrams.Length; Refresh(); }
    private void Refresh() { page.sprite = diagrams[index]; pageNumber.text = (index + 1) + " / " + diagrams.Length; }
}
