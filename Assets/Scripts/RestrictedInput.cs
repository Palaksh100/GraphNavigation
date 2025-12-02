using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class RestrictedInput : MonoBehaviour
{
    private TMP_InputField inputField;
    public List<string> specialFunctions = new List<string>();
    private char lastChar = '\0';
    int caretPos = 0;

    void Start()
    {
        inputField = GetComponent<TMP_InputField>();
        inputField.onValidateInput += ValidateChar;
    }

    void Update()
    {
        if (!inputField.isFocused && EventSystem.current.currentSelectedGameObject != gameObject)
        {
            inputField.ActivateInputField(); 
            inputField.selectionAnchorPosition = caretPos;
            inputField.selectionFocusPosition = caretPos;
            EventSystem.current.SetSelectedGameObject(inputField.gameObject);
        }
        else caretPos = inputField.caretPosition;

        if (Input.GetKeyDown(KeyCode.LeftArrow) && caretPos > 0)
        {
            caretPos++;
            foreach (var func in specialFunctions)
            {
                if (caretPos >= func.Length)
                {
                    string beforeCaret = inputField.text.Substring(caretPos - func.Length, func.Length);
                    if (beforeCaret == func)
                    {
                        inputField.caretPosition = caretPos - func.Length;
                        return;
                    }
                }
            }
            inputField.caretPosition = caretPos - 1; 
            inputField.ForceLabelUpdate();
        }

        if (Input.GetKeyDown(KeyCode.RightArrow) && caretPos < inputField.text.Length)
        {
            caretPos--;
            foreach (var func in specialFunctions)
            {
                if (caretPos + func.Length <= inputField.text.Length)
                {
                    string afterCaret = inputField.text.Substring(caretPos, func.Length);
                    if (afterCaret == func)
                    {
                        inputField.caretPosition = caretPos + func.Length;
                        return;
                    }
                }
            }
            inputField.caretPosition = caretPos + 1; 
            inputField.ForceLabelUpdate();
        }

        if (inputField.isFocused && Input.GetKeyDown(KeyCode.Backspace))
        {
            HandleSmartBackspace();
        }

        lastChar = inputField.caretPosition > 0 ? inputField.text[inputField.caretPosition - 1] : '\0';
    }

    private char ValidateChar(string text, int charIndex, char addedChar)
    {
        string allowed = "0123456789xX+-().,";

        if (allowed.Contains(addedChar.ToString()))
            return addedChar;

        return '\0'; 
    }

    private void HandleSmartBackspace()
    {
        inputField.text = inputField.text.Insert(inputField.caretPosition, lastChar.ToString());
        inputField.caretPosition++;
        int caretPos = inputField.caretPosition;

        if (caretPos == 0) return;

        foreach (var func in specialFunctions)
        {
            if (caretPos >= func.Length)
            {
                string beforeCaret = inputField.text.Substring(caretPos - func.Length, func.Length);

                if (beforeCaret == func)
                {

                    inputField.text = inputField.text.Remove(caretPos - func.Length, func.Length);
                    inputField.caretPosition = caretPos - func.Length;
                    return;
                }
            }
        }

        inputField.text = inputField.text.Remove(caretPos - 1, 1);
        inputField.caretPosition = caretPos - 1;
    }

    public void Clear()
    {
        inputField.text = "";
    }

    public void InsertText(string textToInsert)
    {
        inputField.text = inputField.text.Insert(caretPos, textToInsert);
        caretPos += textToInsert.Length;
        inputField.ForceLabelUpdate();
        inputField.caretPosition = caretPos;
        Debug.Log(inputField.caretPosition);
    }
}
