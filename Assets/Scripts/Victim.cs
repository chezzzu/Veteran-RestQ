
using UnityEngine;

public class Victim : MonoBehaviour
{
    public bool sedangDibawa = false;
    public bool sudahDievakuasi = false;

    private Animator victimAnimator;

    private void Awake()
    {
        victimAnimator = GetComponentInChildren<Animator>();

        if (victimAnimator != null)
        {
            victimAnimator.SetBool("IsCarried", false);
            victimAnimator.SetBool("IsOnBed", false);
        }
    }

    public void SetCarried(bool value)
    {
        if (victimAnimator != null)
            victimAnimator.SetBool("IsCarried", value);
    }

    public void SetOnBed()
    {
        if (victimAnimator != null)
        {
            victimAnimator.SetBool("IsCarried", false);
            victimAnimator.SetBool("IsOnBed", true);
        }

        sudahDievakuasi = true;
        sedangDibawa = false;
    }
}
