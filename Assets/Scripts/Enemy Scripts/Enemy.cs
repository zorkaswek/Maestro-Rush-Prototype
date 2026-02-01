using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private float attackDamage = 10;
    private bool canAttack = true;
    private float attackCooldown = 1.5f;

    // Shitty implementation so that you can see health go down, later this will be replaced with hitboxes from attacks.
    private void OnCollisionEnter(Collision collision)
    {
        if (collision != null && collision.gameObject.CompareTag("Player") && canAttack)
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            //Vector3 hitDirection = (playerHealth.transform.position - transform.position).normalized;
            playerHealth.TakeDamage(attackDamage);
            StartCoroutine(AttackCooldownRoutine());
        }
    }

    private IEnumerator AttackCooldownRoutine()
    {
        canAttack = false;
        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }
}

