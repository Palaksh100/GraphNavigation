using UnityEngine;
using System.Collections.Generic;
using System;

[System.Serializable]
public struct ButtonData
{
    public string label;
    public string insertText;
    public ButtonData(string label, string insertText)
    {
        this.label = label;
        this.insertText = insertText;
    }
}

[System.Serializable]
public class ButtonRow
{
    public List<ButtonData> buttons = new List<ButtonData>();
}