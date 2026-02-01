using UnityEngine;

public class AttackDebugger : MonoBehaviour
{
    [SerializeField] private GameObject attackPrefab;
    [SerializeField] private Transform spawnPoint;

    void Start()
    {
        HomingProjectilesAttack homingAttack = attackPrefab.GetComponent<HomingProjectilesAttack>();
        if (homingAttack != null) homingAttack.SetSpawnPoint(this.spawnPoint);

        SpawnAttack();
    }

    private void SpawnAttack()
    {   
        if (attackPrefab != null)
        {
            Debug.Log($"[AttackDebugger] Spawning {attackPrefab.name}...");
            Instantiate(attackPrefab);
        }
        else
        {
            Debug.LogWarning($"[AttackDebugger] You forgot to assign an attack prefab!");
        }
    }
}
