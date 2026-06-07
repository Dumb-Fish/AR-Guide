using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class EventDetailsPage : MonoBehaviour
{
    public static EventDetailsPage Instance;

    [Header("Ссылки на элементы")]
    public RectTransform pageRect;
    public Image mainImage;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI dateText;
    public TextMeshProUGUI contentText;

    private float slideWidth;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (pageRect == null) pageRect = GetComponent<RectTransform>();

        slideWidth = pageRect.rect.width;

        pageRect.anchoredPosition = new Vector2(slideWidth, 0);
    }

    public void OpenArticle(AppEvent data)
    {
        titleText.text = data.title;
        dateText.text = data.date_str; 
        contentText.text = data.full_text;

        if (!string.IsNullOrEmpty(data.image_name))
            mainImage.sprite = Resources.Load<Sprite>("Images/" + data.image_name);

        StopAllCoroutines();
        StartCoroutine(Slide(0));
    }
    public void ClosePage()
    {
        StopAllCoroutines();
        StartCoroutine(Slide(slideWidth));
    }

    private IEnumerator Slide(float targetX)
    {
        float duration = 0.25f;
        float startX = pageRect.anchoredPosition.x;
        float time = 0;

        while (time < duration)
        {
            time += Time.deltaTime;

            float t = Mathf.SmoothStep(0f, 1f, time / duration);
            float newX = Mathf.Lerp(startX, targetX, t);

            pageRect.anchoredPosition = new Vector2(newX, 0);
            yield return null;
        }

        pageRect.anchoredPosition = new Vector2(targetX, 0);
    }
}