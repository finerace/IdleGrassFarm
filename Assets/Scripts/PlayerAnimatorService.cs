using UnityEngine;

public class PlayerAnimationService : MonoBehaviour
{
    [SerializeField] private Animator viewAnimator;
    [SerializeField] private Transform viewTransform;

    [Space]
    
    [SerializeField] private PlayerMovementService movementService;
    [SerializeField] private PlayerMowService mowService;
    
    [Space]
    
    [SerializeField] private float viewRotationDamp = 0.1f;
    [SerializeField] private float walkThreshold = 0.1f;

    private readonly int isWalkingHash = Animator.StringToHash("isWalking");
    private readonly int isMowHash = Animator.StringToHash("isMow");
    private readonly int mowSpeedHash = Animator.StringToHash("mowSpeed");

    private void Update()
    {
        HandleViewRotation();
        HandleAnimationParameters();
    }

    private void HandleViewRotation()
    {
        Vector3 moveDirection = movementService.CurrentVelocity;
        moveDirection.y = 0f;

        if (moveDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            viewTransform.rotation = Quaternion.Slerp(viewTransform.rotation, targetRotation, 1f - Mathf.Exp(-1f / viewRotationDamp * Time.deltaTime));
        }
    }

    private void HandleAnimationParameters()
    {
        bool isWalking = new Vector3(movementService.CurrentVelocity.x, 0, movementService.CurrentVelocity.z).sqrMagnitude > walkThreshold * walkThreshold;

        viewAnimator.SetBool(isWalkingHash, isWalking);
        viewAnimator.SetBool(isMowHash, mowService.IsMowing);
        viewAnimator.SetFloat(mowSpeedHash, mowService.MowSpeed);
    }
}