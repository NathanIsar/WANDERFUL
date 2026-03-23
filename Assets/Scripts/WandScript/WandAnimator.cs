using UnityEngine;
using UnityEngine.InputSystem;

public class WandAnimator : MonoBehaviour
{
    public Animator animator;

    void Start()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    void Update()
    {
        if (Mouse.current.leftButton.isPressed)
        {
            animator.SetTrigger("Attack");
        }
        else
        {
           animator.SetTrigger("Idle");
        }
    }
}




