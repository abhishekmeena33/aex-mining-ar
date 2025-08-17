using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance;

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

    public void LoadMapView()
    {
        SceneManager.LoadScene("MapView", LoadSceneMode.Single);
    }

    public void LoadARView()
    {
        SceneManager.LoadScene("ARView", LoadSceneMode.Additive);
    }

    public void UnloadARView()
    {
        SceneManager.UnloadSceneAsync("ARView");
    }

    public void UnloadMapView()
    {
        SceneManager.UnloadSceneAsync("MapView");
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
    }
}
