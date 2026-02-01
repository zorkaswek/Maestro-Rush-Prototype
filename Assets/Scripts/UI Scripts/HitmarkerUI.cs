using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HitmarkerUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image hitmarkerImage;
    [SerializeField] private WeaponManager weaponManager;

    [Header("Settings")]
    [SerializeField] private float fadeDuration = 0.2f;
    private Coroutine fadeCoroutine;

    private void Awake()
    {
        hitmarkerImage.canvasRenderer.SetAlpha(0f);
    }

    private void Start()
    {
        if (weaponManager != null && weaponManager.CurrentWeapon != null)
        {
            OnWeaponSwapped(null, weaponManager.CurrentWeapon);
        }
    }

    private void OnEnable()
    {
        hitmarkerImage.canvasRenderer.SetAlpha(0f);

        weaponManager.OnWeaponChanged += OnWeaponSwapped;

        if (weaponManager.CurrentWeapon != null) weaponManager.CurrentWeapon.OnEnemyHit += ShowHitmarker;
    }

    private void OnDisable()
    {
        hitmarkerImage.canvasRenderer.SetAlpha(0f);

        weaponManager.OnWeaponChanged -= OnWeaponSwapped;

        if (weaponManager.CurrentWeapon != null) weaponManager.CurrentWeapon.OnEnemyHit -= ShowHitmarker;
    }

    private void OnWeaponSwapped(Weapon oldWeapon, Weapon newWeapon)
    {
        if (oldWeapon != null) oldWeapon.OnEnemyHit -= ShowHitmarker;

        if (newWeapon != null) newWeapon.OnEnemyHit += ShowHitmarker;   
    }

    public void ShowHitmarker()
    {
        // Standard fade logic
        hitmarkerImage.canvasRenderer.SetAlpha(1f);

        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeOut());
    }

    private IEnumerator FadeOut()
    {
        float startAlpha = 1f;
        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, 0f, time / fadeDuration);
            hitmarkerImage.canvasRenderer.SetAlpha(alpha);
            yield return null;
        }
        hitmarkerImage.canvasRenderer.SetAlpha(0f);
    }
}
