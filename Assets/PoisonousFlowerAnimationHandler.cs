using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PoisonousFlowerAnimationHandler : MonoBehaviour
{
    [SerializeField] ParticleSystem VenumColumn;
    [SerializeField] private Animator anim;
    [SerializeField] private PoisonousFlower PF;
    public void StopOnClosingFrame()
    {
        anim.enabled = false;
        StartCoroutine(StopColumn());
    }

    private IEnumerator StopColumn()
    {
        yield return new WaitForSeconds(2f);
        VenumColumn.Stop();
        VenumColumn.Clear();
        PF.sporeIsStopped = true;
    }
}
