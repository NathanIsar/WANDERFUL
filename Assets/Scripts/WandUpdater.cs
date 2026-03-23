using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class WandUpdater : MonoBehaviour
{
    public LevelsDatabase levelsDatabase;
    public List<bool> wands = new List<bool> { false, false, false };
    public List<GameObject> wandSlots;

    // Update is called once per frame
    void Update()
    {
        UpdateWandList();
    }

    public void UpdateWandList()
    {
        for (int i = 0; i < wands.Count; i++)
        {
            wandSlots[i].SetActive(wands[i]);
        }
    }

    public void LoadWandList(int Level)
    {
        var levelData = levelsDatabase.levels[Level];
        for (int i = 0; i < wands.Count; i++)
        {
            wands[i] = levelData.wandsUseable[i];
        }
    }
}
