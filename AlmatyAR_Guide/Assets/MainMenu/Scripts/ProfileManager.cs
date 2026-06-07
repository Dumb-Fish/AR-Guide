using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using SQLite4Unity3d;
using System.IO;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Text;
using System.Collections;

public class ProfileManager : MonoBehaviour
{
    [Header("Главный экран профиля")]
    public TextMeshProUGUI profileNameText;
    public TextMeshProUGUI profileEmailText;
    public CanvasGroup editProfilePanel;

    [Header("Поля ввода (Редактирование)")]
    public TMP_InputField editNameInput;
    public TMP_InputField editEmailInput;
    public TMP_InputField editPasswordInput;
    public TMP_InputField editConfirmPasswordInput;

    [Header("Попап ошибок внутри настроек")]
    public CanvasGroup errorPopupGroup;
    public TextMeshProUGUI errorPopupText;

    [Header("Настройки сцен")]
    public string authSceneName = "StarterMenu";

    private SQLiteConnection db;

    void Start()
    {
        string dbPath = "";
#if UNITY_EDITOR
        dbPath = Path.Combine(Application.streamingAssetsPath, "Places.db");
#else
        dbPath = Path.Combine(Application.persistentDataPath, "Places.db");
#endif
        db = new SQLiteConnection(dbPath, SQLiteOpenFlags.ReadWrite);

        if (errorPopupGroup != null) SetPopupActive(false);
    }

    void OnEnable()
    {
        UpdateProfileUI();
    }

    public void UpdateProfileUI()
    {
        if (PlayerPrefs.HasKey("CurrentUserName"))
        {
            profileNameText.text = PlayerPrefs.GetString("CurrentUserName");
            profileEmailText.text = PlayerPrefs.GetString("CurrentUserEmail");
        }
        else
        {
            profileNameText.text = "Гость";
            profileEmailText.text = "Не авторизован";
        }
    }

    public void OpenEditProfile()
    {
        editProfilePanel.gameObject.SetActive(true);
        editProfilePanel.alpha = 1;
        editProfilePanel.interactable = true;
        editProfilePanel.blocksRaycasts = true;

        editNameInput.text = "";
        editEmailInput.text = "";
        editPasswordInput.text = "";
        editConfirmPasswordInput.text = "";

        SetPlaceholderText(editNameInput, PlayerPrefs.GetString("CurrentUserName"));
        SetPlaceholderText(editEmailInput, PlayerPrefs.GetString("CurrentUserEmail"));
        SetPlaceholderText(editPasswordInput, "Новый пароль...");
        SetPlaceholderText(editConfirmPasswordInput, "Повторите пароль...");
    }

    public void CloseEditProfile()
    {
        if (errorPopupGroup != null) SetPopupActive(false);
        editProfilePanel.gameObject.SetActive(false);
    }

    public void SaveProfileChanges()
    {
        int currentUserId = PlayerPrefs.GetInt("CurrentUserId", -1);
        if (currentUserId == -1) return;

        var userInDb = db.Table<User>().Where(u => u.id == currentUserId).FirstOrDefault();
        if (userInDb == null) return;

        string newName = editNameInput.text.Trim();
        if (!string.IsNullOrEmpty(newName))
        {
            userInDb.name = newName;
        }

        string newEmail = editEmailInput.text.Trim();
        if (!string.IsNullOrEmpty(newEmail))
        {
            if (!IsValidEmail(newEmail))
            {
                ShowError("Некорректный формат почты!");
                return;
            }

            var emailCheck = db.Table<User>().Where(u => u.email == newEmail && u.id != currentUserId).FirstOrDefault();
            if (emailCheck != null)
            {
                ShowError("Этот Email уже занят другим аккаунтом!");
                return;
            }
            userInDb.email = newEmail;
        }

        string newPassword = editPasswordInput.text;
        string confirmPassword = editConfirmPasswordInput.text;

        if (!string.IsNullOrEmpty(newPassword))
        {
            if (newPassword.Length < 5)
            {
                ShowError("Пароль должен быть длиннее 4 символов!");
                return;
            }

            if (newPassword != confirmPassword)
            {
                ShowError("Пароли не совпадают!");
                return;
            }

            userInDb.password_hash = HashPassword(newPassword);
        }

        db.Update(userInDb);

        PlayerPrefs.SetString("CurrentUserName", userInDb.name);
        PlayerPrefs.SetString("CurrentUserEmail", userInDb.email);
        PlayerPrefs.Save();

        UpdateProfileUI();
        CloseEditProfile();
    }

    public void LogOut()
    {
        PlayerPrefs.DeleteKey("CurrentUserId");
        PlayerPrefs.DeleteKey("CurrentUserName");
        PlayerPrefs.DeleteKey("CurrentUserEmail");
        PlayerPrefs.Save();

        SceneManager.LoadScene(authSceneName);
    }


    private void SetPlaceholderText(TMP_InputField input, string text)
    {
        if (input.placeholder != null)
        {
            TextMeshProUGUI placeholderText = input.placeholder.GetComponent<TextMeshProUGUI>();
            if (placeholderText != null) placeholderText.text = text;
        }
    }

    private bool IsValidEmail(string email)
    {
        return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }

    private string HashPassword(string password)
    {
        using (SHA256 sha256Hash = SHA256.Create())
        {
            byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++) builder.Append(bytes[i].ToString("x2"));
            return builder.ToString();
        }
    }

    private void ShowError(string message)
    {
        errorPopupText.text = message;
        StopAllCoroutines();
        StartCoroutine(ErrorPopupRoutine());
    }

    private IEnumerator ErrorPopupRoutine()
    {
        SetPopupActive(true);
        yield return new WaitForSeconds(2.5f);

        float elapsed = 0;
        while (elapsed < 0.4f)
        {
            elapsed += Time.deltaTime;
            errorPopupGroup.alpha = Mathf.Lerp(1, 0, elapsed / 0.4f);
            yield return null;
        }
        SetPopupActive(false);
    }

    private void SetPopupActive(bool isActive)
    {
        errorPopupGroup.alpha = isActive ? 1 : 0;
        errorPopupGroup.interactable = isActive;
        errorPopupGroup.blocksRaycasts = isActive;
    }
}