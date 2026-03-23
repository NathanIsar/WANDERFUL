using UnityEngine;
using UnityEngine.Audio;

public class Enemy : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 50f;
    [SerializeField] private float currentHealth;
    private EnemyBehaviour enemyBehaviour;
    public AudioSource audioSource;
    public AudioClip deathSound;
    public AudioClip hitSound;

    void Start()
    {
        currentHealth = maxHealth;
        enemyBehaviour = GetComponent<EnemyBehaviour>();
        Debug.Log($"Enemy {gameObject.name} initialisé avec {maxHealth} HP");

    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        PlaySound(hitSound, 0.2f);

        Debug.Log($"{gameObject.name} a reçu {damage} dégâts. Vie restante : {currentHealth:F1}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Debug.Log($"{gameObject.name} est mort.");
            Die();
        }
    }

    protected void PlaySound(AudioClip clip, float volume = 1f)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip, volume);
        }
    }

    private void Die()
    {
        if (enemyBehaviour != null) 
        {
            enemyBehaviour.Die();
          
            PlaySound(deathSound, 0.3f);

        }
        else
        {
            Debug.LogError("Impossible d'appeler Die() : enemyBehaviour est null !");
            Destroy(gameObject); 
        }
    }

}
