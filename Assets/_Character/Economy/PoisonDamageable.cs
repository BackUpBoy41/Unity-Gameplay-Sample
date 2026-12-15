using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoisonDamageable : DamageableType, IHitable
{
    [SerializeField] private HealthComponent Economy;
    [SerializeField] private Flash flash;
    [SerializeField] private bool isPoisoned = false;
    [SerializeField] private int poisonStackCounter;
    [SerializeField] private GameEvent PoisonStackChanged;
    [SerializeField] private bool isCoroutineRunning;
    private Color purple;

    private void Start()
    {
        isCoroutineRunning = false;
        purple = new Color(173 / 255.0f, 0 / 255.0f, 164 / 255.0f);
    }

    private void Update()
    {
        if (!isCoroutineRunning)
        {
            ShouldApplyPoisonStatusDamage();
            if (ShouldApplyPoisonStatusDamage())
            {
                StartCoroutine(UpdatePoisonStatusDamage());
            }

        }
    }

    public override void GetHit(int attackDamage)
    {
        Economy.flash.PlayFlashAnimation(Color.red);
        Economy.TakeDamage(0);
        GiveAPoisonStatusPoint();
    }




    private void GiveAPoisonStatusPoint()
    {
        if (!isPoisoned)
        {
            isPoisoned = true;
            poisonStackCounter++;
            PoisonStackChanged.RaiseWithInt(poisonStackCounter);
            StartCoroutine(DisolvePoisonStack());
        }
        else if (isPoisoned)
        {
        // Si la valeur est déjà 1, ne rien faire et passer à l'index suivant
        return;
        }
        else
        {    // Valeur différente de 0 ou 1
            Debug.Log("Il y a une erreur d'exception à l'index de poison"); // Afficher un message d'erreur
        return;
        }
        
    }

    private IEnumerator DisolvePoisonStack()
    {
        yield return new WaitForSeconds(3.01f);
        isPoisoned = false;
        poisonStackCounter--;
        PoisonStackChanged.RaiseWithInt(poisonStackCounter);
    }

    private bool ShouldApplyPoisonStatusDamage()
    {
        return isPoisoned;
    }

    public IEnumerator UpdatePoisonStatusDamage()
    {
        isCoroutineRunning = true;
        while (ShouldApplyPoisonStatusDamage())
        {
            yield return new WaitForSeconds(1f);
            ApplyPoisonStatusDamage();

        }
        isCoroutineRunning = false;
    }

    private void ApplyPoisonStatusDamage()
    {
        if (isPoisoned)
        {

            Economy.flash.PlayFlashAnimation(purple);
            Economy.TakeDamage(1);
        }
            
    }
    public void ResetPoison()
    {
        StopAllCoroutines();

        isPoisoned = false;
        poisonStackCounter = 0;
        isCoroutineRunning = false;

        PoisonStackChanged.RaiseWithInt(0);
    }
}
