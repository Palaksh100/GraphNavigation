using UnityEngine;
using TMPro;

public class ControlTimer : MonoBehaviour
{
    public float time=0;
    public TMP_Text text;
    void Start()
    {
        time = 0;
    }

    void Update()
    {
        time += Time.deltaTime;
        text.text = "Time: " + time.ToString("F2");
    }
}
