using System;
using System.Collections;
using UnityEngine;

public class BossSection : LevelSection
{
    [SerializeField] private int TimeBeforeBossSpawn = 0;
    protected override void HandleSceneChange()
    {
        // SceneController.SwitchToTuningScene();

        SceneController.BossDefeated();
    }

    private void Start()
    {
        StartCoroutine(StartLevel());
    }

    private IEnumerator StartLevel()
    {
        yield return StartCoroutine(InitialiseLevel());
        yield return StartCoroutine(PlayerPrepTime());
        yield return StartCoroutine(SpawnBoss());
    }

    // Setup any necessary things
    private IEnumerator InitialiseLevel()
    {
        yield return null;
    }

    // Give a countdown or cinematic or whatever else before spawning the boss
    private IEnumerator PlayerPrepTime()
    {
        yield return new WaitForSeconds(TimeBeforeBossSpawn);
    }

    private IEnumerator SpawnBoss()
    {
        GameObject Boss = GameObject.FindWithTag("Enemy");
        EnemyHealth bossHealth = Boss.GetComponent<EnemyHealth>();
        if (bossHealth != null)
        {
            bossHealth.OnBossDeath += Celebration;
        }
        yield return null;
    }

    private void Celebration()
    {
        StartCoroutine(CelebrationRoutine());
    }

    // You win screen or continue button or things like that.
    private IEnumerator CelebrationRoutine()
    {
        print("Boss defeated! You win!");
        yield return new WaitForSeconds(5);

        GameObject Boss = GameObject.FindWithTag("Enemy");
        //Boss.
        IsDone = true;
    }
}
