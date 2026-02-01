using UnityEngine;
using System.Collections;
/// <summary>
/// Basically a long ass coroutine that runs the scripted tutorial
/// </summary>
public class TutorialManager : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private CameraFollow cameraFollow;
    [SerializeField] private WeaponManager weaponManager;
    [SerializeField] private TargetSpawner targetSpawner;

    [Header("Doors")]
    [SerializeField] private GameObject movementSegmentDoor;
    [SerializeField] private GameObject shootingSegmentDoor;
    [SerializeField] private GameObject pitchSegmentDoor;
    [SerializeField] private GameObject explainSegmentDoor;

    [Header("TargetSpawns")]
    [SerializeField] private GameObject shootingSegmentSpawn;
    [SerializeField] private GameObject pitchSegmentSpawn;

    [Header("BasicMovementSegment")]
    [SerializeField] private DialogueDataSO lookAroundDialogue;
    [SerializeField] private DialogueDataSO playerMovementDialogue;
    [SerializeField] private DialogueDataSO jumpDialogue;
    [SerializeField] private DialogueDataSO dodgeDialogue;
    [SerializeField] private DialogueDataSO parkourDialogue;
    
    [Header("BasicShootingSegment")]
    [SerializeField] private DialogueDataSO firingDialogue;
    [SerializeField] private DialogueDataSO reloadingDialogue;
    [SerializeField] private DialogueDataSO ADSingDialogue;
    [SerializeField] private DialogueDataSO ADSAndShootDialogue;
    [SerializeField] private DialogueDataSO MovingTargetDialogue;

    [Header("PitchShiftingSegment")]
    [SerializeField] private DialogueDataSO shiftingDialogue;
    [SerializeField] private DialogueDataSO shootingCorrectPitch;

    private Weapon currentWeapon;
    private int numberOfPitchShifts;

    public bool IsTutorialFinished = false;

    private void Start()
    {
        StartCoroutine(RunTutorialSequence());

        currentWeapon = weaponManager.CurrentWeapon;

        weaponManager.OnWeaponChanged += ChangeCurrentWeaponReference;

        currentWeapon.OnPitchShift += UpdatePitchCounter;
    }

    private void OnDestroy()
    {
        weaponManager.OnWeaponChanged -= ChangeCurrentWeaponReference;
    }

    private IEnumerator RunTutorialSequence()
    {
        yield return BasicMovementSegment();
        yield return BasicShootingSegment();
        yield return PitchShiftingSegment();
        IsTutorialFinished = true;
        Debug.Log("salami");
    }

    /// <summary>
    /// Tutorial segment for basic movement (looking, WASD, jump and dodge)
    /// </summary>
    /// <returns></returns>
    private IEnumerator BasicMovementSegment()
    {   
        yield return LookAroundSegment();
        yield return PlayerMovementSegment();
        yield return PlayerJumpingSegment();
        yield return PlayerDodgingSegment();
        yield return ParkourSegment();

        yield return UnlockDoor(shootingSegmentDoor);
    }

    private IEnumerator LookAroundSegment()
    {
        yield return WaitForDialogue(lookAroundDialogue);

        float totalLookAmount = 0f;
        float requiredAmount = 2000f;

        // Add the mouse look amount until we have the required amount
        while (totalLookAmount < requiredAmount)
        {
            totalLookAmount += cameraFollow.MouseInput.magnitude;
            yield return null;
        }
    }

    private IEnumerator PlayerMovementSegment()
    {
        yield return WaitForDialogue(playerMovementDialogue);

        float totalMoveTime = 0f;
        float requiredMoveTime = 2.0f;

        while(totalMoveTime < requiredMoveTime)
        {
            if(playerMovement.MoveInput != Vector2.zero) totalMoveTime += Time.deltaTime;
            yield return null;
        }
    }

    private IEnumerator PlayerJumpingSegment()
    {
        yield return WaitForDialogue(jumpDialogue);

        while (playerMovement.IsGrounded) yield return null;
        while (!playerMovement.IsGrounded) yield return null;
    }

    private IEnumerator PlayerDodgingSegment()
    {
        yield return WaitForDialogue(dodgeDialogue);

        while (!playerMovement.IsDashing) yield return null;
        while (playerMovement.IsDashing) yield return null;
    }

    private IEnumerator ParkourSegment()
    {
        yield return UnlockDoor(movementSegmentDoor);

        yield return WaitForDialogue(parkourDialogue);

        yield return WaitForRoomEnter(15);
    }

    /// <summary>
    /// Tutorial segment for basic shooting (shoot, reload)
    /// </summary>
    /// <returns></returns>
    private IEnumerator BasicShootingSegment()
    {
        yield return WaitForRoomEnter(17);

        yield return FiringSegment();
        yield return ReloadingSegment();
        yield return ADSingSegment();
        yield return MovingTargetSegment();

        yield return UnlockDoor(pitchSegmentDoor);
    }

    private IEnumerator FiringSegment()
    {
        yield return WaitForDialogue(firingDialogue);

        yield return SpawnTarget(shootingSegmentSpawn.transform.position, false, false, 0, -1, false);
    }

    private IEnumerator ReloadingSegment()
    {
        yield return WaitForDialogue(reloadingDialogue);
        
        while (!currentWeapon.IsReloading) yield return null;
        while (currentWeapon.IsReloading) yield return null;
    }

    private IEnumerator ADSingSegment()
    {
        yield return WaitForDialogue(ADSingDialogue);

        while (!currentWeapon.IsADSing) yield return null;
        while (currentWeapon.IsADSing) yield return null;

        yield return WaitForDialogue(ADSAndShootDialogue);

        yield return SpawnTarget(shootingSegmentSpawn.transform.position, false, false, 0, -1, true);
    }

    private IEnumerator MovingTargetSegment()
    {
        yield return WaitForDialogue(MovingTargetDialogue);

        yield return SpawnTarget(shootingSegmentSpawn.transform.position, true, false, 3, -1, false);

        yield return SpawnTarget(shootingSegmentSpawn.transform.position, false, true, 1.5f, -1, false);

        yield return SpawnTarget(shootingSegmentSpawn.transform.position, true, true, 1.2f, -1, false);
    }

    /// <summary>
    /// Tutorial segment for the pitch shifting mechanic
    /// </summary>
    /// <returns></returns>
    private IEnumerator PitchShiftingSegment()
    {
        yield return WaitForRoomEnter(28);

        yield return Shifting();
        yield return ShootingCorrectPitch();

        yield return UnlockDoor(explainSegmentDoor);
    }
    private IEnumerator Shifting()
    {
        yield return WaitForDialogue(shiftingDialogue);

        // track pitch shifting here
        numberOfPitchShifts = 0;
        int requiredNumberOfPitchShifts = 12;
        while (numberOfPitchShifts < requiredNumberOfPitchShifts) yield return null;
    }   
    private IEnumerator ShootingCorrectPitch()
    {
        yield return WaitForDialogue(shootingCorrectPitch);

        yield return SpawnTarget(pitchSegmentSpawn.transform.position, true, false, 3, 6, false);

        yield return SpawnTarget(pitchSegmentSpawn.transform.position, false, false, 3, 4, false);

        yield return SpawnTarget(pitchSegmentSpawn.transform.position, true, false, 2, 11, false);

        yield return SpawnTarget(pitchSegmentSpawn.transform.position, true, true, 1, 2, false);
    }

    //
    // Helper functions
    //
    private IEnumerator WaitForDialogue(DialogueDataSO dialogue)
    {
        dialogueManager.ShowDialogue(dialogue);
        yield return new WaitUntil(() => !dialogueManager.isRunning);
    }
    
    private void ChangeCurrentWeaponReference(Weapon oldWeapon, Weapon newWeapon)
    {
        currentWeapon = newWeapon;

        if (oldWeapon != null) oldWeapon.OnPitchShift -= UpdatePitchCounter;

        newWeapon.OnPitchShift += UpdatePitchCounter;
    }

    private IEnumerator WaitForRoomEnter(float value)
    {
        yield return new WaitUntil(() => playerMovement.transform.position.z > value);
    }

    private IEnumerator SpawnTarget(Vector3 position, bool moveHorizontal, bool moveVertical, float range, int pitch, bool mustADS)
    {
        float speed = 1;

        GameObject tutorialTarget = targetSpawner.SpawnTarget(position, moveHorizontal, moveVertical, speed, range, pitch, mustADS);
        
        yield return new WaitUntil(() => tutorialTarget == null);
    }

    private IEnumerator UnlockDoor(GameObject door, float duration = 1f)
    {
        Renderer doorRenderer = door.GetComponent<Renderer>();
        float doorHeight = doorRenderer.bounds.size.y;
        float error = 0.01f;

        Vector3 startPos = door.transform.position;
        Vector3 endPos = startPos - new Vector3(0, doorHeight + error, 0);

        float timeElapsed = 0;

        while (timeElapsed < duration)
        {
            float t = timeElapsed / duration;
            
            door.transform.position = Vector3.Lerp(startPos, endPos, t);

            timeElapsed += Time.deltaTime;
            yield return null;
        }
        door.transform.position = endPos; 
    }

    private void UpdatePitchCounter() => numberOfPitchShifts++;
}
