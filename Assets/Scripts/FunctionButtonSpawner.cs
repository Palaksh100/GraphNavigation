using System.Collections.Generic;
using UnityEngine;

public class FunctionButtonSpawner : MonoBehaviour
{
    public GameObject buttonPrefab;
    public RestrictedInput restrictedInput; 

    public void SpawnButtons(List<ButtonData> buttons)
    {
        ClearButtons();
        restrictedInput.specialFunctions.Clear();

        foreach (var data in buttons)
        {
            GameObject btnObj = Instantiate(buttonPrefab, transform).transform.GetChild(0).gameObject;
            FunctionButton funcBtn = btnObj.GetComponent<FunctionButton>();
            funcBtn.Setup(data.label, data.insertText, restrictedInput);
            restrictedInput.specialFunctions.Add(data.insertText);
        }
    }
    

    private void ClearButtons()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }

    void CreateButton(string label, string insertText)
    {
        GameObject btnObj = Instantiate(buttonPrefab, transform);
        FunctionButton funcBtn = btnObj.GetComponent<FunctionButton>();
        funcBtn.Setup(label, insertText, restrictedInput);
    }
}
