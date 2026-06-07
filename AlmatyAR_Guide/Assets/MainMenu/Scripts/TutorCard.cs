using UnityEngine;
using UnityEngine.UI;

public class TutorCard : MonoBehaviour
{
    public Image cardImage;
    private TutorData myData;

    public void Setup(TutorData data)
    {
        myData = data;
        cardImage.sprite = Resources.Load<Sprite>("Images/" + data.image_name);

        GetComponent<Button>().onClick.AddListener(() => {
            // Передаем данные в универсальную страницу
            InfoPage.Instance.Open(myData.title, myData.full_text, myData.image_name);
        });
    }
}