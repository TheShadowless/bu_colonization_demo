using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Canvas))]
public sealed class FrontierSafeArea : MonoBehaviour
{
    [SerializeField] private RectTransform content;
    [SerializeField] private Vector2 designSize = new Vector2(1920f, 1080f);
    [SerializeField] private float margin = 24f;
    private Canvas canvas;
    private RectTransform canvasRect;
    private Rect lastSafeArea;
    private Rect lastCanvasRect;
    private int lastWidth;
    private int lastHeight;

    public void Configure(RectTransform area, Vector2 referenceSize)
    {
        content = area;
        designSize = referenceSize;
    }

    private void OnEnable()
    {
        canvas = GetComponent<Canvas>();
        canvasRect = (RectTransform)transform;
        lastWidth = 0;
        ApplySafeArea();
    }

    private void LateUpdate() => ApplySafeArea();

    private void ApplySafeArea()
    {
        if (content == null || Screen.width < 1 || Screen.height < 1) return;
        Rect screenArea = Screen.safeArea;
        Rect bounds = canvasRect.rect;
        if (bounds.width <= 0f || bounds.height <= 0f) return;
        if (screenArea == lastSafeArea && bounds == lastCanvasRect &&
            Screen.width == lastWidth && Screen.height == lastHeight) return;

        Camera camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenArea.min, camera, out var min)
            || !RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenArea.max, camera, out var max)) return;

        Vector2 available = max - min;
        float scale = Mathf.Min(available.x / (designSize.x + margin * 2f),
            available.y / (designSize.y + margin * 2f));
        if (scale <= 0f) return;

        content.localScale = new Vector3(scale, scale, 1f);
        content.anchoredPosition = (min + max) * .5f - bounds.center;
        lastSafeArea = screenArea;
        lastCanvasRect = bounds;
        lastWidth = Screen.width;
        lastHeight = Screen.height;
    }
}
