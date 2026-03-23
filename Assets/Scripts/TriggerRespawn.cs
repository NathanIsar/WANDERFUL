using UnityEngine;

public class TriggerRespawn : MonoBehaviour
{
    [SerializeField] public HealthBar healthBarRef;

    private void Start()
    {
        healthBarRef = GameObject.FindGameObjectWithTag("HealthBar").GetComponent<HealthBar>();
    }

    private void Update()
    {
        EnsureHealthbar();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the object that entered the trigger has the "Player" tag
        if (other.CompareTag("Player"))
        {
            // Start the respawn coroutine from the RespawnManager
            if (healthBarRef != null)
                healthBarRef.Die();
            else
                Debug.LogWarning("healthBarRef reference is missing!");
        }
    }

    private void EnsureHealthbar()
    {
        if (healthBarRef != null)
            return;

        var healthBar = GameObject.FindGameObjectWithTag("HealthBar").GetComponent<HealthBar>();
        if (healthBar != null)
        {
            healthBarRef = healthBar;
            return;
        }
    }
}
