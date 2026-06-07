using UnityEngine;
using SQLite4Unity3d;
using System.IO;
using System.Collections.Generic;
using System.Linq;

public class CardSpawner : MonoBehaviour
{
    [Header("Настройки спавна")]
    public GameObject cardPrefab;
    public Transform contentParent;

    void Start()
    {
        SpawnCards();
    }

    public void SpawnCards()
    {
        string dbPath = "";
#if UNITY_EDITOR
        dbPath = Path.Combine(Application.streamingAssetsPath, "Places.db");
#else
        // На Android телефоне читаем из скрытой папки приложения
        dbPath = Path.Combine(Application.persistentDataPath, "Places.db");
#endif

        var db = new SQLiteConnection(dbPath, SQLiteOpenFlags.ReadWrite);
        List<Place> placesList = db.Table<Place>().Take(10).ToList();

        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        foreach (Place placeInfo in placesList)
        {
            GameObject newCard = Instantiate(cardPrefab, contentParent, false);

            PlaceCard cardScript = newCard.GetComponent<PlaceCard>();
            cardScript.SetupCard(placeInfo);
        }
    }
}