using UnityEngine;
using SQLite4Unity3d;
using System.IO;
using System.Collections.Generic;
using System.Linq;

public class TutorSpawner : MonoBehaviour
{
    public GameObject tutorPrefab;
    public Transform contentParent;

    void Start() { SpawnTutors(); }

    public void SpawnTutors()
    {
        string dbPath = Path.Combine(Application.persistentDataPath, "Places.db");
        var db = new SQLiteConnection(dbPath, SQLiteOpenFlags.ReadWrite);

        List<TutorData> tutorsList = db.Table<TutorData>().ToList();

        foreach (var data in tutorsList)
        {
            GameObject newCard = Instantiate(tutorPrefab, contentParent, false);
            newCard.GetComponent<TutorCard>().Setup(data);
        }
    }
}