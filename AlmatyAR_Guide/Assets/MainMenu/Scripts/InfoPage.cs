using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class InfoPage : MonoBehaviour
{
    public static InfoPage Instance;
    public RectTransform pageRect;
    public Image mainImage;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI contentText;

    private float slideWidth;

    void Awake() { Instance = this; }

    void Start()
    {
        slideWidth = pageRect.rect.width;
        pageRect.anchoredPosition = new Vector2(slideWidth, 0);
    }

    public void Open(string title, string text, string imgName)
    {
        titleText.text = title;
        contentText.text = text;
        mainImage.sprite = Resources.Load<Sprite>("Images/" + imgName);

        StopAllCoroutines();
        StartCoroutine(Slide(0));
    }

    public void Close() { StartCoroutine(Slide(slideWidth)); }

    private IEnumerator Slide(float targetX)
    {
        float time = 0;
        Vector2 startPos = pageRect.anchoredPosition;
        while (time < 0.25f)
        {
            time += Time.deltaTime;
            float x = Mathf.SmoothStep(startPos.x, targetX, time / 0.25f);
            pageRect.anchoredPosition = new Vector2(x, 0);
            yield return null;
        }
    }
}