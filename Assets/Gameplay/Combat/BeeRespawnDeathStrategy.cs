using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BeeRespawnDeathStrategy : DeathStrategy
{
    [SerializeField] private GameObject beePrefab;

    private Vector3 spawnPosition;

    private void Awake()
    {
        spawnPosition = transform.root.position;
    }
    public override void Execute()
    {
        GameObject newBee = Instantiate(
            beePrefab, spawnPosition, Quaternion.identity);

        newBee.GetComponentInChildren<HealthComponent>().ResetHealth();
        newBee.GetComponentInChildren<HealthComponent>().ResetHealth();
        newBee.GetComponentInChildren<Flash>()?.ResetFlash();

        SceneManager.MoveGameObjectToScene(
            newBee, gameObject.scene);

        Destroy(transform.root.gameObject);
    }
}