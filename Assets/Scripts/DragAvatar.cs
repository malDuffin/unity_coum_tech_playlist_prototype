using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class DragAvatar : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Tooltip("If enabled, keeps the image fully inside while dragging (not just on release).")]
    public bool clampWhileDragging = false;

    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        canvasGroup = gameObject.GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        canvasGroup.alpha = 0.6f;
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (canvas == null) return;

        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;

        if (clampWhileDragging)
            SnapFullyInsideParent();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;

        // Ensure it ends fully on-screen / inside parent
        SnapFullyInsideParent();
    }

    /// <summary>
    /// Moves the element so its bounds are fully inside the parent RectTransform.
    /// Works with scaled/anchored UI and different Canvas modes.
    /// </summary>
    private void SnapFullyInsideParent()
    {
        if (rectTransform.parent == null) return;

        var parentRect = rectTransform.parent as RectTransform;
        if (parentRect == null) return;

        // Bounds in parent local space
        var childBounds = RectTransformUtility.CalculateRelativeRectTransformBounds(parentRect, rectTransform);
        var parentBounds = RectTransformUtility.CalculateRelativeRectTransformBounds(parentRect, parentRect);

        Vector3 offset = Vector3.zero;

        if (childBounds.min.x < parentBounds.min.x)
            offset.x += parentBounds.min.x - childBounds.min.x;
        if (childBounds.max.x > parentBounds.max.x)
            offset.x += parentBounds.max.x - childBounds.max.x;

        if (childBounds.min.y < parentBounds.min.y)
            offset.y += parentBounds.min.y - childBounds.min.y;
        if (childBounds.max.y > parentBounds.max.y)
            offset.y += parentBounds.max.y - childBounds.max.y;

        if (offset.sqrMagnitude > 0f)
            rectTransform.anchoredPosition += (Vector2)offset;
    }
}
