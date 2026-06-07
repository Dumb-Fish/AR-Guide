using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class SplashSequence : MonoBehaviour
{
    [Header("Сплеш (Логотип + Текст)")]
    public CanvasGroup splashGroup;

    [Header("Основной Блок Авторизации")]
    public CanvasGroup authMainGroup;

    [Header("Слой Входа по умолчанию")]
    public CanvasGroup loginLayer;

    void Start()
    {
        splashGroup.gameObject.SetActive(true);
        authMainGroup.gameObject.SetActive(true);

        splashGroup.alpha = 0;
        authMainGroup.alpha = 0;

        authMainGroup.interactable = false;
        authMainGroup.blocksRaycasts = false;

        StartCoroutine(ExecuteSequence());
    }

    IEnumerator ExecuteSequence()
    {
        yield return StartCoroutine(Fade(splashGroup, 0f, 1f, 1.5f));

        yield return new WaitForSeconds(3.0f);

        yield return StartCoroutine(Fade(splashGroup, 1f, 0f, 1.5f));

        splashGroup.interactable = false;
        splashGroup.blocksRaycasts = false;

        if (PlayerPrefs.HasKey("CurrentUserId"))
        {
            SceneManager.LoadScene("MainMenu");
        }
        else
        {
            loginLayer.alpha = 1;
            loginLayer.interactable = true;
            loginLayer.blocksRaycasts = true;

            yield return StartCoroutine(Fade(authMainGroup, 0f, 1f, 1.5f));

            authMainGroup.interactable = true;
            authMainGroup.blocksRaycasts = true;
        }
    }

    IEnumerator Fade(CanvasGroup cGroup, float startAlpha, float endAlpha, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            cGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);
            yield return null;
        }
        cGroup.alpha = endAlpha;
    }
}