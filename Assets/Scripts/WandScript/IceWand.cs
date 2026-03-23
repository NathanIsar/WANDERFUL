using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class IceWand : WandBase
{
    private IceWandData laserData;

    [Header("Laser Components")]
    public LineRenderer lineRenderer;
    public Transform laserOrigin;
    public Transform laserEnd;

    private bool isBeamActive = false;

    private GameObject currentTarget;
    private Vector3 beamEndPosition;

    public ParticleSystem iceParticlesInstance;

    [Header("Ice Wand Audio")]
    public AudioClip castingSound;
    public AudioClip beamLoopSound;

    [Header("Physics Raycast")]
    public Transform rayCasterDir;

    [Range(0f, 1f)]
    public float beamVolume = 0.7f;

    [Header("UI Feedback")]
    [SerializeField] private HitmarkerController hitmarkerControllerRef;

    protected override void Start()
    {
        base.Start();

        AudioSource[] allSources = GetComponents<AudioSource>();
        foreach (var source in allSources)
        {
            if (source.isPlaying)
            {
                source.Stop();
                Debug.Log($"[IceWand] Son arr�t� au d�marrage");
            }
        }

        manaCost = 20f;
        manaCostPerSecond = 15f; 

        laserData = weaponData as IceWandData;

        if (laserData == null)
        {
            Debug.LogError("IceWand n�cessite un IceWandData!");
            return;
        }

        SetupLineRenderer();

        if (iceParticlesInstance != null)
        {
            var main = iceParticlesInstance.main;
            main.playOnAwake = false;
            main.loop = true;
            iceParticlesInstance.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    private void SetupLineRenderer()
    {
        if (lineRenderer == null)
        {
            lineRenderer = GetComponent<LineRenderer>();
            if (lineRenderer == null)
            {
                lineRenderer = gameObject.AddComponent<LineRenderer>();
            }
        }

        lineRenderer.startWidth = laserData.beamWidth;
        lineRenderer.endWidth = laserData.beamWidth;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = laserData.beamColor;
        lineRenderer.endColor = laserData.beamColor;
        lineRenderer.enabled = false;
    }

    protected override void Update()
    {
        base.Update();
        EnsureHitmarker();

        if (animator != null)
        {
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Debug.Log($"�tat actuel: {stateInfo.shortNameHash}, isCasting={animator.GetBool("isCasting")}, isAttacking={animator.GetBool("isAttacking")}");
            }

            if (isCasting && !isBeamActive)
            {
            
                    Debug.Log("Animation de casting termin�e - lancement du beam");
                    StartBeam();
              
            }
        }

        if (isBeamActive)
        {
            float manaToConsume = manaCostPerSecond * Time.deltaTime;

            if (!TryConsumeMana(manaToConsume))
            {
                Debug.Log($"[IceWand] Plus assez de mana ! Arr�t du beam. (Requis: {manaToConsume:F2})");
                StopBeam();
                return;
            }

            UpdateBeam();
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
                    StartCasting();
                }
                else
                {
                    Debug.Log("Pas assez de mana pour utiliser l'IceWand !");
                }
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            if (isBeamActive)
            {
                Debug.Log("Bouton rel�ch� pendant le beam - arr�t");
                StopBeam();
            }
            else if (isCasting)
            {
                Debug.Log("Bouton rel�ch� pendant le casting - annulation");
                StopBeam();
            }
        }
    }

    private void StartCasting()
    {
        isCasting = true;

        if (animator != null)
        {
            animator.SetBool("isCasting", true);
        }

        if (castingSound != null)
        {
            PlaySound(castingSound);
        }

        Debug.Log("IceWand: Phase de casting d�marr�e");
    }
    
    private void StartBeam()
    {
        isBeamActive = true;
        isFiring = true;
        isCasting = false;

        if (ManaBar.Instance != null)
        {
            ManaBar.Instance.SetRechargeBlocked(true);
        }

        if (animator != null)
        {
            animator.SetBool("isAttacking", true);
            animator.SetBool("isCasting", false);
        }

        lineRenderer.enabled = true;

        Debug.Log($"[IceWand] StartBeam appel� - consommation de {manaCostPerSecond} mana/seconde");
        Debug.Log($"[IceWand] beamLoopSound assign� ? {beamLoopSound != null}");
        Debug.Log($"[IceWand] loopAudioSource existe ? {loopAudioSource != null}");

        if (iceParticlesInstance != null)
        {
            iceParticlesInstance.Play();
        }

        if (beamLoopSound != null)
        {
            Debug.Log($"[IceWand] Tentative de lecture du son : {beamLoopSound.name}");
            PlayLoopSound(beamLoopSound, beamVolume);

            if (loopAudioSource != null)
            {
                Debug.Log($"[IceWand] Son en cours de lecture ? {loopAudioSource.isPlaying}");
                Debug.Log($"[IceWand] Volume : {loopAudioSource.volume}");
            }
        }
        else
        {
            Debug.LogWarning("[IceWand] beamLoopSound n'est pas assign� dans l'Inspector !");
        }

        Debug.Log("IceWand: Rayon laser actif");
    }

    private void UpdateBeam()
    {
        Vector3 origin = laserOrigin != null ? laserOrigin.position : firePoint.position;
        Vector3 direction = firePoint.forward;
        Vector3 rayCastOrigin = rayCasterDir.position;
        Vector3 rayCastDirection = rayCasterDir.forward;

        Debug.DrawRay(origin, direction * weaponData.range, Color.cyan, 0.1f); //Rayon visuel
        Debug.DrawRay(rayCastOrigin, rayCastDirection * weaponData.range, Color.red, 0.1f); //Rayon de detection

        if (Physics.Raycast(rayCastOrigin, rayCastDirection, out RaycastHit hit, weaponData.range, hitLayers))
        {
            Debug.Log($"IceWand touche un ennemi de feu : {hit.collider.name}");
            if (hit.collider.CompareTag("FireEnemis"))
            {
                ApplyDamage(hit.collider.gameObject, laserData.damagePerSecond * Time.deltaTime);

                if (hitmarkerControllerRef != null)
                    hitmarkerControllerRef.ShowHitmarker();

                Debug.Log($"IceWand touche un ennemi de feu : {hit.collider.name}");
            }

            if (currentTarget != hit.collider.gameObject)
            {
                CreateImpactEffect(hit.point, hit.normal);
                currentTarget = hit.collider.gameObject;
            }
        }
        else
        {
            currentTarget = null;
        }

        beamEndPosition = origin + direction * weaponData.range;

        lineRenderer.SetPosition(0, origin);
        lineRenderer.SetPosition(1, beamEndPosition);
    }

    private void ApplySlowEffect(GameObject target)
    {
        ISlowable slowable = target.GetComponent<ISlowable>();
        if (slowable != null)
        {
            slowable.ApplySlow(laserData.slowEffect, laserData.slowDuration);
        }
    }

    protected override void StopContinuousAttack()
    {
        StopBeam();
    }

    private void StopBeam()
    {
        Debug.Log($"[IceWand] StopBeam - isBeamActive={isBeamActive}, isCasting={isCasting}");

        isBeamActive = false;
        isFiring = false;
        isCasting = false;
        currentTarget = null;


        if (ManaBar.Instance != null)
        {
            ManaBar.Instance.SetRechargeBlocked(false);
        }

        if (animator != null)
        {
            animator.SetBool("isCasting", true);
            animator.SetBool("isAttacking", false);
        }

        lineRenderer.enabled = false;

        if (iceParticlesInstance != null)
        {
            iceParticlesInstance.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        StopLoopSound(fadeOut: true);
    }
  
    protected override void Fire()
    {
    }

    public void OnCastingComplete()
    {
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

public interface ISlowable
{
    void ApplySlow(float slowAmount, float duration);
}

