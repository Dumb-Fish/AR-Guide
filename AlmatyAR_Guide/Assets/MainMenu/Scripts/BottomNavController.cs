using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class NavTab
{
    public string name;
    public Button button;
    public Image iconImage;
    public TextMeshProUGUI tabText;

    [Header("Картинки состояний")]
    public Sprite activeIcon;
    public Sprite inactiveIcon;

    [Header("Экран (панель)")]
    public GameObject panel;

    [Header("Настройки")]
    public bool isMapLink;
}

public class BottomNavController : MonoBehaviour
{
    public NavTab[] tabs;

    private Color activeColor;
    private Color inactiveColor = Color.black;

    void Start()
    {
        ColorUtility.TryParseHtmlString("#1F96A5", out activeColor);

        for (int i = 0; i < tabs.Length; i++)
        {
            int index = i;
            tabs[i].button.onClick.AddListener(() => OnTabClicked(index));
        }

        SetActiveTab(0);
    }

    public void OnTabClicked(int index)
    {
        if (tabs[index].isMapLink)
        {
            Application.OpenURL("https://2gis.kz/almaty");
            return;
        }

        SetActiveTab(index);
    }

    private void SetActiveTab(int index)
    {
        for (int i = 0; i < tabs.Length; i++)
        {
            if (tabs[i].isMapLink) continue;

            bool isActive = (i == index);

            tabs[i].tabText.color = isActive ? activeColor : inactiveColor;

            if (tabs[i].iconImage != null)
            {
                tabs[i].iconImage.sprite = isActive ? tabs[i].activeIcon : tabs[i].inactiveIcon;
            }

            if (tabs[i].panel != null)
            {
                tabs[i].panel.SetActive(isActive);
            }
        }
    }
}