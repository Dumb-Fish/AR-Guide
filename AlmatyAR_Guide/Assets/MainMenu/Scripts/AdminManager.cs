using UnityEngine;
using TMPro;
using SQLite4Unity3d;
using System.IO;

public class AdminManager : MonoBehaviour
{
    [Header("UI для удаления")]
    public TMP_InputField userIdInput;
    public TMP_InputField placeIdInput;

    private SQLiteConnection GetDatabaseConnection()
    {
        string dbPath = "";
#if UNITY_EDITOR
        dbPath = Path.Combine(Application.streamingAssetsPath, "Places.db");
#else
        dbPath = Path.Combine(Application.persistentDataPath, "Places.db");
#endif
        return new SQLiteConnection(dbPath, SQLiteOpenFlags.ReadWrite);
    }

    public void DeleteUser()
    {
        if (int.TryParse(userIdInput.text, out int userId))
        {
            var db = GetDatabaseConnection();

            db.Execute("DELETE FROM Users WHERE id = ?", userId);

            db.Execute("DELETE FROM Comments WHERE user_id = ?", userId);
            db.Execute("DELETE FROM UserFavorites WHERE user_id = ?", userId);

            Debug.Log($"Пользователь с ID {userId} и все его данные полностью удалены.");
            userIdInput.text = ""; 
        }
    }

    public void DeletePlace()
    {
        if (int.TryParse(placeIdInput.text, out int placeId))
        {
            var db = GetDatabaseConnection();

            db.Execute("DELETE FROM Places WHERE id = ?", placeId);

            db.Execute("DELETE FROM Comments WHERE place_id = ?", placeId);
            db.Execute("DELETE FROM UserFavorites WHERE place_id = ?", placeId);

            Debug.Log($"Место с ID {placeId} удалено из базы.");
            placeIdInput.text = "";
        }
    }

    public void ExitAdminPanel()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("StarterMenu");
    }
}