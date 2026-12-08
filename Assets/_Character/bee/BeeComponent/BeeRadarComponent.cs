using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeeRadarComponent : MonoBehaviour
{
    [SerializeField] Bee bee;

    [SerializeField] private TargetInRangeChecker targetInRangeChecker;
    [SerializeField] private TargetInShootRangeChecker targetInShootRangeChecker;
    public bool isTargetInAttackRange { get; private set; }
    public bool isTargetInShootingRange { get; private set; }

    private void Update()
    {
        if (bee.currentTarget != null)
        {
            isTargetInAttackRange = targetInRangeChecker.IsTargetInRange(bee.currentTarget);
            isTargetInShootingRange = targetInShootRangeChecker.IsTargetInShootRange(bee.currentTarget);
        }
        else
        {
            return;
        }
    }
    
}
