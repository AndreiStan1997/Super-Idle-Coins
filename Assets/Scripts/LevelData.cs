using UnityEngine;

[CreateAssetMenu(menuName = "Idle Game/Level")]
public class LevelData : ScriptableObject
{
    public string levelName;

    public enum GoalType
    {
        Yellow,
        Green,
        Blue
    }

    public GoalType goalType;

    public double targetAmount;
}