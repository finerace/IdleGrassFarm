using System.Threading.Tasks;
using UnityEngine;
using DG.Tweening;

public class NpcItemReceiver : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Transform handsTransform;
    
    private readonly int hasBoxHash = Animator.StringToHash("hasBox");
    private readonly int isWalkingHash = Animator.StringToHash("isWalking");

    public void SetWalking(bool state)
    {
        animator.SetBool(isWalkingHash, state);
    }

    public async Task CatchItem(GameObject item, float duration, float targetScale)
    {
        Transform t = item.transform;
        
        Sequence seq = DOTween.Sequence();
        seq.Append(t.DOJump(handsTransform.position, 1f, 1, duration));
        seq.Join(t.DORotate(Vector3.zero, duration));
        seq.Join(t.DOScale(Vector3.one * targetScale, duration));
        
        await seq.Play().AsyncWaitForCompletion();

        if (t != null && handsTransform != null)
        {
            t.SetParent(handsTransform, true);
            t.localPosition = Vector3.zero;
            t.localRotation = Quaternion.identity;
            animator.SetBool(hasBoxHash, true);
        }
    }

    public void ResetState()
    {
        animator.SetBool(hasBoxHash, false);
    }
}