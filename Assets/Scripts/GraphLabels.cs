using UnityEngine;
using TMPro;

public class GraphLabels : MonoBehaviour
{
    public float x_min = -20f;
    public float x_max = 100f;
    public float y_min = -20f;
    public float y_max = 100f;
    public float tickSpacing = 1f;
    public GameObject labelPrefab;
    public GameObject xMarkPrefab;
    public GameObject yMarkPrefab;
    public Transform xAxis;
    public Transform yAxis;
    public Transform player;

    void Start()
    {
        LabelXAxis();
        LabelYAxis();
    }

    void Update()
    {
        xAxis.position = player.position.y * Vector3.up;
        yAxis.position = player.position.x * Vector3.right;
    }

    void LabelXAxis()
    {
        for (float x = x_min; x <= x_max; x += tickSpacing)
        {
            GameObject xMark = Instantiate(xMarkPrefab, new Vector3(x, 0, 0), Quaternion.identity);
            GameObject label = Instantiate(labelPrefab, new Vector3(x, -0.8f, 0), Quaternion.identity);
            label.transform.SetParent(xAxis, true);
            xMark.transform.SetParent(xAxis, true);
            label.GetComponent<TextMeshPro>().text = x.ToString("0");
        }
    }

    void LabelYAxis()
    {
        for (float y = y_min; y <= y_max; y += tickSpacing)
        {
            GameObject yMark = Instantiate(yMarkPrefab, new Vector3(0, y, 0), Quaternion.identity);
            GameObject label = Instantiate(labelPrefab, new Vector3(-0.2f * y.ToString("0").Length-0.2f, y, 0), Quaternion.identity);
            label.transform.SetParent(yAxis, true);
            yMark.transform.SetParent(yAxis, true);
            label.GetComponent<TextMeshPro>().text = y.ToString("0");
        }
    }
}
