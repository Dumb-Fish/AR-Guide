using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitAR : MonoBehaviour
{
    public void CloseARMode()
    {
        if (PlaceDetailsPage.globalMainMenu != null)
        {
            PlaceDetailsPage.globalMainMenu.SetActive(true);
        }

        SceneManager.UnloadSceneAsync("SampleScene");
    }
}