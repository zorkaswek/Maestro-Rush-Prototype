using UnityEngine;
using UnityEngine.InputSystem;
using System;
using System.Collections;
using FMOD.Studio;
using FMODUnity;
/// <summary>
/// Weapon manager class, has access to all other weapon scripts and manages them
/// </summary>
public class Weapon : MonoBehaviour
{
    [Header("Weapon Components")]
    [SerializeField] WeaponAnimation weaponAnimation;
    [SerializeField] WeaponStatsSO weaponStatsSO;
    private WeaponADS weaponADS;

    [Header("Shooting Settings")]
    [SerializeField] ShootingType shootingType;
    [SerializeField] Transform firePoint;
    [SerializeField] GameObject bulletPrefab;

    // Unity Actions
    public event Action OnShotFired;
    public event Action OnShotBlocked;
    public event Action OnReloadFinished;
    public event Action OnReloadStarted;
    public event Action OnReloadBlocked;
    public event Action OnAmmoChange;
    public event Action OnEnemyHit;
    public event Action OnPitchShift;

    // Stat fields
    public int pitch;
    private int minPitch = 1;
    private int maxPitch = 13;
    private float damage;
    private float fireRate;
    private float reloadTime;
    private int magazineSize;
    private WeaponType weaponType;
    private FireType fireType;
    private NoteWriter noteWriter;

    // Internal 
    private float fireCooldown = 0f;
    private bool isReloading;
    private bool isBolting;
    private int currentAmmo;
    private bool isTriggerHeld = false;
    private EventInstance ChromaticScaleEvent;
    private int noteDuration;

    // Getters
    public int MagazineSize { get => magazineSize; }

    public int CurrentAmmo
    {
        get => currentAmmo;
        private set
        {
            currentAmmo = value;
            OnAmmoChange?.Invoke();
        }
    }

    public bool IsADSing { get => weaponADS.IsADSing; }
    public bool IsReloading { get => isReloading; }
    public int Pitch { get => pitch; }

    public WeaponType WeaponType { get => weaponType; }

    // Enums
    private enum ShootingType { Hitscan, Projectile }

    void Awake()
    {
        damage = weaponStatsSO.damage;
        fireRate = weaponStatsSO.fireRate;
        reloadTime = weaponStatsSO.reloadTime;
        magazineSize = weaponStatsSO.magazineSize;
        weaponType = weaponStatsSO.weaponType;
        fireType = weaponStatsSO.fireType;

        CurrentAmmo = magazineSize;
        pitch = 1;
        noteDuration = GetDurationFromType(weaponType);
        
        // Create the chromatic scale event
        ChromaticScaleEvent = RuntimeManager.CreateInstance("event:/Chromatic scale");

        weaponADS = GetComponent<WeaponADS>();
    }

    private void OnEnable()
    {
        // Reset the reload and bolting
        isReloading = false;
        isBolting = false;
        fireCooldown = 0f;
    }

    public void Initialize(NoteWriter writer)
    {
        noteWriter = writer;
    }

    public void IncrementPitch()
    {
        pitch = (pitch < maxPitch) ? pitch + 1 : minPitch;
        // Update the pitch parameter in FMOD
        ChromaticScaleEvent.setParameterByName("Pitch", pitch);
        OnPitchShift?.Invoke();
    } 
    public void DecrementPitch()
    {
        pitch = (pitch > minPitch) ? pitch - 1 : maxPitch;
        // Update the pitch parameter in FMOD
        ChromaticScaleEvent.setParameterByName("Pitch", pitch);
        OnPitchShift?.Invoke();
    }

    void Update()
    {
        // Full Auto: Hold down trigger
        if (weaponStatsSO.fireType == FireType.FullAuto && isTriggerHeld) TryShoot();
    }

    public void HandleReloadInput(InputAction.CallbackContext context)
    {
        if (context.performed) TryReload();
    }

    public void HandleShootInput(InputAction.CallbackContext context)
    {
        // Full Auto: Hold down trigger
        if (weaponStatsSO.fireType == FireType.FullAuto)
        {
            isTriggerHeld = context.ReadValueAsButton();
        }
        // Semi or Bolt: Fire once on click
        else if (context.performed)
        {
            TryShoot();
        }
    }

    public void ADS(InputAction.CallbackContext context)
    {
        weaponADS.ADS(context);
    }

    private void TryShoot()
    {
        if (isReloading || isBolting) return;
        if (Time.time < fireCooldown) return;
        if (currentAmmo <= 0) return;
        if (noteDuration > noteWriter.remainingDuration)
        {
            this.OnShotBlocked?.Invoke();
            return;
        }

        fireCooldown = Time.time + 1f / fireRate;
        CurrentAmmo--;

        Shoot();

        if (weaponStatsSO.fireType == FireType.BoltAction && currentAmmo > 0)
        {
            StartCoroutine(RunBoltAction());
        }

        PlayNoteSound();
    }

