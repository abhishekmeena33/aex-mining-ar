using Mapbox.Utils;
using System.Collections.Generic;
using UnityEngine;

public class MapViewManager : MonoBehaviour
{
    //[System.Serializable]
    //public class HotspotData
    //{
    //    public string name;
    //    public double latitude;
    //    public double longitude;
    //}

    //public List<HotspotData> hotspotList = new List<HotspotData>()
    //{
    //    new HotspotData { name = "TBB", latitude = 35.68842918435797,  longitude = 139.7286834962773},
    //    new HotspotData { name = "Gulabibagh", latitude = 28.574971435431667,  longitude = 77.24585186509009}
    //};

    //public GameObject hotspotPrefab;

    void Start()
    {
        Debug.Log("Running MVM");
        GameManager.Instance.SpawnViewCanvas();
        GameManager.Instance.SwitchToMap();

        //var map = GameObject.FindFirstObjectByType<Mapbox.Unity.Map.AbstractMap>();

        //foreach (var hotspot in hotspotList)
        //{
        //    Vector2d location = new Vector2d(hotspot.latitude, hotspot.longitude);
        //    var instance = Instantiate(hotspotPrefab);
        //    instance.GetComponent<HotspotBehaviour>().hotspotName = hotspot.name;
        //    map.GetComponent<Mapbox.Unity.Map.AbstractMap>().RegisterPrefab(instance, location, Quaternion.identity);
        //}

    }
}
