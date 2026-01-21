using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashLoader : MonoBehaviour
{
    public float durasi = 2.5f;
    public string sceneTujuan = "MenuScene";

    void Start()
    {
        Invoke("PindahScene", durasi);
    }

    void PindahScene()
    {
        SceneManager.LoadScene(sceneTujuan);
    }
}
