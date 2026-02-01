using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponADS : MonoBehaviour
{
    public event Action<bool> onADSChanged;

    [SerializeField] private Transform weaponPosition;
    [SerializeField] private Transform ADSPosition;

    [SerializeField] private float ADSSpeed = 5;
    [SerializeField] private bool IncludeScope = false;

    [SerializeField] private GameObject scopeCamera;
    [SerializeField] private GameObject scopequad;
    [SerializeField] private GameObject ADSOverlay;
    [SerializeField] private GameObject weaponModel;

    private Weapon weapon;

    private bool ADSing = false;
    public bool IsADSing
    {
        get { return ADSing; }
        set
        {
            ADSing = value;
            onADSChanged?.Invoke(ADSing);
            scopeAnimationDone = false;
        }
    }

    private bool scopeAnimationDone = true;
    private float epsilon = 0.001f;

    private void Start()
    {
        weapon = GetComponent<Weapon>();
    }


    public void ADS(InputAction.CallbackContext context)
    {
        if (context.started && !weapon.IsReloading)
        {
            IsADSing = true;
        }
        else if (context.canceled)
        {
            IsADSing = false;
        }
    }

    private void Update()
    {
        MoveWeaponPosition();

        if (!IncludeScope) return;
        
        if (IsADSing && (transform.localPosition - ADSPosition.localPosition).magnitude < 0.2f) // distance when you want to enable scope
        {
            ToggleScope(true);
        } 
        else if (!IsADSing)
        {
            ToggleScope(false);
        }
    }

    // Move position from default position to ads position, also avoid jitter by only applying transforms if animation is not done.
    private void MoveWeaponPosition()
    {
        Vector3 target = IsADSing ? ADSPosition.localPosition : weaponPosition.localPosition;
        float distanceToTravel = (target - transform.localPosition).magnitude;
        if (!scopeAnimationDone)
        {
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, target, ADSSpeed * Time.deltaTime);
            scopeAnimationDone = distanceToTravel < epsilon;
            if (scopeAnimationDone)
            {
                transform.localPosition = target;
            }
        }
    }

    private void ToggleScope(bool toggle)
    {
        scopeCamera.SetActive(toggle);
        scopequad.SetActive(toggle);
        if (ADSOverlay != null) ADSOverlay.SetActive(toggle);
        weaponModel.SetActive(!toggle); // Make weapon invisible when scoping
    }

    private void OnDisable()
    {
        if (IncludeScope) ToggleScope(false);
        scopeAnimationDone = true;
        transform.localPosition = weaponPosition.localPosition;
    }
}
