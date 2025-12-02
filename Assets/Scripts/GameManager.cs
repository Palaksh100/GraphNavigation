using UnityEngine;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public LevelData levelData;
    private int currentCheckpoint = 0;
    public CartesianGraph graph;
    public GameObject player;
    public LineRenderer PlotLine;
    public TMP_InputField inputField;
    public TMP_Text instructionText;
    public TMP_Text pathCount;
    public FunctionButtonSpawner Spawner;
    public ControlTimer timeController;
    public float moveSpeed = 5f;
    public float current_x=0f;
    public float current_y=0f;
    public float target_x;
    public GameObject[] HideObjects;

    private System.Func<float, float> currentFunction;
    void Awake()
    {
        Instance = this;
        player = GameObject.FindGameObjectWithTag("Player");
        graph = FindFirstObjectByType<CartesianGraph>();
        inputField = FindFirstObjectByType<TMP_InputField>();
        Spawner = FindFirstObjectByType<FunctionButtonSpawner>();
        instructionText = GameObject.FindGameObjectWithTag("Instructions").GetComponent<TMP_Text>();
        pathCount = GameObject.FindGameObjectWithTag("Path Count").GetComponent<TMP_Text>();
        timeController = FindFirstObjectByType<ControlTimer>();
        PlotLine = GameObject.FindGameObjectWithTag("Plot Line").GetComponent<LineRenderer>();
    }

    void Start()
    {
        ShowNextTarget();
    }
    public void OnGoButton()
    {
        float xStart = current_x;
        float xEnd = target_x;
        string expr = inputField.text;
        currentFunction = graph.CreateFunction(expr);
        Debug.Log(currentFunction(5));

        StopAllCoroutines();
        StartCoroutine(MoveAlongCurve(xStart, xEnd));
    }

    void ShowNextTarget()
    {

        target_x = levelData.checkpoints[currentCheckpoint + 1];
        instructionText.text = $"TARGET: Reach x = {target_x}";
        pathCount.text = $"Path: {currentCheckpoint+1}/{levelData.checkpoints.Length-1}";
        Spawner.SpawnButtons(levelData.ButtonDatas[currentCheckpoint].buttons);
    }

    public void OnPieceComplete(float y)
    {
        inputField.GetComponent<RestrictedInput>().Clear();
        currentCheckpoint++;
        current_x = levelData.checkpoints[currentCheckpoint];
        current_y = y;
        Debug.Log(currentFunction(5));
        if (currentCheckpoint >= levelData.checkpoints.Length - 1)
        {
            float x = timeController.time/levelData.TotalTime;
            int k;
            if (x <= 1f) k = 0;
            else if (x <= 1.5f) k = 1;
            else if (x <= 2f) k = 2;
            else k = 3;
                SceneController.Instance.Complete(k);
        }
        else
        {
            ShowNextTarget();
        }
    }

    public void Lose()
    {
        Debug.Log("You Lose");
        instructionText.text = $"You Lose";
    }
    private IEnumerator MoveAlongCurve(float xStart, float xEnd)
    {
        if (currentFunction == null) yield break;
        foreach (GameObject Object in HideObjects)
        {
            Object.SetActive(false);
        }
        PlotLine.enabled = false;

        Vector3[] points = graph.SampleFunction(currentFunction, xStart, xEnd, graph.resolution);

        foreach (var p in points)
        {
            Vector3 target = new Vector3(p.x, p.y, player.transform.position.z);
            while ((player.transform.position - target).sqrMagnitude > 0.001f)
            {
                player.transform.position = Vector3.MoveTowards(player.transform.position, target, moveSpeed * Time.deltaTime);
                yield return null;
            }
            player.transform.position = target;
            yield return null;
        }

        foreach (GameObject Object in HideObjects)
        {
            Object.SetActive(true);
        }

        OnPieceComplete(points[points.Length - 1].y);
    }
}
