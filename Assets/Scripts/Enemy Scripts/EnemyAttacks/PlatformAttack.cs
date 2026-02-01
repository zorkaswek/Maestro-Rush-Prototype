using System.Collections;
using UnityEngine;

public class PlatformAttack : EnemyAttack
{
    [SerializeField] private GameObject Wall;
    [SerializeField] private GameObject Platform;

    protected override IEnumerator Attack(Transform playerTransform)
    {
        Instantiate(Wall, transform, true);
        yield return null;
    }

    protected override void HandlePartialAnswerCorrect(AnswerBox answerBox)
    {
        Instantiate(Platform, answerBox.transform.position, Quaternion.identity);
    }
}
