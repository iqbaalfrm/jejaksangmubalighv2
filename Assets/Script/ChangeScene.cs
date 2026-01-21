using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    public void PindahScene(string namaScene)
    {
        SceneManager.LoadScene(namaScene);
    }

    public void KeluarAplikasi()
    {
        Application.Quit();
        Debug.Log("Aplikasi ditutup");
    }
}
