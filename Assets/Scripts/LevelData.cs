using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "LevelData", menuName = "Scriptable Objects/LevelData")]
public class LevelData : ScriptableObject
{
    public float[] checkpoints;
    public ButtonRow[] ButtonDatas;
    public float TotalTime;
}
