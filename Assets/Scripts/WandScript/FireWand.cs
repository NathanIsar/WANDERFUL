using UnityEngine;
using UnityEngine.InputSystem;

public class FireWand : WandBase
{
    private FireWandData firewandData;
    public ParticleSystem fireParticlesInstance;

    [Header("Bullet Visual")]
    public GameObject bulletPrefab;
    public float bulletSpeed = 10f;
    public float bulletLifetime = 2f;

    [Header("Ice Wand Audio")]
    public AudioClip fireSound;

    [Header("UI Feedback")]
    [SerializeField] private HitmarkerController hitmarkerControllerRef;

    private int currentPelletIndex = 0;


    protected override void Start()
    {
        base.Start();
        EnsureHitmarker();

        manaCost = 15f; 

        firewandData = weaponData as FireWandData;

        if (firewandData == null)
        {
            Debug.LogError("FireWand nécessite un FireWandData!");
            return;
        }

        if (fireParticlesInstance != null)
        {
            var main = fireParticlesInstance.main;
            main.playOnAwake = false;
            main.loop = false;
            fireParticlesInstance.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            Debug.Log("ParticleSystem FireWand configuré avec succès !");
        }
        else
        {
            Debug.LogWarning("fireParticlesInstance n'est pas assigné dans l'Inspector !");
        }
    }

    protected override void HandleInput()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (CanFire())
            {

                if (TryConsumeMana(manaCost))
                {
                    Fire();
                    isFiring = true;
                }
                else
                {
                    Debug.Log("Pas assez de mana pour tirer avec le FireWand !");
                }
            }
            else
            {
                Debug.Log($"Impossible de tirer : Time.time={Time.time}, nextFireTime={nextFireTime}");
            }
        }
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            if (isFiring)
            {
                isFiring = false;
                OnAttackComplete();
                StopFireParticles();
            }
        }
    }

    protected override void Fire()
    {
        nextFireTime = Time.time + weaponData.fireRate;

        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }

        PlaySound(fireSound);

        if (fireParticlesInstance != null)
        {
            fireParticlesInstance.Play();
            Debug.Log($"Clic gauche détecté");
            Debug.Log("Particules de feu déclenchées !");
        }
        else
        {
            Debug.LogWarning("fireParticlesInstance est null !");
        }

        if (weaponData.muzzleFlashPrefab != null && firePoint != null)
        {
            GameObject flash = Instantiate(weaponData.muzzleFlashPrefab, firePoint.position, firePoint.rotation);
            Destroy(flash, 0.1f);
        }

        currentPelletIndex = 0;
        for (int i = 0; i < firewandData.pelletsPerShot; i++)
        {
            FirePellet();
            currentPelletIndex++;
        }
    }

    private void FirePellet()
    {
        Vector3 direction = CalculateSpreadDirection();

        if (Physics.Raycast(firePoint.position, direction, out RaycastHit hit, weaponData.range, hitLayers))
        {
            if (bulletPrefab != null)
            {
                SpawnBullet(firePoint.position, hit.point);
            }

            if (hit.collider.CompareTag("IceEnemis"))
            {
                ApplyDamage(hit.collider.gameObject, firewandData.pelletDamage);

                EnsureHitmarker();
                if (hitmarkerControllerRef != null)
                    hitmarkerControllerRef.ShowHitmarker();

                Debug.Log($"FireWand a touché un ennemi de glace : {hit.collider.name}");
            }
            else
            {
                Debug.Log($"FireWand a touché {hit.collider.name} mais ce n'est pas un ennemi de glace");
            }

            Debug.DrawLine(firePoint.position, hit.point, Color.red, 0.5f);
        }
        else
        {
            Vector3 endPoint = firePoint.position + direction * weaponData.range;

            if (bulletPrefab != null)
            {
                SpawnBullet(firePoint.position, endPoint);
            }

            Debug.DrawRay(firePoint.position, direction * weaponData.range, Color.yellow, 0.5f);
        }
    }

    private void SpawnBullet(Vector3 startPos, Vector3 targetPos)
    {
        Vector3 direction = (targetPos - startPos).normalized;

        float spawnOffset = 1.5f; 
        Vector3 spawnPosition = startPos + direction * spawnOffset;

        GameObject bullet = Instantiate(bulletPrefab, spawnPosition, Quaternion.identity);
        bullet.transform.rotation = Quaternion.LookRotation(direction);

        BulletVisual bulletScript = bullet.AddComponent<BulletVisual>();
        bulletScript.Initialize(direction, bulletSpeed);

        Destroy(bullet, bulletLifetime);
    }

    private Vector3 CalculateSpreadDirection()
    {
        Vector3 baseDirection = firePoint.forward;

        Vector3[] cubePattern = GetCirclePattern();

        int patternIndex = currentPelletIndex % cubePattern.Length;
        Vector3 offset = cubePattern[patternIndex];

        Vector3 spreadDirection = baseDirection + (firePoint.right * offset.x  * 0.1f)
                                                 + (firePoint.up * offset.y  * 0.1f)
                                                 + (firePoint.forward * offset.z  * 0.05f);
        return spreadDirection.normalized;
    }

    private Vector3[] GetCirclePattern()
    {
        int directions = 8;
        Vector3[] pattern = new Vector3[directions + 1];
        pattern[0] = Vector3.zero; 

        for (int i = 0; i < directions; i++)
        {
            float angle = (i * 360f / directions) * Mathf.Deg2Rad;
            pattern[i + 1] = new Vector3(Mathf.Cos(angle)*0.5f, Mathf.Sin(angle)*0.5f, 0);
        }
        return pattern;
    }

    public void OnAttackComplete()
    {
        if (animator != null)
        {
            animator.SetTrigger("Idle");
        }

        Debug.Log("Animation d'attaque terminée, retour à Idle");
    }

    public void StopFireParticles()
    {
        if (fireParticlesInstance != null && fireParticlesInstance.isPlaying)
        {
            fireParticlesInstance.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    private void EnsureHitmarker()
    {
        if (hitmarkerControllerRef != null)
            return;

        var hitmarkerController = GameObject.FindGameObjectWithTag("HitMarker").GetComponent<HitmarkerController>();
        if (hitmarkerController != null)
        {
            hitmarkerControllerRef = hitmarkerController;
            return;
        }
    }
}