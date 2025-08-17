using UnityEngine;

public class HotspotBehaviour : MonoBehaviour
{
    public string hotspotName;

    public void OnHotspotTapped()
    {
        Debug.Log($"Hotspot {hotspotName} tapped.");
        GameManager.Instance.ShowGoToHotspotPanel(hotspotName);
    }
}
