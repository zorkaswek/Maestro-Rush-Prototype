using System.Collections;
using UnityEngine;

public class WaveAttack : EnemyAttack
{
    [SerializeField] private GameObject Wave;

    protected override IEnumerator Attack(Transform playerTransform)
    {
        EnemyTriggerAttack enemyTriggerAttack = Instantiate(Wave, transform, true).GetComponent<EnemyTriggerAttack>();
        AddAttackObject(enemyTriggerAttack);
        yield return null;
    }
}
