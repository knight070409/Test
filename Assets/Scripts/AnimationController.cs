using UnityEngine;

[RequireComponent(typeof(Animator))]
public class AnimationController : MonoBehaviour
{
    private static readonly int ParamIsGrounded = Animator.StringToHash("IsGrounded");
    private static readonly int ParamIsJumping = Animator.StringToHash("IsJumping");
    private static readonly int ParamIsMoving = Animator.StringToHash("IsMoving");

    private Animator animator;

    private void Awake() => animator = GetComponent<Animator>();

    public void SetGrounded(bool grounded)
    {
        animator.SetBool(ParamIsGrounded, grounded);
        if (grounded)
        {
            animator.SetBool(ParamIsJumping, false);
        }
    }

    public void SetMoving(bool moving) => animator.SetBool(ParamIsMoving, moving);
    public void SetJumping(bool jumping) => animator.SetBool(ParamIsJumping, jumping);
}