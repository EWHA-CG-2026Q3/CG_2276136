using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class Trigger_OnDragSurface : MonoBehaviour
{
    [Tooltip("이벤트를 발동하는 간격 (월드 단위 거리)")]
    public float Spacing = 0.15f;

    public UnityEvent<Vector3, Vector3> OnDrag;
    public UnityEvent OnDragEnd;

    private Collider myCollider;
    private Vector3 lastPoint;
    private bool dragging;

    private void Start()
    {
        myCollider = GetComponent<Collider>();
    }

    private void Update()
    {
        if (Pointer.current == null || Camera.main == null) return;

        if (Pointer.current.press.wasReleasedThisFrame && dragging)
        {
            dragging = false;
            OnDragEnd?.Invoke();
            return;
        }

        if (!Pointer.current.press.isPressed) return;

        Ray ray = Camera.main.ScreenPointToRay(Pointer.current.position.ReadValue());
        if (!Physics.Raycast(ray, out RaycastHit hit, 1000f)) return;
        if (hit.collider != myCollider) return;

        if (!dragging || Vector3.Distance(hit.point, lastPoint) >= Spacing)
        {
            dragging = true;
            lastPoint = hit.point;
            OnDrag?.Invoke(hit.point, hit.normal);
        }
    }
}
