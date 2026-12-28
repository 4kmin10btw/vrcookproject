using UnityEngine;

/// <summary>
/// Ручка плиты: первое взятие включает конфорку.
/// </summary>
public class StoveKnob : Grabbable
{
    public bool isOn;
    public Light indicator;

    public override void Grab(Transform holdPoint)
    {
        base.Grab(holdPoint);
        if (!isOn)
        {
            isOn = true;
            CookVRState.StoveOn = true;
            if (indicator != null) indicator.enabled = true;
            Debug.Log("[CookVR] Плита включена.");
        }
    }
}
