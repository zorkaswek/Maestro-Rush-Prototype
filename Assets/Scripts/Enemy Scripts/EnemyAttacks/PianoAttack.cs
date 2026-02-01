using System.Collections;
using UnityEngine;

public class PianoAttack : EnemyAttack
{
    [SerializeField] private GameObject piano;
    [SerializeField] private float minX;
    [SerializeField] private float maxX;
    [SerializeField] private float minZ;
    [SerializeField] private float maxZ;
    [SerializeField] private float spawnHeight = 10;
    [SerializeField] private float gracePeriod = 5;
    [SerializeField] private float trackingAssist = 0.5f;

    private PianoAttackObject pianoAttackObject;
    protected override IEnumerator AttackSetup(Transform playerTransform)
    {
        Vector2 XZ = new Vector2(Random.Range(minX, maxX), Random.Range(minZ, maxZ));
        Vector2 playerPos = new Vector2(playerTransform.position.x, playerTransform.position.z);

        Vector2 toPlayer = playerPos - XZ;
        Vector2 assist = trackingAssist * toPlayer;

        Vector3 spawnPos = new Vector3(XZ.x + assist.x, spawnHeight, XZ.y + assist.y);


        GameObject pianoObj = Instantiate(piano, spawnPos, Quaternion.identity);
        pianoAttackObject = pianoObj.GetComponent<PianoAttackObject>();
        AddAttackObject(pianoAttackObject);
        if (pianoAttackObject != null )
        {
            pianoAttackObject.Initialise();
        }
        yield return new WaitForSeconds(gracePeriod);
    }
    protected override IEnumerator Attack(Transform playerTransform)
    {
        pianoAttackObject.Fall();
        yield return null;
    }
}
