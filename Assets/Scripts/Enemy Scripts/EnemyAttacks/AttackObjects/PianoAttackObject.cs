using UnityEngine;

public class PianoAttackObject : EnemyTriggerAttack
{
    private Rigidbody rb;
    protected override void Awake()
    {
        onCollisionDamage = 50;
        base.Awake();
    }

    public void Initialise()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }

    public void Fall()
    {
        rb.useGravity = true;
    }
}
