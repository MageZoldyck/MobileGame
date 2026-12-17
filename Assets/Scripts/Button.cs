using UnityEngine;
using System.Collections;
/// <summary>
/// Alec Nguyen
/// 12/16/2026
/// Button is responsible for handling it's own animator, and determining the hitType based on the time of click
/// </summary>
public class Button : MonoBehaviour
{
    [SerializeField] private Animator animator;
    private ButtonManager buttonManager;
    private UnityEngine.UI.Button button;
    [SerializeField] private float perfectTime = 0.6875f;
    [SerializeField] private float perfectWindow = 0.1f;
    [SerializeField] private float goodWindow = 0.25f;
    private bool isClicked = false;

    //On awake find the button component and add listener to OnClicked function whenever the button is clicked
    private void Awake()
    {
        button = GetComponentInChildren<UnityEngine.UI.Button>(true);
        button.onClick.AddListener(OnClicked);
    }

    public void FindButtonManager(ButtonManager manager)
    {
        buttonManager = manager;
    }

    public void StartButtonLifetime(float lifetime) //starts the button's lifetime
    {
        StartCoroutine(ReturnAfterDelay(lifetime));
    }

    private IEnumerator ReturnAfterDelay(float lifetime) //expires the button after lifetime finishes
    {
        yield return new WaitForSeconds(lifetime);

        OnExpiration();

        gameObject.SetActive(false);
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

        //Counts the timing difference and determines whether or not the hit is perfect, good, or miss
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

        gameObject.SetActive(false); //makes the button go away after a successful click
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

    //When called turn off isClick and reset animator to the beginning of the animation
    public void ButtonReset()
    {
        isClicked = false;

        animator.Play("ButtonShrink", 0, 0f);
    }
}
