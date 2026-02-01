using UnityEngine;
using Virtence.VText;

public class HomingProjectileAttackObject : EnemyTriggerAttack, IBulletHittable
{
    [SerializeField] private VText vTextLabel;
    [SerializeField] private float wobbleSpeed = 1f;
    [SerializeField] private float wobbleDistance = 0.005f;

    private Transform target;
    private float projectileSpeed;
    private bool isLaunched = false;
    
    // Random values
    private int pitch;
    private float noiseOffset;
    private readonly string[] noteMap = new string[] 
    { 
        "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B" 
    };

    public void Initialise(Transform target, float projectileSpeed)
    {
        SetupRandomValues();

        this.target = target;
        this.projectileSpeed = projectileSpeed;

        OnPlayerCollision += DestroyObject;
    }

    private void SetupRandomValues()
    {
        noiseOffset = Random.Range(0f, 100f);
        pitch = Random.Range(1, 12);
        if (vTextLabel != null) vTextLabel.SetText(noteMap[pitch - 1]);
    }

    public void HandleHit(float damage, Vector3 hitDirection, Vector3 impactLocation, BulletInfo bulletInfo)
    {
        if (bulletInfo.pitch % noteMap.Length == pitch % noteMap.Length) DestroyObject();
    }

    public void LaunchProjectile()
    {
        isLaunched = true;
    }

    private void Update()
    {
        if (!isLaunched || target == null) return;

        this.transform.position = Vector3.MoveTowards(this.transform.position, target.position, projectileSpeed * Time.deltaTime); 

        transform.LookAt(target);

        transform.Rotate(0, 180, 0);

        Vector3 wobble = transform.right * Mathf.Sin(Time.time * wobbleSpeed + noiseOffset) * wobbleDistance;
        transform.position += wobble;
    }

    private void DestroyObject()
    {
        OnPlayerCollision -= DestroyObject;
        Destroy(gameObject);
    }
}
