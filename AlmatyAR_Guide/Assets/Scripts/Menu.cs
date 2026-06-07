using UnityEngine;
using UnityEngine.SceneManagement;
public class Menu : MonoBehaviour
{
    public void GoToAR()
    {
        SceneManager.LoadScene(1);
    }

    public void ExitApp()
    {
        Debug.Log("Приложение закрылось");
        Application.Quit();
    }
}
