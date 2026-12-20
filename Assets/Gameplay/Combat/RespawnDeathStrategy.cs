using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnDeathStrategy : DeathStrategy
{
    [SerializeField] private GameManager gameManager;

    public override void Execute()
    {
        gameManager.RespawnPlayer();
    }
}