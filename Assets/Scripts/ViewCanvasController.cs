using UnityEngine;

public class ViewCanvasController : MonoBehaviour
{
    public GameObject mapElements;
    public GameObject arElements;

    public GameObject goToHotspotPanel;
    public TMPro.TextMeshProUGUI hotspotNameText;

    public GameObject BottomBar;

    public void ShowMap()
    {
        mapElements.SetActive(true);
        arElements.SetActive(false);
    }

    public void ShowAR()
    {
        mapElements.SetActive(false);
        arElements.SetActive(true);
    }

    public void OnMapButtonPressed()
    {
        Debug.Log("Map button pressed, switching to Map view.");
        SceneLoader.Instance.UnloadARView();
    }

    public void OnARButtonPressed()
    {
        Debug.Log("AR button pressed, switching to AR view.");
        SceneLoader.Instance.LoadARView();
    }
    public void ShowGoToHotspotPanel(string hotspotName)
    {
        hotspotNameText.text = hotspotName;
        goToHotspotPanel.SetActive(true);
        BottomBar.SetActive(false);

    }

    public void HideGoToHotspotPanel()
    {
        goToHotspotPanel.SetActive(false);
    }

}
