using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EventCard : MonoBehaviour
{
    public Image backgroundImage;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI dateText;

    private AppEvent myData;

    public void SetupCard(AppEvent data)
    {
        myData = data;
        titleText.text = data.title;
        dateText.text = data.date_str;

        if (!string.IsNullOrEmpty(data.image_name))
        {
            backgroundImage.sprite = Resources.Load<Sprite>("Images/" + data.image_name);
        }

        GetComponent<Button>().onClick.AddListener(OnCardClick);
    }

    public void OnCardClick()
    {
        EventDetailsPage.Instance.OpenArticle(myData);
    }
}