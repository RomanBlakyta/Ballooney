using UnityEngine;
using Unity.Cinemachine;

public class Cinemachine : MonoBehaviour
{
    public static Cinemachine Instance { get; private set; }

    private CinemachineCamera cinemachineCamera;

    private void Awake()
    {
        Instance = this;

        cinemachineCamera = GetComponent<CinemachineCamera>();
    }

    public void FocusCameraOnLocation(BaseLocation baseLocation)
    {
        cinemachineCamera.Target.TrackingTarget = baseLocation.transform;
    }
}
