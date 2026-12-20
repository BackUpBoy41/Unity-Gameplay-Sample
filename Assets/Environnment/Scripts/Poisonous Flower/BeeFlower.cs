using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeeFlower : MonoBehaviour
{
    [SerializeField] private Transform TopOfFlower;
    [SerializeField] private PoisonousFlower PF;

    [field: SerializeField]
    public bool isThereABeeOnFlower { get; private set; }

    private Bee reservedBee;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (reservedBee != null || isThereABeeOnFlower)
            return;

        if (!collision.CompareTag("Bee"))
            return;

        Bee bee = collision.GetComponent<Bee>();

        if (bee == null)
            return;

        if (bee.fsm.CurrentState == bee.GatherFlowerState)
            return;

        if (bee.FlyState.isThereFlower)
            return;

        reservedBee = bee;

        if (bee.fsm.CurrentState != bee.FlyState)
        {
            bee.fsm.ChangeState(bee.FlyState);
        }

        bee.FlyState.GatherFlower(this, TopOfFlower);
    }

    public void OnBeeLanded()
    {
        isThereABeeOnFlower = true;
        if(PF != null)
        {
            StartCoroutine(PF.CatchBee());
        }
    }

    public void ReleaseReservation(Bee bee)
    {
        if (reservedBee == bee && !isThereABeeOnFlower)
        {
            reservedBee = null;
        }
    }
}