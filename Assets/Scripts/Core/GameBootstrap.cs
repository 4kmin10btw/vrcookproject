using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

/// <summary>
/// Создаёт риг на старте: XR-риг при активном шлеме,
/// обычную камеру + мышь/клавиатуру для теста в редакторе без шлема.
/// </summary>
public class GameBootstrap : MonoBehaviour
{
    private void Awake()
    {
        if (IsXRActive())
            BuildXRRig();
        else
            BuildDesktopRig();
    }

    private static bool IsXRActive()
    {
        var displays = new System.Collections.Generic.List<UnityEngine.XR.XRDisplaySubsystem>();
        SubsystemManager.GetSubsystems(displays);
        foreach (var d in displays)
            if (d.running) return true;
        return false;
    }

    private void BuildXRRig()
    {
        var rig = new GameObject("XR Rig");
        rig.transform.position = Vector3.zero;

        var head = new GameObject("Head");
        head.transform.SetParent(rig.transform, false);
        head.tag = "MainCamera";
        head.AddComponent<Camera>().nearClipPlane = 0.05f;
        head.AddComponent<AudioListener>();
        BindTrackedPose(head, "CenterEye");

        CreateHand(rig.transform, "LeftHand");
        CreateHand(rig.transform, "RightHand");
        Debug.Log("[CookVR] XR-риг создан.");
    }

    private static void BindTrackedPose(GameObject go, string hand)
    {
        var tpd = go.AddComponent<TrackedPoseDriver>();
        var pos = new InputAction("pos", InputActionType.Value, $"<XRController>{{{hand}}}/devicePosition");
        var rot = new InputAction("rot", InputActionType.Value, $"<XRController>{{{hand}}}/deviceRotation");
        pos.Enable(); rot.Enable();
        tpd.positionInput = new InputActionProperty(InputActionReference.Create(pos));
        tpd.rotationInput = new InputActionProperty(InputActionReference.Create(rot));
    }

    private static void CreateHand(Transform parent, string hand)
    {
        var h = new GameObject(hand);
        h.transform.SetParent(parent, false);
        var visual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        visual.name = "Visual";
        visual.transform.SetParent(h.transform, false);
        visual.transform.localScale = Vector3.one * 0.06f;
        var col = visual.GetComponent<Collider>(); if (col != null) Destroy(col);
        BindTrackedPose(h, hand);
        var grabber = h.AddComponent<SimpleGrabber>();
        grabber.hand = hand;
    }

    private void BuildDesktopRig()
    {
        var rig = new GameObject("Desktop Player");
        rig.transform.position = new Vector3(0, 1.6f, -1.5f);
        var camGo = new GameObject("Camera");
        camGo.transform.SetParent(rig.transform, false);
        camGo.tag = "MainCamera";
        camGo.AddComponent<Camera>().nearClipPlane = 0.05f;
        camGo.AddComponent<AudioListener>();
        rig.AddComponent<DesktopController>();
        Debug.Log("[CookVR] Шлем не найден — включён режим тестирования мышью/клавиатурой.");
    }
}
