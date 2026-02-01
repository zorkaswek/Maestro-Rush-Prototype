using System.Collections;
using UnityEngine;

public class ChordCrowdAttack : EnemyAttack
{
    [SerializeField] private GameObject Wall;

    protected override IEnumerator AttackSetup(Transform playerTransform)
    {
        Instantiate(Wall, transform, true);
        yield return null;
    }

    protected override IEnumerator Attack(Transform playerTransform)
    {
        yield return null;
    }
}
