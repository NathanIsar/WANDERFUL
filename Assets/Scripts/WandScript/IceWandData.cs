using UnityEngine;

[CreateAssetMenu(fileName = "New IceWand", menuName = "Wands/IceWand Data")]
public class IceWandData : WandData
{
    [Header("Laser Specific")]
    public float damagePerSecond; 
    public float beamWidth = 0.1f;
    public Color beamColor = Color.cyan;

    [Header("Ice Effects")]
    public float slowEffect = 0.5f;
    public float slowDuration = 2f;
}