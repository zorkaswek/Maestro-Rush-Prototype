using UnityEngine;
using UnityEngine.UI;

public class WeaponIconUI : MonoBehaviour
{
    [SerializeField] private WeaponManager weaponManager;

    [Header("Icons")]
    [SerializeField] private Sprite fullIcon;
    [SerializeField] private Sprite halfIcon;
    [SerializeField] private Sprite quarterIcon;
    [SerializeField] private Sprite eightIcon;
    [SerializeField] private Sprite sixteenthIcon;

    private Image icon;

    void OnEnable()
    {
        this.weaponManager.OnWeaponChanged += this.UpdateIcon;
        this.icon = this.GetComponent<Image>();
    }

    private void OnDisable()
    {
        this.weaponManager.OnWeaponChanged -= this.UpdateIcon;
    }

    private void UpdateIcon(Weapon oldWeapon, Weapon newWeapon)
    {
        switch (newWeapon.WeaponType)
        {
            case WeaponType.Whole:
                this.icon.sprite = this.fullIcon;
                break;
            case WeaponType.Half:
                this.icon.sprite = this.halfIcon;
                break;
            case WeaponType.Quarter:
                this.icon.sprite = this.quarterIcon;
                break;
            case WeaponType.Eighth:
                this.icon.sprite = this.eightIcon;
                break;
            case WeaponType.Sixteenth:
                this.icon.sprite = this.sixteenthIcon;
                break;
        }

    }
}
