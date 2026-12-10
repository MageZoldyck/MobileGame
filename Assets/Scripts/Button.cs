using UnityEngine;

public class Button : MonoBehaviour
{
    [SerializeField] private Animator animator;
    private ButtonManager buttonManager;
    private UnityEngine.UI.Button button;
    [SerializeField] private float perfectTime = 0.6875f;
    [SerializeField] private float perfectWindow = 0.1f;
    [SerializeField] private float goodWindow = 0.25f;
    private bool isClicked = false;

    private void Awake()
    {
        button = GetComponentInChildren<UnityEngine.UI.Button>(true);
        button.onClick.AddListener(OnClicked);
    }

    public void FindButtonManager(ButtonManager manager)
    {
        buttonManager = manager;
    }

    //When the button is clicked it determines whether or not the click is Perfect, Good, or Miss
    public void OnClicked()
    {

        // If the button has already been clicked, we don't want to process it again
        if (isClicked)
            return;

        isClicked = true;

        float animationProgress = animator.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f;
        
        float timingDifference = Mathf.Abs(animationProgress - perfectTime);

        HitType result;

        if (timingDifference <= perfectWindow)
        {
            result = HitType.Perfect;
        }
        else if (timingDifference <= goodWindow)
        {
            result = HitType.Good;
        }
        else
        {
            result = HitType.Miss;
        }

        buttonManager.RegisterHit(result);
    }

    //If the button is not clicked within the lifetime, it will be considered a miss.
    public void OnExpiration()
    {
        // If the button has already been clicked, we don't want to process it again
        if (isClicked)
            return;

        isClicked = true;

        buttonManager.RegisterHit(HitType.Miss);
    }

    public void ButtonReset()
    {
        isClicked = false;

        animator.Play("ButtonShrink", 0, 0f);
    }
}
