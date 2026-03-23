using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;
using Unity.AI.Navigation;

public class EnemyBehaviour : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform player;
    public NavMeshSurface surface;
    public Animator animator;

    public float detectionRange = 10f;
    public float attackRange = 3.5f;
    public float attackCooldown = 2f;
    public float attackDamage = 5f; 

    private bool playerInRange = false;
    private bool isAttacking = false;
    private float lastAttackTime = 0f;
    private bool isDead = false;

    private HealthBar playerHealthBar; 

    private void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (animator == null)
            animator = GetComponent<Animator>();

        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;

        FindPlayerHealthBar();
    }

    private void FindPlayerHealthBar()
    {
        playerHealthBar = FindObjectOfType<HealthBar>();

        if (playerHealthBar == null)
        {
            Debug.LogWarning($"[EnemyBehaviour] HealthBar non trouvée ! L'ennemi {gameObject.name} ne pourra pas infliger de dégâts.");
        }
        else
        {
            Debug.Log($"[EnemyBehaviour] HealthBar trouvée avec succès sur {playerHealthBar.gameObject.name}");
        }
    }

    private void Update()
    {
        if (isDead) return;
        if (player == null) return;

        if (playerHealthBar == null)
        {
            FindPlayerHealthBar();
        }

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRange)
        {
            if (!playerInRange)
            {
                playerInRange = true;
            }

            if (distanceToPlayer > attackRange)
            {
                agent.SetDestination(player.position);
                animator.SetTrigger("Run");
                isAttacking = false;
            }
            else
            {
                agent.ResetPath();

                if (Time.time >= lastAttackTime + attackCooldown && !isAttacking)
                {
                    StartCoroutine(PerformAttack());
                }
            }
        }
        else
        {
            playerInRange = false;
            isAttacking = false;
            agent.ResetPath();
        }
    }

    private IEnumerator PerformAttack()
    {
        isAttacking = true;
        lastAttackTime = Time.time;

        animator.SetTrigger("Attack");

        yield return new WaitForSeconds(0.5f); 

        if (player != null)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, player.position);
            if (distanceToPlayer <= attackRange)
            {
                DealDamageToPlayer();
            }
        }

        yield return new WaitForSeconds(0.5f);
        isAttacking = false;
    }

    private void DealDamageToPlayer()
    {
        if (playerHealthBar != null)
        {
            playerHealthBar.TakeDamage(attackDamage);
            Debug.Log($"[EnemyBehaviour] {gameObject.name} a infligé {attackDamage} dégâts au joueur !");
        }
        else
        {
            Debug.LogWarning($"[EnemyBehaviour] Impossible d'infliger des dégâts : playerHealthBar est null !");
            FindPlayerHealthBar();
        }
    }

    public void Die()
    {
        Debug.Log($"[EnemyBehaviour] {gameObject.name} Die() appelé !");

        if (isDead)
        {
            Debug.Log($"[EnemyBehaviour] {gameObject.name} déjà mort, return");
            return;
        }

        isDead = true;
        Debug.Log($"[EnemyBehaviour] {gameObject.name} isDead = true");

        animator.SetTrigger("Die");
        Debug.Log($"[EnemyBehaviour] Trigger 'Die' envoyé à l'animator");

        agent.enabled = false;
        Debug.Log($"[EnemyBehaviour] NavMeshAgent désactivé");

        Destroy(gameObject, 1f);
    }
}