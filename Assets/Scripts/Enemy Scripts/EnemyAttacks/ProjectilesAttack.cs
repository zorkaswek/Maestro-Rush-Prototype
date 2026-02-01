using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectilesAttack : EnemyAttack
{
    [SerializeField] private GameObject Projectile;
    [SerializeField] private Vector3 planeCenter = Vector3.zero;
    [SerializeField] private float planeHeight = 10;
    [SerializeField] private float planeWidth = 10;
    [SerializeField] private float projectileCount = 8;
    [SerializeField] private float windUpTime = 3;
    [SerializeField] private float waitTimeBetweenProjectiles = 0.5f;

    protected override IEnumerator Attack(Transform playerTransform)
    {
        List<Vector3> spawnpositions = SpawnPositions();
        List<ProjectileAttackObject> projectiles = new List<ProjectileAttackObject>();

        foreach (var spawnpos in spawnpositions)
        {
            GameObject obj = Instantiate(Projectile, spawnpos, Quaternion.identity);

            var trigger = obj.GetComponent<EnemyTriggerAttack>();
            var projectile = obj.GetComponent<ProjectileAttackObject>();

            if (trigger != null && projectile != null)
            {
                AddAttackObject(trigger);
                projectiles.Add(projectile);
            }
        }

        yield return new WaitForSeconds(windUpTime);

        // Remove destroyed ones
        projectiles.RemoveAll(p => p == null);

        foreach (var projectile in projectiles)
        {
            if (!projectile) continue;
            Vector3 moveDir = (playerTransform.position - projectile.transform.position).normalized;
            projectile.Initialise(moveDir);
            yield return new WaitForSeconds(waitTimeBetweenProjectiles);
        }

        yield return null;
    }

    private List<Vector3> SpawnPositions()
    {
        List<Vector3> spawnpositions = new List<Vector3>();
        for (int i =0; i < projectileCount; i++)
        {
            Vector3 spawnPosition = new Vector3(planeCenter.x + Random.Range(-planeWidth, planeWidth), planeCenter.y + Random.Range(-planeHeight, planeHeight), planeCenter.z);
            spawnPosition += spawnPoint.position;
            spawnpositions.Add(spawnPosition);
        }
        return spawnpositions;
    }
}
