using UnityEngine;
using TMPro;

public class CommentCard : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI commentText;

    public void Setup(string authorName, string text)
    {
        nameText.text = authorName;
        commentText.text = text;
    }
}