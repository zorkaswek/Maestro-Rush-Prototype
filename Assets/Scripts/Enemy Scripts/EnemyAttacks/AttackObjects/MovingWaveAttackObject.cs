using UnityEngine;
using UnityEngine.UIElements;

public class MovingWaveAttackObject : EnemyTriggerAttack
{
    [SerializeField] private Vector3 spawnPoint = Vector3.zero;
    [SerializeField] private Vector3 moveDirection = Vector3.zero;

    [SerializeField] private float speed = 1;
    protected override void Awake()
    {
        disappearOnTerrain = false;
        transform.position = spawnPoint;
        base.Awake();
    }

    void Update()
    {
        transform.position += speed * Time.deltaTime * moveDirection;
    }
}
