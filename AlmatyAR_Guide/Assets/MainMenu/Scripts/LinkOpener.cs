using UnityEngine;

public class LinkOpener : MonoBehaviour
{
    [Header("Ссылка для обратной связи")]
    [Tooltip("Вставь сюда ссылку, например: https://t.me/твой_ник")]
    public string feedbackUrl = "https://t.me/durov";

    public void OpenFeedbackLink()
    {
        if (!string.IsNullOrEmpty(feedbackUrl))
        {
            Application.OpenURL(feedbackUrl);
            Debug.Log("Открываю ссылку: " + feedbackUrl);
        }
        else
        {
            Debug.LogWarning("Ссылка не указана в инспекторе!");
        }
    }
}