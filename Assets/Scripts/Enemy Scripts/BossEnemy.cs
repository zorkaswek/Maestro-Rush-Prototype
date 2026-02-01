using System.Collections.Generic;
using System.Collections;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using System;
using UnityEngine;

public class BossEnemy : MonoBehaviour
{
    [SerializeField] protected List<BossAttackConfiguration> attacks;
    protected EnemyHealth enemyHealth;

    protected Animator animator;
    protected EventInstance bossMusicEvent;
    protected string bossMusicEventPath;
    protected List<float> timeSinceLastUsedAttacks = new();

    protected virtual void Awake()
    {
        animator = GetComponent<Animator>();

        enemyHealth = GetComponent<EnemyHealth>();

        // Ensure lists are synced, and prepared.
        timeSinceLastUsedAttacks.Clear();
        for (int i = 0; i < attacks.Count; i++)
            timeSinceLastUsedAttacks.Add(0);
            // switch back when in production, this is just so everything loads faster.
            //timeSinceLastUsedAttacks.Add(int.MaxValue);
    }
    protected virtual void Start()
    {
        enemyHealth.vulnerable = false; // Boss starts invulnerable.
        enemyHealth.OnBossDeath += OnBossDefeated;
    }
    protected virtual void Update()
    {
        UpdateTimers();

        int attackIndex = DetermineAttack(timeSinceLastUsedAttacks);
        if (attackIndex != -1)
        {
            ExecuteAttack(attackIndex);
        }

        if (enemyHealth.CurrentHealth <= 0)
        {
            OnBossDefeated();
        }
    }


    protected void UpdateTimers()
    {
        for (int i = 0; i < timeSinceLastUsedAttacks.Count; i++)
            timeSinceLastUsedAttacks[i] += Time.deltaTime;
    }

    protected void ExecuteAttack(int configIndex)
    {
        // Get the attack configuration
        BossAttackConfiguration config = attacks[configIndex];

        // Get the specific prefab
        GameObject prefabToSpawn = config.GetNextAttack();

        if (prefabToSpawn != null) Instantiate(prefabToSpawn);

        timeSinceLastUsedAttacks[configIndex] = 0;
    }

    protected bool IsAttackReady(int index)
    {
        return timeSinceLastUsedAttacks[index] >= attacks[index].cooldown;
    }

    public void TriggerInterruptAnimation()
    {
        StopCoroutine(nameof(InterruptRoutine));
        StartCoroutine(nameof(InterruptRoutine));
    }

    public void TriggerDefeatAnimation()
    {
        animator.SetBool("IsDefeated", true);
    }

    private IEnumerator InterruptRoutine()
    {
        animator.SetBool("IsInterrupted", true);
        yield return new WaitForSeconds(2.0f); // wait for the duration of the interrupt animation

        animator.SetBool("IsInterrupted", false);
    }

    /// <summary>
    /// Return attack index or -1 if no attack should be fired this frame
    /// </summary>
    protected virtual int DetermineAttack(List<float> timers)
    {
        // Default: first available attack
        for (int i = 0; i < attacks.Count; i++)
        {
            if (IsAttackReady(i)) return i;
        }

        return -1;
    }

    public virtual void PlayBossMusic()
    {
        bossMusicEvent = RuntimeManager.CreateInstance(bossMusicEventPath);

        if (!bossMusicEvent.isValid())
        {
            Debug.LogError("FMOD Error: Event Instance in boss is Invalid! Check path or Banks.");
            return;
        }

        bossMusicEvent.start();
    }
    private void OnBossDefeated()
    {
        bossMusicEvent.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        bossMusicEvent.release();
        TriggerDefeatAnimation();
    }

    public virtual void StopBossMusic()
    {
        bossMusicEvent.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        bossMusicEvent.release();
    }
}
