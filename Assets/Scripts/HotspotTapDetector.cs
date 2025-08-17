using UnityEngine;

public class HotspotTapDetector : MonoBehaviour
{
    void OnMouseDown()
    {
        GetComponent<HotspotBehaviour>().OnHotspotTapped();
    }
}
