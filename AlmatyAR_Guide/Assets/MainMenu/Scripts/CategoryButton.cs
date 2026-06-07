using UnityEngine;
using UnityEngine.UI;

public class CategoryButton : MonoBehaviour
{
    [Header("Настройки категории")]
    [Tooltip("Точное слово из базы данных (например: Горы)")]
    public string dbCategoryName;

    [Tooltip("Красивый заголовок для страницы (например: Горы и природа)")]
    public string displayTitle;

    void Start()
    {
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        CategoryListPage.Instance.OpenCategory(dbCategoryName, displayTitle);
    }
}