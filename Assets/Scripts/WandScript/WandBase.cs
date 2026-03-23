using UnityEngine;

public abstract class WandBase : MonoBehaviour
{
    [Header("References")]
    public WandData weaponData;
    public Transform firePoint;
    public Animator animator;
    public AudioSource audioSource;
    public AudioSource loopAudioSource;

    [Header("Layers")]
    public LayerMask hitLayers;

    [Header("Mana Cost")]
    [SerializeField] protected float manaCost = 10f; 
    [SerializeField] protected float manaCostPerSecond = 15f;

    protected float nextFireTime = 0f;
    protected bool isFiring = false;
    protected bool isCasting = false;

    protected virtual void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
            if (animator != null)
            {
                Debug.Log($"Animator trouvé dans les enfants de {gameObject.name}");
            }
        }
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                Debug.Log($"[WandBase] Création d'un AudioSource principal sur {gameObject.name}");
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        if (audioSource.isPlaying)
            audioSource.Stop();
        CreateLoopAudioSource();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (firePoint == null)
            Debug.LogWarning($"FirePoint non assigné sur {gameObject.name}");
    }

    protected void PlaySound(AudioClip clip, float volume = 1f)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip, volume);
        }
    }

    private void CreateLoopAudioSource()
    {
        AudioSource[] sources = GetComponents<AudioSource>();
        Debug.Log($"[WandBase] Nombre d'AudioSource trouvés : {sources.Length}");

        if (sources.Length > 1)
        {
            loopAudioSource = sources[1];
            Debug.Log($"[WandBase] LoopAudioSource assigné depuis source existante");
        }
        else
        {
            loopAudioSource = gameObject.AddComponent<AudioSource>();
            Debug.Log($"[WandBase] LoopAudioSource créé dynamiquement");
        }

        loopAudioSource.playOnAwake = false;
        loopAudioSource.loop = true;
        loopAudioSource.clip = null; 
        if (loopAudioSource.isPlaying) 
            loopAudioSource.Stop();
        Debug.Log($"[WandBase] LoopAudioSource configuré : loop={loopAudioSource.loop}, playOnAwake={loopAudioSource.playOnAwake}");
    }

    protected virtual void Update()
    {
        HandleInput();
    }

    protected abstract void HandleInput();

    protected abstract void Fire();

    protected virtual void StopContinuousAttack()
    {
        isFiring = false;
    }

    protected virtual bool CanFire()
    {
        bool cooldownReady = Time.time >= nextFireTime;
        bool notCasting = !isCasting;
        bool hasMana = CheckMana(manaCost);

        if (animator != null)
        {
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            bool isInIdleOrReady = stateInfo.IsName("IdleIce") || stateInfo.normalizedTime >= 0.95f;

            if (!hasMana)
            {
                Debug.Log($"Impossible de tirer : pas assez de mana (requis: {manaCost})");
            }

            return cooldownReady && notCasting  && isInIdleOrReady && hasMana;
        }

        return cooldownReady && notCasting && hasMana;
    }

    protected bool CheckMana(float cost)
    {
        if (ManaBar.Instance != null)
        {
            return ManaBar.Instance.HasEnoughMana(cost);
        }
        else
        {
            Debug.LogWarning("ManaBar.Instance est null ! Le système de mana n'est pas initialisé.");
            return true; 
        }
    }

    protected bool TryConsumeMana(float cost)
    {
        if (ManaBar.Instance != null)
        {
            return ManaBar.Instance.TryUseMana(cost);
        }
        else
        {
            Debug.LogWarning("ManaBar.Instance est null ! Impossible de consommer la mana.");
            return true; 
        }
    }

    protected void PlayLoopSound(AudioClip clip, float volume = 1f)
    {
        if (loopAudioSource != null && clip != null)
        {
            if (loopAudioSource.clip != clip)
            {
                loopAudioSource.clip = clip;
                Debug.Log($"[PlayLoopSound] Clip assigné: {clip.name}");
            }

            loopAudioSource.volume = volume;
            Debug.Log($"[PlayLoopSound] Volume défini: {volume}");

            if (!loopAudioSource.isPlaying)
            {
                loopAudioSource.Play();
                Debug.Log($"[PlayLoopSound] Play() appelé");
            }

        }
        else
        {
            Debug.LogError("[PlayLoopSound] Composant manquant !");
        }
    }

    protected void StopLoopSound(bool fadeOut = false)
    {
        if (loopAudioSource != null && loopAudioSource.isPlaying)
        {
            if (fadeOut)
            {
                StartCoroutine(FadeOutLoopSound(0.2f));
            }
            else
            {
                loopAudioSource.Stop();
            }
        }
    }

    private System.Collections.IEnumerator FadeOutLoopSound(float duration)
    {
        float startVolume = loopAudioSource.volume;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            loopAudioSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / duration);
            yield return null;
        }

        loopAudioSource.Stop();
        loopAudioSource.volume = startVolume;
    }

    protected void CreateImpactEffect(Vector3 position, Vector3 normal)
    {
        if (weaponData.impactEffectPrefab != null)
        {
            GameObject impact = Instantiate(weaponData.impactEffectPrefab, position, Quaternion.LookRotation(normal));
            Destroy(impact, 2f);
        }

        if (audioSource != null && weaponData.impactSound != null)
        {
            audioSource.PlayOneShot(weaponData.impactSound);
        }
    }

    protected void ApplyDamage(GameObject target, float damage)
    {
        IDamageable damageable = target.GetComponent<IDamageable>();
        if (damageable == null)
        {
            damageable = target.GetComponentInParent<IDamageable>();
        }
        if (damageable != null)
        {
            damageable.TakeDamage(damage);
        }
    }

    protected void UpdateAnimation(bool attacking, bool casting = false)
    {
        if (animator == null) return;
        Debug.Log($"[UpdateAnimation] attacking={attacking}, casting={casting}, useCastingPhase={weaponData.useCastingPhase}, castingBool={weaponData.castingBool}");

        if (weaponData.useCastingPhase)
        {
            animator.SetBool(weaponData.castingBool, casting);
            animator.SetBool(weaponData.attackingBool, attacking);
        }
        else
        {
            if (attacking)
                animator.SetTrigger(weaponData.attackTrigger);
        }
    }
}

public interface IDamageable
{
    void TakeDamage(float damage);
}