using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameObject viewCanvasPrefab;

    private GameObject activeViewCanvas;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SpawnViewCanvas()
    {
        if (activeViewCanvas == null)
        {
            Debug.Log("Spawning ViewCanvas prefab!");
            activeViewCanvas = Instantiate(viewCanvasPrefab);
            if (activeViewCanvas != null)
            {
                Debug.Log("Instantiated successfully: " + activeViewCanvas.name);
            }
            else
            {
                Debug.LogError("Instantiate returned NULL!");
            }
            DontDestroyOnLoad(activeViewCanvas);
        }
        else
        {
            Debug.Log("ViewCanvas already exists.");
        }
    }


    public void SwitchToMap()
    {
        if (activeViewCanvas != null)
        {
            activeViewCanvas.GetComponent<ViewCanvasController>().ShowMap();
        }
    }

    public void SwitchToAR()
    {
        if (activeViewCanvas != null)
        {
            activeViewCanvas.GetComponent<ViewCanvasController>().ShowAR();
        }
    }

    public void AssignARCameraToCanvas(Camera cam)
    {
        if (activeViewCanvas != null)
        {
            Canvas canvas = activeViewCanvas.GetComponent<Canvas>();
            if (canvas != null && canvas.renderMode == RenderMode.ScreenSpaceCamera)
            {
                canvas.worldCamera = cam;
                Debug.Log("Assigned AR Camera to ViewCanvas!");
            }
        }
    }
    public void ShowGoToHotspotPanel(string name)
    {
        if (activeViewCanvas != null)
            activeViewCanvas.GetComponent<ViewCanvasController>().ShowGoToHotspotPanel(name);
    }


}
