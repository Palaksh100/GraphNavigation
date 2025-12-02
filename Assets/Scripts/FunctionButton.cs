using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FunctionButton : MonoBehaviour
{
    public string insertText;
    private RestrictedInput inputFieldScript;
    private TMP_Text label;

    public void Setup(string labelText, string textToInsert, RestrictedInput inputRef)
    {
        insertText = textToInsert;
        inputFieldScript = inputRef;
        label = GetComponentInChildren<TMP_Text>();
        label.text = labelText;

        GetComponent<Button>().onClick.AddListener(OnButtonClick);
    }

    private void OnButtonClick()
    {
        if (inputFieldScript != null)
        {
            inputFieldScript.InsertText(insertText);
        }
    }
}
