using UnityEngine;
using SQLite4Unity3d;
using System.IO;
using System.Collections.Generic;
using System.Linq;

public class FavoritesSpawner : MonoBehaviour
{
    public static FavoritesSpawner Instance;

    public GameObject placeCardPrefab;
    public Transform contentParent;

    void Awake()
    {
        Instance = this;
    }

    void OnEnable()
    {
        SpawnFavorites();
    }

    public void SpawnFavorites()
    {
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        int currentUserId = PlayerPrefs.GetInt("CurrentUserId", -1);
        if (currentUserId == -1) return;

        string dbPath = "";
#if UNITY_EDITOR
        dbPath = Path.Combine(Application.streamingAssetsPath, "Places.db");
#else
        dbPath = Path.Combine(Application.persistentDataPath, "Places.db");
#endif
        var db = new SQLiteConnection(dbPath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create);
        db.CreateTable<FavoriteRecord>();
        List<FavoriteRecord> userFavs = db.Table<FavoriteRecord>().Where(f => f.user_id == currentUserId).ToList();

        List<Place> favList = new List<Place>();
        foreach (var record in userFavs)
        {
            var place = db.Table<Place>().Where(p => p.id == record.place_id).FirstOrDefault();
            if (place != null)
            {
                favList.Add(place);
            }
        }

        foreach (Place place in favList)
        {
            GameObject newCard = Instantiate(placeCardPrefab, contentParent, false);
            newCard.GetComponent<PlaceCard>().SetupCard(place);
        }
    }
}