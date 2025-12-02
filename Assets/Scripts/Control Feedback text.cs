using UnityEngine;
using TMPro;

public class ControlFeedbacktext : MonoBehaviour
{
    public string[] text;
    public Color[] colors;
    void Awake()
    {
        GetComponent<TMP_Text>().text = text[SceneController.Instance.feedback];
        GetComponent<TMP_Text>().color = colors[SceneController.Instance.feedback];
    }
}
