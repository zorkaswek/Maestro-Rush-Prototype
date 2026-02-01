using UnityEngine;

public interface IBulletHittable
{
    public void HandleHit(float damage, Vector3 hitDirection, Vector3 impactLocation, BulletInfo bulletInfo);
}
