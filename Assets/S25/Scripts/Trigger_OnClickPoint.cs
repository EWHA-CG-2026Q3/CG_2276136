using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class Trigger_OnClickPoint : MonoBehaviour
{
    public UnityEvent<Vector3> OnClick;

    private Collider myCollider;

    private void Start()
    {
        myCollider = GetComponent<Collider>();
    }

    private void Update()
    {
        if (Pointer.current == null || !Pointer.current.press.wasPressedThisFrame) return;
        if (Camera.main == null) return;

        Ray ray = Camera.main.ScreenPointToRay(Pointer.current.position.ReadValue());
        if (!Physics.Raycast(ray, out RaycastHit hit, 1000f)) return;
        if (hit.collider != myCollider) return;

        OnClick?.Invoke(hit.point);
    }
}
