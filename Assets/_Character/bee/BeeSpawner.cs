using System.Collections;
using System.Collections.Generic;
using TreeEditor;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

public class BeeSpawner : MonoBehaviour
{
    public GameObject beePrefab;
    public BugData beeData;
    public Transform[] spawnPoints = new Transform[5]; // Les points de spawn pour les abeilles
    public List<GameObject> SpawnedBee = new List<GameObject>();

    void Start()
    {
        SpawnTheBeeGees();
        
    }
    private void SpawnTheBeeGees()
    {
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            // Instancier une nouvelle abeille au point de spawn actuel
            GameObject newSpawnedBee = Instantiate(beePrefab, spawnPoints[i].position, Quaternion.identity);
            SpawnedBee.Add(newSpawnedBee);
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        foreach (Transform spawnPoint in spawnPoints)
        {
            Gizmos.DrawWireSphere(spawnPoint.position, beeData._currentWildFlyRadius);
        }
    }

}
