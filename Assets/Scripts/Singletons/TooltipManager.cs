using System;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// The manager that actives the TooltipUI, and handles external communication
/// </summary>
public class TooltipManager : MonoBehaviour
{
    public static TooltipManager Instance { get; private set; }
    [SerializeField] private TooltipUI tooltipUI;
    [SerializeField] private InputManager inputManager;
    
    public Action tooltipFinished;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    void OnEnable()
    {
        tooltipUI.tooltipFinished += HideTooltip;
    }
    
    void OnDisable()
    {
        tooltipUI.tooltipFinished -= HideTooltip;
    }
    public void ShowTooltip(TooltipDataSO tooltipData)
    {
        inputManager.SwitchToUI();
        tooltipUI.gameObject.SetActive(true);
        tooltipUI.SetTooltipData(tooltipData.pages);
    }

    private void HideTooltip()
    {
        inputManager.SwitchToGameplay();
        tooltipUI.gameObject.SetActive(false);
        tooltipFinished?.Invoke();
    }
}
