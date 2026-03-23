using UnityEngine;

[CreateAssetMenu(fileName = "New Wand", menuName = "Weapons/Wand Data")]
public class WandData : ScriptableObject
{
    [Header("Base Stats")]
    public string weaponName;
    public float damage = 10f;
    public float range = 100f;
    public float fireRate = 0.1f; 

    [Header("Visual & Audio")]
    public GameObject muzzleFlashPrefab;
    public GameObject impactEffectPrefab;
    public AudioClip impactSound;

    [Header("Animation")]
    public string attackTrigger = "Attack";
    public string castingBool = "isCasting";
    public string attackingBool = "isAttacking";
    public bool useCastingPhase; 
}
