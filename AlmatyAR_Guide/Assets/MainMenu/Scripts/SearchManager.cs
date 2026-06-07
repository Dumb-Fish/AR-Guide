using UnityEngine;
using TMPro;
using SQLite4Unity3d;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class SearchManager : MonoBehaviour
{
    [Header("Управление окном (Canvas Group)")]
    public CanvasGroup searchPageGroup;

    [Header("UI Элементы")]
    public TMP_InputField searchInput;
    public Transform contentParent;
    public GameObject nothingFoundText;

    [Header("Префабы карточек")]
    public GameObject placePrefab;
    public GameObject tutorPrefab;

    private List<Place> allPlaces = new List<Place>();
    private List<TutorData> allTutors = new List<TutorData>();

    void Start()
    {
        searchPageGroup.gameObject.SetActive(true);

        CloseSearchPageImmediate();
    }

    void OnEnable()
    {
        LoadDataFromDatabase();
        searchInput.SetTextWithoutNotify("");

        searchInput.onValueChanged.RemoveAllListeners();
        searchInput.onValueChanged.AddListener(OnSearchTextChanged);

        OnSearchTextChanged("");
    }

    private void LoadDataFromDatabase()
    {
        string dbPath = "";
#if UNITY_EDITOR
        dbPath = Path.Combine(Application.streamingAssetsPath, "Places.db");
#else
        dbPath = Path.Combine(Application.persistentDataPath, "Places.db");
#endif
        var db = new SQLiteConnection(dbPath, SQLiteOpenFlags.ReadWrite);

        allPlaces = db.Table<Place>().ToList();
        allTutors = db.Table<TutorData>().ToList();
    }


    public void OpenSearchPage()
    {
        StopAllCoroutines();
        StartCoroutine(FadeSearchRoutine(searchPageGroup.alpha, 1f, 0.2f, true));
    }

    public void CloseSearchPage()
    {
        StopAllCoroutines();
        StartCoroutine(FadeSearchRoutine(searchPageGroup.alpha, 0f, 0.2f, false));
    }

    private void CloseSearchPageImmediate()
    {
        searchPageGroup.alpha = 0f;
        searchPageGroup.interactable = false;
        searchPageGroup.blocksRaycasts = false;
    }

    private IEnumerator FadeSearchRoutine(float startAlpha, float endAlpha, float duration, bool activate)
    {
        if (!activate)
        {
            searchPageGroup.interactable = false;
            searchPageGroup.blocksRaycasts = false;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            searchPageGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);
            yield return null;
        }

        searchPageGroup.alpha = endAlpha;

        searchPageGroup.interactable = activate;
        searchPageGroup.blocksRaycasts = activate;

        if (!activate)
        {
            searchInput.text = "";
        }
    }
    public void OnSearchTextChanged(string query)
    {
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        query = query.Trim().ToLower();

        List<Place> filteredPlaces;
        List<TutorData> filteredTutors;

        if (string.IsNullOrEmpty(query))
        {
            filteredPlaces = allPlaces;
            filteredTutors = allTutors;
        }
        else
        {
            filteredPlaces = allPlaces
                .Where(p => p.name.ToLower().Contains(query))
                .OrderBy(p => p.name.ToLower().IndexOf(query))
                .ToList();

            filteredTutors = allTutors
                .Where(t => t.title.ToLower().Contains(query))
                .OrderBy(t => t.title.ToLower().IndexOf(query))
                .ToList();
        }

        foreach (Place place in filteredPlaces)
        {
            GameObject newCard = Instantiate(placePrefab, contentParent, false);
            newCard.GetComponent<PlaceCard>().SetupCard(place);
        }

        foreach (TutorData tutor in filteredTutors)
        {
            GameObject newCard = Instantiate(tutorPrefab, contentParent, false);
            newCard.GetComponent<TutorCard>().Setup(tutor); 
        }

        bool hasResults = (filteredPlaces.Count > 0 || filteredTutors.Count > 0);
        nothingFoundText.SetActive(!hasResults);
    }
}