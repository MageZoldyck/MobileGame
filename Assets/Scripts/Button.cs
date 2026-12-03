using UnityEngine;

public class Button : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private ButtonManager buttonManager;
    [SerializeField] private UnityEngine.UI.Button button;
    [SerializeField] private float perfectTime = 0.6875f;
    [SerializeField] private float perfectWindow = 0.1f;

    public void OnClicked()
    {
        float animationProgress = animator.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f;

        if (Mathf.Abs(animationProgress - perfectTime) <= perfectWindow)
        {
            buttonManager.RegisterHit(true);
        }
        else
        {
            buttonManager.RegisterHit(false);
        }
    }
}
