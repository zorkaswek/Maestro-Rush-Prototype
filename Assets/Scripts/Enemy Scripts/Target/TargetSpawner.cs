using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    [SerializeField] private GameObject targetPrefab;

    public GameObject SpawnTarget(Vector3 spawnPos, bool enableHorizontal, bool enableVertical, float speed, float range, int requiredPitch, bool requiresADS)
    {
        if (targetPrefab == null)
        {
            Debug.LogError("No target prefab in TargetSpawner");
            return null;
        }

        GameObject targetGameObject = Instantiate(targetPrefab, spawnPos, Quaternion.identity);

        Target target = targetGameObject.GetComponent<Target>();

        target.Initialize(enableHorizontal, enableVertical, speed, range, requiredPitch, requiresADS);

        return targetGameObject;
    }
}