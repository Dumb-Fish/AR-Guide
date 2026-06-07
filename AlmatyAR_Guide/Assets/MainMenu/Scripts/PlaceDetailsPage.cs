using SQLite4Unity3d;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlaceDetailsPage : MonoBehaviour
{
    public static PlaceDetailsPage Instance;

    [Header("UI Элементы: Основные")]
    public RectTransform pageRect;
    public Image mainImage;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI contentText;

    [Header("Кнопки")]
    public GameObject arButton;
    public GameObject mapButton;

    [Header("Кнопка Избранного")]
    public Image heartIcon;
    public Sprite heartEmpty;
    public Sprite heartFull;

    [Header("Секция Комментариев (Основная)")]
    public Transform commentsParent;
    public GameObject commentPrefab;
    public GameObject openAddCommentButton;
    public GameObject deleteCommentButton;

    [Header("Страница (Слой) добавления коммента")]
    public CanvasGroup addCommentPanel;
    public TMP_InputField addCommentInput;

    private string currentMapUrl;
    private float slideWidth;
    private Place currentData;

    public static GameObject globalMainMenu;

    void Awake() => Instance = this;

    void Start()
    {
        if (pageRect == null) pageRect = GetComponent<RectTransform>();
        slideWidth = pageRect.rect.width;
        pageRect.anchoredPosition = new Vector2(slideWidth, 0);

        if (addCommentPanel != null)
        {
            addCommentPanel.alpha = 0;
            addCommentPanel.interactable = false;
            addCommentPanel.blocksRaycasts = false;
            addCommentPanel.gameObject.SetActive(false);
        }
    }

    private SQLiteConnection GetDbConnection()
    {
        string dbPath = "";
#if UNITY_EDITOR
        dbPath = Path.Combine(Application.streamingAssetsPath, "Places.db");
#else
        dbPath = Path.Combine(Application.persistentDataPath, "Places.db");
#endif
        var db = new SQLiteConnection(dbPath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create);
        db.CreateTable<Comment>();
        return db;
    }

    public void OpenPlace(Place data)
    {
        currentData = data;

        titleText.text = data.name;
        contentText.text = data.full_desc;

        if (!string.IsNullOrEmpty(data.image_name))
            mainImage.sprite = Resources.Load<Sprite>("Images/" + data.image_name);

        arButton.SetActive(!string.IsNullOrEmpty(data.model_name));

        if (!string.IsNullOrEmpty(data.map_url))
        {
            mapButton.SetActive(true);
            currentMapUrl = data.map_url;
        }
        else
        {
            mapButton.SetActive(false);
        }

        UpdateHeartUI();
        LoadComments();

        StopAllCoroutines();
        StartCoroutine(Slide(0));
    }


    public void LoadComments()
    {
        foreach (Transform child in commentsParent) Destroy(child.gameObject);

        var db = GetDbConnection();
        var comments = db.Table<Comment>().Where(c => c.place_id == currentData.id).ToList();

        int currentUserId = PlayerPrefs.GetInt("CurrentUserId", -1);
        bool hasMyComment = false;

        foreach (var c in comments)
        {
            GameObject newComment = Instantiate(commentPrefab, commentsParent, false);
            newComment.GetComponent<CommentCard>().Setup(c.user_name, c.text);

            if (c.user_id == currentUserId) hasMyComment = true;
        }

        if (currentUserId == -1)
        {
            // Гость
            openAddCommentButton.SetActive(false);
            deleteCommentButton.SetActive(false);
        }
        else if (hasMyComment)
        {
            // Уже есть коммент
            openAddCommentButton.SetActive(false);
            deleteCommentButton.SetActive(true);
        }
        else
        {
            openAddCommentButton.SetActive(true);
            deleteCommentButton.SetActive(false);
        }
    }


    public void OpenAddCommentPage()
    {
        addCommentInput.text = "";

        addCommentPanel.gameObject.SetActive(true);
        addCommentPanel.alpha = 1;
        addCommentPanel.interactable = true;
        addCommentPanel.blocksRaycasts = true;
    }

    public void CloseAddCommentPage()
    {
        addCommentPanel.alpha = 0;
        addCommentPanel.interactable = false;
        addCommentPanel.blocksRaycasts = false;
        addCommentPanel.gameObject.SetActive(false);
    }

    public void SubmitComment()
    {
        int currentUserId = PlayerPrefs.GetInt("CurrentUserId", -1);
        string text = addCommentInput.text.Trim();

        if (currentUserId == -1 || string.IsNullOrEmpty(text)) return;

        var db = GetDbConnection();

        var newComment = new Comment
        {
            place_id = currentData.id,
            user_id = currentUserId,
            user_name = PlayerPrefs.GetString("CurrentUserName", "Турист"),
            text = text
        };

        db.Insert(newComment);

        CloseAddCommentPage();
        LoadComments();
    }

    public void DeleteComment()
    {
        int currentUserId = PlayerPrefs.GetInt("CurrentUserId", -1);
        if (currentUserId == -1) return;

        var db = GetDbConnection();
        var myComment = db.Table<Comment>().Where(c => c.place_id == currentData.id && c.user_id == currentUserId).FirstOrDefault();

        if (myComment != null)
        {
            db.Delete(myComment);
            LoadComments();
        }
    }


    public void ToggleFavorite()
    {
        if (currentData == null) return;

        int currentUserId = PlayerPrefs.GetInt("CurrentUserId", -1);
        if (currentUserId == -1) return; // Гости не могут добавлять в избранное

        var db = GetDbConnection();
        db.CreateTable<FavoriteRecord>(); // Гарантируем наличие таблицы

        // Ищем, есть ли уже это место в избранном у этого юзера
        var existingRecord = db.Table<FavoriteRecord>()
            .Where(f => f.user_id == currentUserId && f.place_id == currentData.id)
            .FirstOrDefault();

        if (existingRecord != null)
        {
            // Если уже есть — удаляем из избранного
            db.Delete(existingRecord);
        }
        else
        {
            // Если нет — добавляем новую пару
            var newRecord = new FavoriteRecord
            {
                user_id = currentUserId,
                place_id = currentData.id
            };
            db.Insert(newRecord);
        }

        UpdateHeartUI();
    }

    private void UpdateHeartUI()
    {
        if (heartIcon == null || currentData == null) return;

        int currentUserId = PlayerPrefs.GetInt("CurrentUserId", -1);
        if (currentUserId == -1)
        {
            heartIcon.sprite = heartEmpty;
            return;
        }

        var db = GetDbConnection();
        db.CreateTable<FavoriteRecord>();

        var existingRecord = db.Table<FavoriteRecord>()
            .Where(f => f.user_id == currentUserId && f.place_id == currentData.id)
            .FirstOrDefault();

        heartIcon.sprite = (existingRecord != null) ? heartFull : heartEmpty;
    }

    public void OnMapClick()
    {
        if (!string.IsNullOrEmpty(currentMapUrl))
            Application.OpenURL(currentMapUrl);
    }

    public void ClosePage()
    {
        StartCoroutine(Slide(slideWidth));
        FavoritesSpawner.Instance?.SpawnFavorites();
    }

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

    public void OnARButtonClick()
    {
        globalMainMenu = transform.root.gameObject;
        globalMainMenu.SetActive(false);
        SceneManager.LoadScene("SampleScene", LoadSceneMode.Additive);
    }
}