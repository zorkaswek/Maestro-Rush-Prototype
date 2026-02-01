using UnityEngine;
using System.Collections.Generic;

public enum AttackSelectionMode { Sequence, Random }
/// <summary>
/// Contains all the information necessary to configure one attack (prefab, cooldown, spawnpoint)
/// </summary>
[System.Serializable]
public class BossAttackConfiguration
{
    public List<GameObject> attackPrefabs;
    public float cooldown;
    public AttackSelectionMode selectionMode = AttackSelectionMode.Sequence;
    private int attackIndex = 0;

    public GameObject GetNextAttack()
    {
        if (attackPrefabs == null || attackPrefabs.Count == 0) return null;

        GameObject attackPrefabToReturn = attackPrefabs[attackIndex];

        switch (selectionMode)
        {
            case AttackSelectionMode.Random:
                attackIndex = Random.Range(0, attackPrefabs.Count);
                break;
            case AttackSelectionMode.Sequence:
                attackIndex = (attackIndex + 1) % attackPrefabs.Count;
                break;
            default:
                Debug.Log("[BossAttackConfiguration.GetNextAttack]: Invalid AttackSelectionMode");
                break;
        }

        return attackPrefabToReturn;
    }
}