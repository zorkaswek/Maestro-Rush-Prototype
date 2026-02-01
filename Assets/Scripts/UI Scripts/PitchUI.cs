using TMPro;
using UnityEngine;

public class PitchUI : MonoBehaviour
{
    [SerializeField] private WeaponManager weaponManager;
    private TextMeshProUGUI currentPitchValue;
    private Weapon currentWeapon;

    void Start()
    {
        currentPitchValue = GetComponentInChildren<TextMeshProUGUI>();

        currentWeapon = weaponManager.CurrentWeapon;

        weaponManager.OnWeaponChanged += ChangeCurrentWeaponReference;

        currentWeapon.OnPitchShift += ChangePitchValue;
    }

    private void ChangeCurrentWeaponReference(Weapon oldWeapon, Weapon newWeapon)
    {
        currentWeapon = newWeapon;

        if (oldWeapon != null) oldWeapon.OnPitchShift -= ChangePitchValue;

        currentWeapon.OnPitchShift += ChangePitchValue;
        this.ChangePitchValue();
    }

    private readonly string[] noteMap = new string[] 
    { 
        "C", "C# / Db", "D", "D# / Eb", "E", "F", "F# / Gb", "G", "G# / Ab", "A", "A# / Bb", "B", "C (8va)" 
    };

    private void ChangePitchValue()
    {
        int pitch = currentWeapon.Pitch;

        if (pitch >= 1 && pitch <= noteMap.Length)
        {
            currentPitchValue.text = noteMap[pitch - 1];
        }
        else
        {
            currentPitchValue.text = "-";
        }
    }
}
