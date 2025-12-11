using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayAnimation : MonoBehaviour
{
    public Animator anim1;
    public Animator anim2;
    public string animationName = "Dissapear";

    public void Press()
    {
        StartCoroutine(PlayAnimationsAndWait());
    }

    private IEnumerator PlayAnimationsAndWait()
    {
        anim1.SetTrigger("Open");
        anim2.SetTrigger("Open");

        yield return StartCoroutine(WaitForAnimations(anim1, anim2));

        Debug.Log("Both animations finished!");

        ComecarJogo();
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

    private void ComecarJogo()
    {
        SceneManager.LoadScene("HomeMenu");
    }
}

