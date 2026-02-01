using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class HomingProjectilesAttack : EnemyAttack
{
    [Header("Settings")]
    [SerializeField] private GameObject homingProjectilePrefab;
    [SerializeField] private float projectileSpeed = 5f;
    [SerializeField] private float gracePeriod = 1f;
    [SerializeField] private float radius = 3f;
    [SerializeField] private int numberOfProjectiles = 4;
    private List<HomingProjectileAttackObject> activeProjectiles = new List<HomingProjectileAttackObject>();

    public void SetSpawnPoint(Transform spawnPoint)
    {
        this.spawnPoint = spawnPoint;
    }

    protected override IEnumerator AttackSetup(Transform playerTransform)
    {
        activeProjectiles.Clear();

        Vector3 centerPosition = (spawnPoint != null) ? spawnPoint.position : transform.position;
        Quaternion centerRotation = (spawnPoint != null) ? spawnPoint.rotation : transform.rotation;

        float angleStep = 360f / numberOfProjectiles;

        // Final positions
        List<Vector3> targetPositions = new List<Vector3>();

        // Compute the finalPositions
        for (int i = 0; i < numberOfProjectiles; i++)
        {
            // Get the x and y positions given the angle
            float angle = i * angleStep * Mathf.Deg2Rad;
            float x = Mathf.Cos(angle) * radius;
            float y = Mathf.Sin(angle) * radius;

            // Get the final position
            Vector3 offset = new Vector3(x, y, 0); 
            Vector3 finalPosition = centerPosition + offset;
            targetPositions.Add(finalPosition);
        }

        // Instantiate and set references
        for (int i = 0; i < numberOfProjectiles; i++)
        {
            GameObject projectileObject = Instantiate(homingProjectilePrefab, centerPosition, centerRotation);
            
            HomingProjectileAttackObject projectileScript = projectileObject.GetComponent<HomingProjectileAttackObject>();
            
            AddAttackObject(projectileScript);
            if (projectileScript != null) 
            {
                projectileScript.Initialise(playerTransform, projectileSpeed);
                activeProjectiles.Add(projectileScript);
            }
        }

        // Linear interpolate from centerPosition to targetPosition
        float timer = 0f;
        while (timer < gracePeriod)
        {
            timer += Time.deltaTime;
            float t = timer / gracePeriod;

            for (int i = 0; i < activeProjectiles.Count; i++)
            {
                if (activeProjectiles[i] != null) activeProjectiles[i].transform.position = Vector3.Lerp(centerPosition, targetPositions[i], t);
            }

            yield return null;
        }

        // Enforce end positions
        for (int i = 0; i < activeProjectiles.Count; i++)
        {
            if (activeProjectiles[i] != null)
                activeProjectiles[i].transform.position = targetPositions[i];
        }
    }

    protected override IEnumerator Attack(Transform playerTransform)
    {
        foreach (var projectile in activeProjectiles)
        {
            if (projectile != null)
            {
                projectile.LaunchProjectile();
            }
        }

        yield return null;
    }
}