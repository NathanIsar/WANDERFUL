using UnityEngine;
using UnityEngine.InputSystem;

public class IceWandAnimator : MonoBehaviour
{
    public Animator animator;
    private bool isCasting = false;
    private bool isAttacking = false;

    void Start()
    {
        animator.SetBool("isCasting", false);
        animator.SetBool("isAttacking", false);
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            isCasting = true;
            animator.SetBool("isCasting", true);
        }

        if (Mouse.current.leftButton.isPressed && !isCasting)
        {
            isAttacking = true;
            animator.SetBool("isAttacking", true);
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isCasting = false;
            isAttacking = false;
            animator.SetBool("isCasting", false);
            animator.SetBool("isAttacking", false);
        }
    }

    public void OnCastingComplete()
    {
        isCasting = false;
        animator.SetBool("isCasting", false);

        if (Mouse.current.leftButton.isPressed)
        {
            isAttacking = true;
            animator.SetBool("isAttacking", true);
        }
    }
}
