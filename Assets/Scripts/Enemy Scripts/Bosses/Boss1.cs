using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss1 : BossEnemy
{
    private int bossMusicState;

    protected override void Awake()
    {
        base.Awake();

        bossMusicEventPath = "event:/Boss music";
        
        bossMusicState = 0;

        print("Playing boss music");
        PlayBossMusic();
        StartCoroutine(PauseAnimationSpeed());
    }

    protected override int DetermineAttack(List<float> timers)
    {
        // Default: first available attack
        for (int i = 0; i < attacks.Count; i++)
        {
            if (IsAttackReady(i))
                return i;
        }

        return -1;
    }

    public void UpdateBossMusicState()
    {
        this.TurnBossVulnerable();
        this.bossMusicState = (this.bossMusicState + 1) % 3;
        // Update the boss music state based on the number of correct answers
        print("Updating boss music state to: " + bossMusicState);
        FMOD.RESULT CorrectAnswer = bossMusicEvent.setParameterByName("IsInterrupted", bossMusicState);
        if (CorrectAnswer != FMOD.RESULT.OK) Debug.LogError($"FMOD Interrupt Error: {CorrectAnswer}");
    }

    private IEnumerator PauseAnimationSpeed()
    {
        animator.speed = 0;

        yield return new WaitForSeconds(8.0f);

        animator.speed = 1;
    }
    public void TurnBossVulnerable()
    {
        StopCoroutine(nameof(ActivateRoutine)); 
        StartCoroutine(ActivateRoutine());
    }

    private IEnumerator ActivateRoutine()
    {
        enemyHealth.vulnerable = true;
        yield return new WaitForSeconds(6f);
        enemyHealth.vulnerable = false;
    }
}

