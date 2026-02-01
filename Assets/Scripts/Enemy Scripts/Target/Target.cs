using UnityEngine;
using TMPro; // Required for TextMeshPro

public class Target : MonoBehaviour, IBulletHittable
{
    [Header("Visuals")]
    [SerializeField] private TMP_Text pitchLabel; // Works with both World Text and UI Text

    private Vector3 startPosition;
    private bool moveHorizontal;
    private bool moveVertical;
    private float speed;
    private float range;
    private bool isInitialized = false;
    private bool requiresADS;
    private int requiredPitch;

    // The note mapping (copied from your PitchUI)
    private readonly string[] noteMap = new string[]
    {
        "C", "C# / Db", "D", "D# / Eb", "E", "F", "F# / Gb", "G", "G# / Ab", "A", "A# / Bb", "B", "C (8va)"
    };

    public void Initialize(bool horizontal, bool vertical, float moveSpeed, float moveRange, int requiredPitch, bool requiresADS)
    {
        startPosition = transform.position;
        moveHorizontal = horizontal;
        moveVertical = vertical;
        speed = moveSpeed;
        range = moveRange;
        isInitialized = true;
        this.requiresADS = requiresADS;
        this.requiredPitch = requiredPitch;

        // Apply the visual text update immediately upon initialization
        UpdatePitchLabel();
    }

    void Update()
    {
        HandleMovement();
    }

    void HandleMovement()
    {
        if (!isInitialized) return;

        float movementOffset = Mathf.Sin(Time.time * speed) * range;
        Vector3 currentPosition = startPosition;

        if (moveHorizontal) currentPosition.x += movementOffset;
        if (moveVertical) currentPosition.y += movementOffset;

        transform.position = currentPosition;
    }

    private void UpdatePitchLabel()
    {
        if (pitchLabel == null) return;

        if (requiredPitch == -1)
        {
            pitchLabel.gameObject.SetActive(false);
            return;
        }

        if (requiredPitch >= 1 && requiredPitch <= noteMap.Length)
        {
            pitchLabel.gameObject.SetActive(true);
            pitchLabel.text = noteMap[requiredPitch - 1]; 
        }
    }

    public void HandleHit(float damage, Vector3 incomingVelocity, Vector3 impactLocation, BulletInfo bulletInfo)
    {
        if (requiresADS && !bulletInfo.isADSing) return;

        if (requiredPitch != -1 && bulletInfo.pitch != requiredPitch) return;

        Destroy(gameObject);
    }
}