using UnityEngine;
using UnityEngine.InputSystem;

//カーソル追従
public class ClampedTrackingCursor : MonoBehaviour
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private RectTransform canvasTransform;
    [SerializeField] private RectTransform cursorTransform;
    [SerializeField] private RectTransform judgeCircle;
    [SerializeField] private float radius = 100f;

    void Update()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasTransform,
            mousePos,
            canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
            out Vector2 mouseLocalPos
        );

        Vector2 center = judgeCircle.anchoredPosition;
        Vector2 diff = mouseLocalPos - center;

        //円内のみ移動可能
        if (diff.magnitude > radius)
        {
            diff = diff.normalized * radius;
        }

        cursorTransform.anchoredPosition = center + diff;
    }
}