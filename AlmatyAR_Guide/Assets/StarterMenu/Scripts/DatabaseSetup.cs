using UnityEngine;
using System.IO;
using UnityEngine.Networking;

public class DatabaseSetup : MonoBehaviour
{
    void Awake()
    {
        string dbName = "Places.db";
        string filepath = Path.Combine(Application.persistentDataPath, dbName);

        if (!File.Exists(filepath))
        {
            Debug.Log("Установка новой базы данных на устройство...");
            string sourcePath = Path.Combine(Application.streamingAssetsPath, dbName);

            if (Application.platform == RuntimePlatform.Android)
            {
                var loadDb = UnityWebRequest.Get(sourcePath);
                loadDb.SendWebRequest();

                while (!loadDb.isDone) { }

                File.WriteAllBytes(filepath, loadDb.downloadHandler.data);
            }
            else
            {
                File.Copy(sourcePath, filepath);
            }
        }
    }
}