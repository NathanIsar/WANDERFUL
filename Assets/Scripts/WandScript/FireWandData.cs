using UnityEngine;

[CreateAssetMenu(fileName = "New FireWand", menuName = "Wands/FireWand Data")]
public class FireWandData : WandData
{
    [Header("FireWand Specific")]
    public int pelletsPerShot = 9;
    public float spreadAngle = 2f; 
    public float pelletDamage = 5f; 
}
