using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlaceCard : MonoBehaviour
{
    [Header("UI Элементы карточки")]
    public Image placeImage;
    public TextMeshProUGUI title;
    public TextMeshProUGUI desc;

    private Place myData;

    public void SetupCard(Place data)
    {
        myData = data;

        title.text = data.name;

        if (data.full_desc != null && data.full_desc.Length > 80)
            desc.text = data.full_desc.Substring(0, 80) + "...";
        else
            desc.text = data.full_desc;

        if (!string.IsNullOrEmpty(data.image_name))
        {
            Sprite loadedSprite = Resources.Load<Sprite>("Images/" + data.image_name);
            if (loadedSprite != null)
            {
                placeImage.sprite = loadedSprite;
            }
        }

        Button cardBtn = GetComponent<Button>();
        cardBtn.onClick.RemoveAllListeners();
        cardBtn.onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        PlaceDetailsPage.Instance.OpenPlace(myData);
    }
}