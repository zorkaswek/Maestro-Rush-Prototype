using UnityEngine;
/// <summary>
/// Contains the stats of the weapon
/// </summary>
[CreateAssetMenu(fileName = "WeaponStatsSO", menuName = "Scriptable Objects/WeaponStatsSO")]
public class WeaponStatsSO : ScriptableObject
{
    [Header("General")]
    public WeaponType weaponType;
    public float damage;
    public float fireRate;
    public float reloadTime;
    public int magazineSize;

    [Header("Firing Type")]
    public FireType fireType;
    public float boltCycleTime;

    [Header("Damage Falloff")]
    public float maxDamage;
    public float minDamage;
    public float rangeForMaxDamage;
    public float rangeForMinDamage;
}
