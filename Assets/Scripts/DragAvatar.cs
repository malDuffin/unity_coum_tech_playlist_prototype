using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class DragParentOfRawImage : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Tooltip("If enabled, keeps the moved parent fully inside the container while dragging.")]
    public bool clampWhileDragging = false;

    private RectTransform handleRect;     // The RawImage RectTransform (drag handle)
    private RectTransform movingRect;     // The parent we actually move
    private RectTransform containerRect;  // The rect we clamp inside (movingRect's parent)
    private Canvas canvas;
    private CanvasGroup visualGroup;      // For visual feedback (alpha / raycasts)
    
    private CoumTech_UIManager coumTechUIManager;

    private void Awake()
    {
        handleRect = GetComponent<RectTransform>();
        movingRect = handleRect.parent as RectTransform;
        containerRect = movingRect != null ? movingRect.parent as RectTransform : null;

        canvas = GetComponentInParent<Canvas>();

        // Visual feedback lives on the RawImage (so it looks the same as before)
        visualGroup = gameObject.GetComponent<CanvasGroup>();
        if (visualGroup == null) visualGroup = gameObject.AddComponent<CanvasGroup>();

        coumTechUIManager = GameObject.FindFirstObjectByType<CoumTech_UIManager>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (visualGroup != null)
        {
            visualGroup.alpha = 0.6f;       // Same semi-transparent feedback while dragging
            visualGroup.blocksRaycasts = false;

            if(coumTechUIManager)
            {
                coumTechUIManager.HideInfoPanel();
            }
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (canvas == null || movingRect == null) return;

        // Move the PARENT instead of the RawImage itself
        movingRect.anchoredPosition += eventData.delta / canvas.scaleFactor;

        if (clampWhileDragging)
            SnapFullyInsideContainer();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (visualGroup != null)
        {
            visualGroup.alpha = 1f;
            visualGroup.blocksRaycasts = true;
        }

        SnapFullyInsideContainer();
    }

    /// <summary>
    /// Ensures the moved parent (movingRect) is fully inside its container (containerRect).
    /// Uses local-space bounds so it works with scaling and different canvas modes.
    /// </summary>
    private void SnapFullyInsideContainer()
    {
        if (movingRect == null || containerRect == null) return;

        // Bounds of movingRect relative to container
        var movedBounds = RectTransformUtility.CalculateRelativeRectTransformBounds(containerRect, movingRect);
        var containerBounds = RectTransformUtility.CalculateRelativeRectTransformBounds(containerRect, containerRect);

        Vector2 offset = Vector2.zero;

        if (movedBounds.min.x < containerBounds.min.x)
            offset.x += containerBounds.min.x - movedBounds.min.x;
        if (movedBounds.max.x > containerBounds.max.x)
            offset.x += containerBounds.max.x - movedBounds.max.x;

        if (movedBounds.min.y < containerBounds.min.y)
            offset.y += containerBounds.min.y - movedBounds.min.y;
        if (movedBounds.max.y > containerBounds.max.y)
            offset.y += containerBounds.max.y - movedBounds.max.y;

        if (offset.sqrMagnitude > 0f)
            movingRect.anchoredPosition += offset;
    }
}
