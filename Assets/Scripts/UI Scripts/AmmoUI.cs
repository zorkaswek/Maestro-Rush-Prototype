using TMPro;
using UnityEngine;

/// <summary>
/// This class takes care of the ammunition UI of the selected weapon. It is attached to a TMP component and changes
/// the text every time that it's needed I.E. every time a gun is swapped and when a bullet is shot.
/// </summary>
public class AmmoUI : MonoBehaviour
{
    [SerializeField] private WeaponManager weaponManager;
    [SerializeField] private TextMeshProUGUI TextMeshPro;
    private Weapon currentActiveWeapon;

    void Start()
    {
        weaponManager.OnWeaponChanged += HandleGunSwitchAmmo;

        // Manually set ammo on startup.
        if (weaponManager.CurrentWeapon != null)
        {
            HandleGunSwitchAmmo(null, weaponManager.CurrentWeapon);
        }
    }

    private void OnDisable()
    {
        if (weaponManager != null) weaponManager.OnWeaponChanged -= HandleGunSwitchAmmo;
        if (currentActiveWeapon != null) currentActiveWeapon.OnAmmoChange -= UpdateAmmoUI;
    }

    private void UpdateAmmoUI()
    {
        if (currentActiveWeapon != null)
        {
            TextMeshPro.text = $"{currentActiveWeapon.CurrentAmmo}/{currentActiveWeapon.MagazineSize}";
        }
    }

    private void HandleGunSwitchAmmo(Weapon oldWeapon, Weapon newWeapon)
    {
        currentActiveWeapon = newWeapon;

        if (oldWeapon != null)
        {
            oldWeapon.OnAmmoChange -= UpdateAmmoUI;
        }
        

        if (newWeapon != null)
        {
            newWeapon.OnAmmoChange += UpdateAmmoUI;
        } 

        UpdateAmmoUI();
    }
}
