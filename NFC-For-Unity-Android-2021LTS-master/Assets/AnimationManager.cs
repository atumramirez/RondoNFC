using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AnimationManager : MonoBehaviour
{
    public Animator anim1;
    public string animationName = "Dissapear";

    public void Awake()
    {
        StartCoroutine(PlayAnimationsAndWait());
    }

    private IEnumerator PlayAnimationsAndWait()
    {
        anim1.SetTrigger("Open");

        yield return StartCoroutine(WaitForAnimations(anim1));

        Debug.Log("Both animations finished!");
    }

    private IEnumerator WaitForAnimations(params Animator[] animators)
    {
        bool allDone = false;

        while (!allDone)
        {
            allDone = true;

            foreach (var animator in animators)
            {
                var stateInfo = animator.GetCurrentAnimatorStateInfo(0);
                if (stateInfo.normalizedTime < 1f || animator.IsInTransition(0))
                {
                    allDone = false;
                    break;
                }
            }

            yield return null;
        }
    }
}
