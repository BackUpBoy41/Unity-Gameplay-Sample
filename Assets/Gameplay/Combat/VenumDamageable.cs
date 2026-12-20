using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VenumDamageable : DamageableType, IHitable
{
    [SerializeField] private HealthComponent Economy;
    [SerializeField] private Flash flash;
    [SerializeField] private bool[] venumStacks = new bool[] { false, false, false };
    [SerializeField] private int venumStackCounter;
    [SerializeField] private GameEvent venumStackChanged;
    [SerializeField] private bool isCoroutineRunning;

    private void Start()
    {
        isCoroutineRunning = false;
    }

    private void Update()
    {
        if (!isCoroutineRunning)
        {
            ShouldApplyVenumStatusDamage();
            if (ShouldApplyVenumStatusDamage())
            {
                StartCoroutine(UpdateVenumStatusDamage());
            }
            
        }
    }


    public override void GetHit(int attackDamage)
    {
        Economy.flash.PlayFlashAnimation(Color.red);
        Economy.TakeDamage(0);
        GiveAVenumStatusPoint();
    }
    



    private void GiveAVenumStatusPoint()
    {


        // Parcours du tableau dans l'ordre croissant des index
        for (int i = 0; i < venumStacks.Length; i++)
        {
            if (venumStacks[i] == false)
            {
                venumStacks[i] = true; // Si la valeur est 0, elle devient 1
                venumStackCounter++;
                venumStackChanged.RaiseWithInt(venumStackCounter);
                StartCoroutine(DisolveVenumStack(i));
                break; // Sortir de la boucle dès qu'une valeur est modifiée
            }
            else if (venumStacks[i] == true)
            {
                // Si la valeur est déjà 1, ne rien faire et passer à l'index suivant
                continue;
            }
            else
            {
                // Valeur différente de 0 ou 1
                Debug.Log("Il y a une erreur d'exception à l'index " + i); // Afficher un message d'erreur
                break; // Sortir de la boucle en cas d'erreur
            }
        }
    }

    private IEnumerator DisolveVenumStack(int i)
    {
        yield return new WaitForSeconds(4.01f);
        venumStacks[i] = false;
        venumStackCounter--;
        venumStackChanged.RaiseWithInt(venumStackCounter);
    }

    private bool ShouldApplyVenumStatusDamage()
    {
        foreach (bool value in venumStacks)
        {
            if (value == true)
            {
                return true;
            }
           
        }
        return false;
    }
    
    public IEnumerator UpdateVenumStatusDamage()
    {
        isCoroutineRunning = true;
        while (ShouldApplyVenumStatusDamage())
        {
            yield return new WaitForSeconds(2f);
            ApplyVenumStatusDamage();
            
        }
        isCoroutineRunning = false;
    }
    
    private void ApplyVenumStatusDamage()
    {
        foreach (bool venumStack in venumStacks)
        {
            if (venumStack)
            {
                Economy.flash.PlayFlashAnimation(Color.green);
                Economy.TakeDamage(1);
            }
        }
    }
    public void ResetVenum()
    {
        StopAllCoroutines();

        for (int i = 0; i < venumStacks.Length; i++)
        {
            venumStacks[i] = false;
        }

        venumStackCounter = 0;
        isCoroutineRunning = false;

        venumStackChanged.RaiseWithInt(0);
    }

}
