using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BugData", menuName = "Data/BugData")]
public class BugData : ScriptableObject
{
    public float rotationDamping = 5f;
    [Header("BugFlyStateStat")]

    [SerializeField] private Transform[] currentBugFriendCenter = new Transform[3];
    [SerializeField] private float currentWildFlyRadius;
    [SerializeField] private float currentFriendFlyRadius;
    [SerializeField] private float flySpeed;
    [SerializeField] float minimumDistance;
    [SerializeField] private float positionChangeInterval;
    public float _currentWildFlyRadius { get { return currentWildFlyRadius; } }
    public float _currentFriendFlyRadius { get { return currentFriendFlyRadius; } }
    public float _flySpeed { get { return flySpeed; } }
    public float _minimumDistance { get {  return minimumDistance; } }
    public float _positionChangeInterval { get { return  positionChangeInterval; } } 

    [Header("BugAttackStateStat")]

    [SerializeField] private int BeeAttackDamage;
    public float LineOfSite;
    public float AttackFlyBuff;
    public float BeeAttackDamping;
    public float ShotFireRate;
    
    public int _BeeAttackDamage { get { return BeeAttackDamage; } }

    [Header("BugShotStateStat")]
    public float shotAnimDuration = 2f;
    public float BulletshotOffset = 2f;


}
