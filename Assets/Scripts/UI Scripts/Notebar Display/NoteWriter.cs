
using UnityEngine;
using System.Collections.Generic;
using System;

public class NoteWriter : MonoBehaviour
{
    public event Action<int, Note> OnAddBlockedShot;
    public event Action<int, Rest> OnAddBlockedReload;
    public event Action<int, Note> OnAddNote;
    public event Action<int, Rest> OnAddRest;
    [SerializeField] private WeaponManager weaponManager;

    private Weapon currentWeapon;
    public int remainingDuration;

    public void Awake()
    {
        this.remainingDuration = 16;
    }
    private void Start()
    {
        if (!this.weaponManager || !this.weaponManager.CurrentWeapon) return;
        this.currentWeapon = this.weaponManager.CurrentWeapon;
        this.Subscribe(this.currentWeapon);
        this.weaponManager.OnWeaponChanged += this.ChangeWeapon;
    }
    private void OnDisable()
    {
        if (this.weaponManager == null) return;
        this.Unsubscribe(this.currentWeapon);
        this.weaponManager.OnWeaponChanged -= this.ChangeWeapon;
    }

    private void Subscribe(Weapon weapon)
    {
        weapon.OnShotFired += this.AddNoteToBar;
        weapon.OnReloadStarted += this.AddRestToBar;
        weapon.OnShotBlocked += this.ShowBlockedShot;
        weapon.OnReloadBlocked += this.ShowBlockedReload;
    }

    private void Unsubscribe(Weapon weapon)
    {
        weapon.OnShotFired -= this.AddNoteToBar;
        weapon.OnReloadStarted -= this.AddRestToBar;
        weapon.OnShotBlocked -= this.ShowBlockedShot;
        weapon.OnReloadBlocked -= this.ShowBlockedReload;
    }

    private void ChangeWeapon(Weapon oldWeapon, Weapon newWeapon)
    {
        // Unsubscriptions for old weapon.
        if (oldWeapon != null)
            this.Unsubscribe(oldWeapon);

        // Subscriptions for new weapon, and save reference to it.
        this.currentWeapon = newWeapon;
        if (this.currentWeapon != null)
            this.Subscribe(this.currentWeapon);
    }

    private void AddNoteToBar()
    {
        // Create note and trigger event for ui.
        Note note = new(this.currentWeapon.WeaponType, this.currentWeapon.pitch);
        this.OnAddNote?.Invoke(this.remainingDuration, note);

        // Update remaining duration and possibly clear bar.
        this.remainingDuration -= note.duration;
        if (this.remainingDuration <= 0) this.ClearBar();
    }

    private void AddRestToBar()
    {
        // Create rest and trigger event for ui.
        Rest rest = new Rest(this.currentWeapon.WeaponType);
        this.OnAddRest?.Invoke(this.remainingDuration, rest);

        // Update remaining duration and possibly clear bar.
        this.remainingDuration -= rest.duration;
        if (this.remainingDuration <= 0) this.ClearBar();
    }

    private void ShowBlockedShot()
    {
        // Invoke blocked shot event.
        Note note = new Note(this.currentWeapon.WeaponType, this.currentWeapon.pitch);
        this.OnAddBlockedShot?.Invoke(this.remainingDuration, note);
    }

    private void ShowBlockedReload()
    {
        // Invoke blocked reload event.
        Rest rest = new Rest(this.currentWeapon.WeaponType);
        this.OnAddBlockedReload?.Invoke(this.remainingDuration, rest);
    }

    private void ClearBar()
    {
        this.remainingDuration = 16;
    }
}


