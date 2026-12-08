using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeeFlower : MonoBehaviour
{
    [SerializeField] private Transform TopOfFlower;
    [field: SerializeField] public bool isThereABeeOnFlower { get; private set; }
    [SerializeField] private PoisonousFlower PF;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bee"))
        {
            Bee bee = collision.GetComponent<Bee>();
            if (bee != null)
            {
                bee.FlyState.isThereFlower = true;
                bee.FlyState.GatherFlower(TopOfFlower);
                StartCoroutine(PF.CatchBee());
            }
            else
            {
                return;
            }
        }
    }
}
