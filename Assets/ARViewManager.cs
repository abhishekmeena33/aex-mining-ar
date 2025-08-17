using UnityEngine;

public class ARViewManager : MonoBehaviour
{
    public Camera arCamera;

    void Start()
    {
        if (arCamera == null)
        {
            arCamera = Camera.main;
        }

        GameManager.Instance.SpawnViewCanvas();
        GameManager.Instance.SwitchToAR();

        // Assign AR Camera to ViewCanvas
        GameManager.Instance.AssignARCameraToCanvas(arCamera);
    }
}
