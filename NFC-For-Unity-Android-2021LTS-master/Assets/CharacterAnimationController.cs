using UnityEngine;

public class CharacterAnimationController : MonoBehaviour
{
    [Header("References")]
    public Animator animator;

    public void PlayEatAnimation()
    {
        animator.ResetTrigger("Pet");   
        animator.SetTrigger("Eat");
    }

    public void PlayPetAnimation()
    {
        animator.ResetTrigger("Eat");  
        animator.SetTrigger("Pet");
    }
}
