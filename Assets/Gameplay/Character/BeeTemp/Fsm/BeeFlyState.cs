using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class BeeFlyState : BeeState
{
    private float lastPositionChangeTime; 
    public bool isThereFlower = false;
    public Transform TopOfFlower;
    public BeeFlower TargetFlower { get; private set; }

    private const float SnapDistance = 1f;

    public BeeFlyState(Bee bee, BeeStateMachine fsm, BugData beeData, string animBoolName) : base(bee, fsm, beeData, animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();
    }
    public override void Exit()
    {
        base.Exit();

        if (TargetFlower != null && TopOfFlower != null)
        {
            float distance = Vector2.Distance(
                bee.transform.position,
                TopOfFlower.position
            );

            if (distance > SnapDistance)
            {
                TargetFlower.ReleaseReservation(bee);

                TargetFlower = null;
                TopOfFlower = null;
                isThereFlower = false;
            }
        }
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (isThereFlower && TopOfFlower != null)
        {
            ApproachFlower();
        }
        else
        {
            isThereFlower = false;
            Fly();
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }


    public void Fly()
    {
        if (!isThereFlower)
        {

            if (Time.time - lastPositionChangeTime >= Data._positionChangeInterval)
            {
                // Génère un point aléatoire dans le cercle
                Vector2 randomDirection = Random.insideUnitCircle.normalized;

                Vector2 beePosition = new Vector2(bee.transform.position.x, bee.transform.position.y);
                Vector2 targetPosition = new Vector2(bee.flyCenter.x, bee.flyCenter.y) + randomDirection * bee.Data._currentWildFlyRadius;

                // Calcule la direction vers le nouveau point
                Vector2 moveDirection = (targetPosition - (Vector2)bee.transform.position).normalized;

                // Vérifie si la distance entre la position actuelle et le prochain point est supérieure au rayon du cercle
                float distanceToTarget = Vector2.Distance(bee.transform.position, targetPosition);
                if (distanceToTarget < Data._minimumDistance)
                {
                    // Ajuste la position cible pour être à la distance minimum
                    targetPosition = beePosition + moveDirection * Data._minimumDistance;
                }
                moveDirection = Vector2.ClampMagnitude(moveDirection, bee.Data._currentWildFlyRadius / distanceToTarget);
                // Applique la direction au Rigidbody2D
                bee.rb.velocity = moveDirection * bee.Data._flySpeed;

                // Met à jour le temps du dernier changement de position
                lastPositionChangeTime = Time.time;
            }
        }
    }
    public void GatherFlower(BeeFlower flower, Transform flowerTop)
    {
        TargetFlower = flower;
        TopOfFlower = flowerTop;
        isThereFlower = true;
    }

    private void ApproachFlower()
    {
        Vector2 direction =
            (Vector2)TopOfFlower.position -
            (Vector2)bee.transform.position;

        if (direction.magnitude <= SnapDistance)
        {
            fsm.ChangeState(bee.GatherFlowerState);
            return;
        }

        bee.rb.velocity = direction.normalized * bee.Data._flySpeed;
    }
}
