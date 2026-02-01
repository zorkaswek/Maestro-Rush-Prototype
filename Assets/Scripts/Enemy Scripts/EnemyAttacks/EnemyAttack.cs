using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyAttack : MonoBehaviour
{
    [SerializeField] protected Transform spawnPoint;
    private List<EnemyTriggerAttack> attackObjects = new List<EnemyTriggerAttack>();
    private Transform playerTransform;
    private AnswerChecker answerChecker;

    // Safety guards.    
    private bool attackStarted = false;
    private bool cleanupStarted = false;

    #region Initialisation
    void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;

        TryGetComponent(out answerChecker);

        if (answerChecker != null)
        {
            answerChecker.OnPartialAnswerCorrect += HandlePartialAnswerCorrect;
            answerChecker.OnTimeLimitExceeded += StartAttack;
            answerChecker.OnAnswerCorrect += StartAttackCleanup;
        }

        StartCoroutine(PerformAttack(playerTransform));
    }
    #endregion

    #region attack logic
    protected virtual IEnumerator AttackSetup(Transform playerTransform)
    {
        yield return null;
    }
    protected abstract IEnumerator Attack(Transform playerTransform);
    private IEnumerator AttackCleanup()
    {
        yield return PreCleanUp();
        AttackObjectsCleanup();
        Destroy(gameObject);
        yield return null;
    }

    protected virtual IEnumerator PreCleanUp()
    {
        yield return null;
    }

    private IEnumerator PerformAttack(Transform playerTransform)
    {
        yield return StartCoroutine(AttackSetup(playerTransform));

        // attacks without answer checkers start immediately, attacks with answer checkers wait for either OnTimeLimitExceeded or OnAnswerCorrect.
        if (answerChecker == null)
        {
            StartAttack();
        }
    }

    private void StartAttack()
    {
        if (attackStarted) return;
        attackStarted = true;
        StartCoroutine(Attack(playerTransform));
    }

    private void StartAttackCleanup()
    {
        if (cleanupStarted) return;
        cleanupStarted = true;

        StartCoroutine(AttackCleanup());
    }

    #endregion

    protected virtual void HandlePartialAnswerCorrect(AnswerBox answerBox) { }


    protected void AddAttackObject(EnemyTriggerAttack obj)
    {
        obj.OnFinished += HandleFinishedSubAttack;
        attackObjects.Add(obj);
    }

    private void HandleFinishedSubAttack(EnemyTriggerAttack obj)
    {
        attackObjects.Remove(obj);
        obj.OnFinished -= HandleFinishedSubAttack;
        if (attackObjects.Count == 0)
        {
            StartAttackCleanup();
        }
    }

    #region Cleanup
    private void OnDestroy()
    {
        if (answerChecker != null)
        {
            answerChecker.OnPartialAnswerCorrect -= HandlePartialAnswerCorrect;
            answerChecker.OnTimeLimitExceeded -= StartAttack;
            answerChecker.OnAnswerCorrect -= StartAttackCleanup;
        }
        AttackObjectsCleanup();
    }

    private void AttackObjectsCleanup()
    {
        foreach (EnemyTriggerAttack obj in attackObjects)
        {
            obj.OnFinished -= HandleFinishedSubAttack;
        }
    }
    #endregion
}
