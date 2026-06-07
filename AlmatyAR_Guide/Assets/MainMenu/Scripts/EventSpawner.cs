using UnityEngine;
using SQLite4Unity3d;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Globalization;

public class EventSpawner : MonoBehaviour
{
    public GameObject eventPrefab;
    public Transform contentParent;

    void Start()
    {
        SpawnEvents();
    }

    public void SpawnEvents()
    {
        string dbPath = "";
    #if UNITY_EDITOR
        dbPath = Path.Combine(Application.streamingAssetsPath, "Places.db");
    #else
        dbPath = Path.Combine(Application.persistentDataPath, "Places.db");
    #endif
        var db = new SQLiteConnection(dbPath, SQLiteOpenFlags.ReadWrite);

        List<AppEvent> eventsList = db.Table<AppEvent>().ToList();

        var sortedList = eventsList.OrderByDescending(ev =>
            DateTime.ParseExact(ev.date_str, "dd.MM.yyyy", CultureInfo.InvariantCulture)
        ).Take(10);
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        foreach (AppEvent ev in sortedList)
        {
            GameObject newCard = Instantiate(eventPrefab, contentParent, false);
            newCard.GetComponent<EventCard>().SetupCard(ev);
        }
    }
}