using UnityEngine;

public class ProjectileAttackObject : EnemyTriggerAttack
{
    [SerializeField] private float projectileSpeed = 10;
    private Rigidbody rb;

    public void Initialise(Vector3 moveDir)
    {
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = moveDir * projectileSpeed;
    }
}
