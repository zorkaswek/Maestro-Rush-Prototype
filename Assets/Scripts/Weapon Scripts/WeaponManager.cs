using System;
using UnityEngine;
using UnityEngine.InputSystem;

public enum WeaponType
{
    Whole,
    Half,
    Quarter,
    Eighth,
    Sixteenth,
}
public enum FireType
{
    FullAuto,
    SemiAuto,
    BoltAction
}

public class WeaponManager : MonoBehaviour
{
    public event Action<Weapon, Weapon> OnWeaponChanged;

    [SerializeField] private NoteWriter noteWriter;

    [SerializeField] private GameObject[] weapons;
    public Weapon CurrentWeapon { get; private set; }

    WeaponType currentWeaponType = WeaponType.Whole;
    private void Awake()
    {
        UpdateCurrentGun(currentWeaponType);
    }

    public void SwitchWeapon(WeaponType weaponType)
    {
        if (currentWeaponType == weaponType) return;
        UpdateCurrentGun(weaponType);

        weapons[(int)currentWeaponType].SetActive(false);

        currentWeaponType = weaponType;
    }

    private void UpdateCurrentGun(WeaponType weaponType)
    {
        if (weapons.Length == 0) return;
        GameObject newWeaponObj = weapons[(int)weaponType];
        newWeaponObj.SetActive(true);
        Weapon newWeapon = newWeaponObj.GetComponent<Weapon>();
        Weapon oldWeapon = CurrentWeapon;

        CurrentWeapon = newWeapon;

        newWeapon.Initialize(noteWriter);

        OnWeaponChanged?.Invoke(oldWeapon, newWeapon);

    }

    public void SelectWeapon(InputAction.CallbackContext context)
    {
        if (context.started) // when the button is pressed
        {
            int weaponIndex = context.action.GetBindingIndexForControl(context.control);
            if (weaponIndex >= weapons.Length) return;
            SwitchWeapon((WeaponType)weaponIndex);
        }
    }

    public void HandleShootInput(InputAction.CallbackContext context)
    {
        if (CurrentWeapon != null)
        {
            CurrentWeapon.HandleShootInput(context);
        }
    }

    public void HandleReloadInput(InputAction.CallbackContext context)
    {
        if (CurrentWeapon != null)
        {
            CurrentWeapon.HandleReloadInput(context);
        }
    }

    public void ADS(InputAction.CallbackContext context)
    {
        if (CurrentWeapon != null)
        {
            CurrentWeapon.ADS(context);
        }
    }
    public void OnScroll(InputAction.CallbackContext context)
    {
        if (CurrentWeapon == null) return;

        if (!context.performed) return;

        float scrollValue = context.ReadValue<float>();

        if (scrollValue > 0)
        {
            CurrentWeapon.IncrementPitch();
        }
        else if (scrollValue < 0)
        {
            CurrentWeapon.DecrementPitch();
        }
    }
}
