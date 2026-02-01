using UnityEngine;
using System;

public class TooltipInteractable : Interactable
{
    [SerializeField] private TooltipDataSO data;

    public void SetTooltipData(TooltipDataSO newData)
    {
        data = newData;
    }

    public override string GetPrompt() => data.prompt;

    public override void Interact(Action Callback)
    {
        if (TooltipManager.Instance == null)
        {
            Debug.LogError("TooltipManager missing!");
            return;
        }

        void OnTooltipFinished()
        {
            TooltipManager.Instance.tooltipFinished -= OnTooltipFinished;
            Callback?.Invoke();
        };

        TooltipManager.Instance.tooltipFinished += OnTooltipFinished;

        TooltipManager.Instance.ShowTooltip(data);
    }
}
