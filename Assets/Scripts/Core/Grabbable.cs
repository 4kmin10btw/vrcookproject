using UnityEngine;

/// <summary>
/// Любой предмет, который можно взять в руку (контроллером или мышкой).
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class Grabbable : MonoBehaviour
{
    public bool IsGrabbed { get; private set; }
    protected Rigidbody rb;
    protected Transform holder;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public virtual void Grab(Transform holdPoint)
    {
        IsGrabbed = true;
        holder = holdPoint;
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.None;
    }

    public virtual void Release()
    {
        IsGrabbed = false;
        holder = null;
        rb.isKinematic = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    protected virtual void Update()
    {
        if (IsGrabbed && holder != null)
            transform.SetPositionAndRotation(holder.position, holder.rotation);
    }
}
