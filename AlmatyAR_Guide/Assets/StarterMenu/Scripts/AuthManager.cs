using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Text;
using SQLite4Unity3d;
using System.IO;
using System.Collections;

public class AuthManager : MonoBehaviour
{
    [Header("Слои UI (Панели)")]
    public CanvasGroup loginLayer;
    public CanvasGroup registerLayer;

    [Header("Поля ввода: Вход")]
    public TMP_InputField loginEmailInput;
    public TMP_InputField loginPasswordInput;

    [Header("Поля ввода: Регистрация")]
    public TMP_InputField regNameInput;
    public TMP_InputField regEmailInput;
    public TMP_InputField regPasswordInput;
    public TMP_InputField regConfirmPasswordInput;

    [Header("Всплывающее окно (Popup)")]
    public CanvasGroup popupGroup;
    public TextMeshProUGUI popupText;

    [Header("Настройки")]
    public string nextSceneName = "MainMenu";

    private SQLiteConnection db;

    void Start()
    {
        string dbPath = "";
#if UNITY_EDITOR
        dbPath = Path.Combine(Application.streamingAssetsPath, "Places.db");
#else
        dbPath = Path.Combine(Application.persistentDataPath, "Places.db");
#endif
        db = new SQLiteConnection(dbPath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create);
        db.CreateTable<User>();

        if (popupGroup != null) SetLayerActive(popupGroup, false);

        SetLayerActive(loginLayer, true);
        SetLayerActive(registerLayer, false);

        Application.targetFrameRate = 60;
    }

    public void SwitchToRegister()
    {
        StartCoroutine(ToggleLayersRoutine(loginLayer, registerLayer));
    }

    public void SwitchToLogin()
    {
        StartCoroutine(ToggleLayersRoutine(registerLayer, loginLayer));
    }

    public void OnLoginClick()
    {
        string email = loginEmailInput.text.Trim();
        string password = loginPasswordInput.text;

        if (email == "timyr@gmail.com" && password == "admin123")
        {
            Debug.Log("Вход выполнен от имени Администратора!");

            SceneManager.LoadScene("AdminScene");

            return;
        }

        if (!IsValidEmail(email))
        {
            ShowPopup("Введите корректный Email!");
            return;
        }

        var user = db.Table<User>().Where(u => u.email == email).FirstOrDefault();

        if (user == null)
        {
            ShowPopup("Пользователь не найден!");
            return;
        }

        if (user.password_hash == HashPassword(password))
        {
            SaveUserSession(user);
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            ShowPopup("Неверный пароль!");
        }
    }

    public void OnRegisterClick()
    {
        string name = regNameInput.text.Trim();
        string email = regEmailInput.text.Trim();
        string password = regPasswordInput.text;
        string confirmPassword = regConfirmPasswordInput.text;

        if (string.IsNullOrEmpty(name))
        {
            ShowPopup("Введите ваше имя!");
            return;
        }

        if (!IsValidEmail(email))
        {
            ShowPopup("Некорректный формат Email!");
            return;
        }

        if (password.Length < 5)
        {
            ShowPopup("Пароль должен быть длиннее 4 символов!");
            return;
        }

        if (password != confirmPassword)
        {
            ShowPopup("Пароли не совпадают!");
            return;
        }

        var existingUser = db.Table<User>().Where(u => u.email == email).FirstOrDefault();
        if (existingUser != null)
        {
            ShowPopup("Этот Email уже занят!");
            return;
        }

        var newUser = new User
        {
            name = name,
            email = email,
            password_hash = HashPassword(password)
        };
        db.Insert(newUser);

        var registeredUser = db.Table<User>().Where(u => u.email == email).FirstOrDefault();

        SaveUserSession(registeredUser);
        SceneManager.LoadScene(nextSceneName);
    }

    private void SaveUserSession(User user)
    {
        PlayerPrefs.SetInt("CurrentUserId", user.id);
        PlayerPrefs.SetString("CurrentUserName", user.name);
        PlayerPrefs.SetString("CurrentUserEmail", user.email);
        PlayerPrefs.Save();
    }

    private bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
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

    private void ShowPopup(string message)
    {
        popupText.text = message;
        StopAllCoroutines();
        StartCoroutine(PopupRoutine());
    }

    private IEnumerator PopupRoutine()
    {
        SetLayerActive(popupGroup, true);
        yield return new WaitForSeconds(2.0f);

        float elapsed = 0;
        while (elapsed < 0.4f)
        {
            elapsed += Time.deltaTime;
            popupGroup.alpha = Mathf.Lerp(1, 0, elapsed / 0.4f);
            yield return null;
        }
        SetLayerActive(popupGroup, false);
    }

    private IEnumerator ToggleLayersRoutine(CanvasGroup from, CanvasGroup to)
    {
        from.interactable = false;
        from.blocksRaycasts = false;

        float elapsed = 0;
        while (elapsed < 0.25f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / 0.25f;
            from.alpha = Mathf.Lerp(1, 0, t);
            yield return null;
        }
        from.alpha = 0;

        to.alpha = 0;
        while (elapsed < 0.5f)
        {
            elapsed += Time.deltaTime;
            float t = (elapsed - 0.25f) / 0.25f;
            to.alpha = Mathf.Lerp(0, 1, t);
            yield return null;
        }
        SetLayerActive(to, true);
    }

    private void SetLayerActive(CanvasGroup group, bool isActive)
    {
        group.alpha = isActive ? 1 : 0;
        group.interactable = isActive;
        group.blocksRaycasts = isActive;
    }
}