    private void Shoot()
    {
        OnShotFired?.Invoke();
        if (shootingType == ShootingType.Hitscan) HitscanShoot();
        else if (shootingType == ShootingType.Projectile) ProjectileShoot();
        else throw new NotImplementedException("Invalid ShootingType");
    }

    private void ProjectileShoot()
    {
        GameObject bulletObj = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Bullet bullet = bulletObj.GetComponent<Bullet>();

        BulletInfo bulletInfo = new BulletInfo(
            pitch, 
            noteDuration, 
            IsADSing
        );

        // Pass the OnEnemyHit action to the bullet
        bullet.Initialise(
            firePoint.forward, 
            bulletInfo, 
            () => OnEnemyHit?.Invoke()
        );

        ChromaticScaleEvent.start();
    }

    private void HitscanShoot()
    {
        RaycastHit hit;
        if (Physics.Raycast(firePoint.position, firePoint.forward, out hit))
        {
            if (hit.transform.TryGetComponent<IBulletHittable>(out var target))
            {
                OnEnemyHit?.Invoke();

                BulletInfo bulletInfo = new BulletInfo(
                    pitch, 
                    noteDuration, 
                    IsADSing
                );
                
                target.HandleHit(
                    CalculateDamage(hit.distance),
                    firePoint.forward.normalized,
                    hit.point,
                    bulletInfo
                );
            }
        }
        
        ChromaticScaleEvent.start();
    }

    private float CalculateDamage(float distance)
    {
        if (distance <= weaponStatsSO.rangeForMaxDamage)
        {
            return weaponStatsSO.maxDamage;
        }
        else if (distance <= weaponStatsSO.rangeForMinDamage)
        {
            float fraction = (distance - weaponStatsSO.rangeForMinDamage) / (weaponStatsSO.rangeForMaxDamage - weaponStatsSO.rangeForMinDamage);
            float smoothCurveValue = 1 - 3 * (float)Math.Pow(fraction, 3) + 2 * (float)Math.Pow(fraction, 3); // smooth curve
            float damage = weaponStatsSO.minDamage + (weaponStatsSO.maxDamage - weaponStatsSO.minDamage) * (1 - smoothCurveValue);
            return damage;
        }
        else
        {
            return weaponStatsSO.minDamage;
        }
    }

    private void TryReload()
    {
        if (this.isReloading) return;
        if (this.noteDuration > this.noteWriter.remainingDuration)
        {
            this.OnReloadBlocked?.Invoke();
            return;
        }

        this.StartCoroutine(this.Reload());
    }

    private IEnumerator Reload()
    {
        weaponADS.IsADSing = false;

        // Start the reload
        isReloading = true;
        OnReloadStarted?.Invoke();

        yield return new WaitForSeconds(reloadTime);

        // Finish the reload
        isReloading = false;
        CurrentAmmo = magazineSize;
        OnReloadFinished?.Invoke();
    } 

    private void PlayNoteSound()
    {
        // Create event instance
        EventInstance ChromaticScaleEvent = RuntimeManager.CreateInstance("event:/Chromatic scale");

        // Set pitch parameter
        if (!ChromaticScaleEvent.isValid())
        {
            Debug.LogError("FMOD Error: Event Instance is Invalid! Check path or Banks.");
            return;
        }

        // 3. Set Params
        FMOD.RESULT PitchRes1 = ChromaticScaleEvent.setParameterByName("Pitch", pitch);
        if (PitchRes1 != FMOD.RESULT.OK) Debug.LogError($"FMOD Pitch Error: {PitchRes1}");

        FMOD.RESULT DurationRes2 = ChromaticScaleEvent.setParameterByName("Duration", (float)weaponType);
        if (DurationRes2 != FMOD.RESULT.OK) Debug.LogError($"FMOD Duration Error: {DurationRes2}");
        
        ChromaticScaleEvent.set3DAttributes(RuntimeUtils.To3DAttributes(firePoint.position));

        // Start the event
        ChromaticScaleEvent.start();

        // Release the event
        ChromaticScaleEvent.release();
    }

    private IEnumerator RunBoltAction()
    {
        isBolting = true;

        yield return new WaitForSeconds(weaponStatsSO.boltCycleTime);

        isBolting = false;
    }

    private int GetDurationFromType(WeaponType type)
    {
        int duration = type switch
        {
            WeaponType.Sixteenth    => 1,
            WeaponType.Eighth       => 2,
            WeaponType.Quarter      => 4,
            WeaponType.Half         => 8,
            WeaponType.Whole         => 16,
            _ => 1
        };

        return duration;
    }
}
