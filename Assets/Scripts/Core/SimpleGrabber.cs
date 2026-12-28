using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Простой захват ближайшего Grabbable триггером контроллера.
/// Не зависит от XRI — работает сразу после установки OpenXR.
/// </summary>
public class SimpleGrabber : MonoBehaviour
{
    public string hand = "RightHand";
    public Transform holdPoint;
    public float grabRadius = 0.30f;

    private InputAction grabAction;
    private Grabbable current;

    private void Awake()
    {
        if (holdPoint == null)
        {
            var hp = new GameObject("HoldPoint");
            hp.transform.SetParent(transform, false);
            hp.transform.localPosition = new Vector3(0, 0, 0.15f);
            holdPoint = hp.transform;
        }

        grabAction = new InputAction(
            name: "Grab",
            type: InputActionType.Button,
            binding: $"<XRController>{{{hand}}}/triggerPressed");
        grabAction.performed += _ => TryGrab();
        grabAction.canceled += _ => Release();
        grabAction.Enable();
    }

    private void OnDestroy() => grabAction?.Disable();

    private void TryGrab()
    {
        if (current != null) return;
        var hits = Physics.OverlapSphere(holdPoint.position, grabRadius);
        Grabbable best = null;
        float bestDist = float.MaxValue;
        foreach (var h in hits)
        {
            var g = h.GetComponentInParent<Grabbable>();
            if (g == null || g.IsGrabbed) continue;
            float d = (g.transform.position - holdPoint.position).sqrMagnitude;
            if (d < bestDist) { bestDist = d; best = g; }
        }
        if (best != null)
        {
            current = best;
            current.Grab(holdPoint);
        }
    }

    private void Release()
    {
        if (current == null) return;
        current.Release();
        current = null;
    }
}
