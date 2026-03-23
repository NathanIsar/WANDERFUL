using UnityEngine;

[CreateAssetMenu(fileName = "LevelsDatabase", menuName = "Game/Levels Database")]
public class LevelsDatabase : ScriptableObject
{
    public LevelData[] levels;
}
