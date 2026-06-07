using SQLite4Unity3d;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CategoryListPage : MonoBehaviour
{
    public static CategoryListPage Instance;

    [Header("UI Элементы")]
    public RectTransform pageRect;
    public TextMeshProUGUI pageTitle;
    public Transform contentParent;
    public GameObject placeCardPrefab;

    private float slideWidth;

    void Awake() => Instance = this;

    void Start()
    {
        if (pageRect == null) pageRect = GetComponent<RectTransform>();
        slideWidth = pageRect.rect.width;
        pageRect.anchoredPosition = new Vector2(slideWidth, 0);
    }

    public void OpenCategory(string dbCategoryName, string displayTitle)
    {
        pageTitle.text = displayTitle;

        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        string dbPath = Path.Combine(Application.persistentDataPath, "Places.db");
        var db = new SQLiteConnection(dbPath, SQLiteOpenFlags.ReadWrite);

        List<Place> places = db.Table<Place>().Where(p => p.category == dbCategoryName).ToList();

        foreach (Place place in places)
        {
            GameObject newCard = Instantiate(placeCardPrefab, contentParent, false);
            newCard.GetComponent<PlaceCard>().SetupCard(place);
        }

        StopAllCoroutines();
        StartCoroutine(Slide(0));
    }

    public void ClosePage() => StartCoroutine(Slide(slideWidth));

    private IEnumerator Slide(float targetX)
    {
        float time = 0;
        float startX = pageRect.anchoredPosition.x;
        while (time < 0.25f)
        {
            time += Time.deltaTime;
            float x = Mathf.SmoothStep(startX, targetX, time / 0.25f);
            pageRect.anchoredPosition = new Vector2(x, 0);
            yield return null;
        }
        pageRect.anchoredPosition = new Vector2(targetX, 0);
    }
}