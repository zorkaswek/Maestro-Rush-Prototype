using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System;
/// <summary>
/// The functionality for displaying the actual tooltip in the UI
/// </summary>
public class TooltipUI : MonoBehaviour
{
    [Header("Content")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI bodyText;
    [SerializeField] private Image image;
    [SerializeField] private TextMeshProUGUI pageCount;

    [Header("Navigation")]
    [SerializeField] private Button nextButton;
    [SerializeField] private Button prevButton;
    [SerializeField] private TextMeshProUGUI nextButtonText;
    [SerializeField] private TextMeshProUGUI prevButtonText;

    // Internal
    private List<TooltipPage> currentPages;
    private int currentPageIndex = 0;

    // Actions
    public Action tooltipFinished;

    void Awake()
    {   
        // Setup button listeners
        nextButton.onClick.AddListener(OnNextClick);
        prevButton.onClick.AddListener(OnPrevClick);
    }

    // Used to set a new tooltip
    public void SetTooltipData(List<TooltipPage> pages)
    {
        currentPages = pages;
        currentPageIndex = 0;
        
        UpdateTooltip();
    }

    private void UpdateTooltip()
    {
        if (currentPages == null || currentPages.Count == 0) throw new Exception("Scriptable object not set correctly");

        TooltipPage page = currentPages[currentPageIndex];

        titleText.text = page.title;
        bodyText.text = page.text;

        // Setting the image
        if (page.sprite == null) image.gameObject.SetActive(false);
        else
        {
            image.gameObject.SetActive(true);
            image.sprite = page.sprite;
            image.preserveAspect = true;
        }

        // No prev button if on first page
        prevButton.interactable = currentPageIndex > 0;

        // Change next button text if last page
        bool isLastPage = currentPageIndex == currentPages.Count - 1;
        nextButtonText.text = isLastPage ? "Close" : "Next";

        // Rebuild the layout
        LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());

        UpdatePageCount();
    }

    private void UpdatePageCount()
    {
        pageCount.text = $"{currentPageIndex+1}/{currentPages.Count}";   
    }

    private void OnNextClick()
    {
        if (currentPageIndex < currentPages.Count - 1)
        {
            currentPageIndex++;
            UpdateTooltip();
        }
        else
        {
            tooltipFinished?.Invoke();
        }
    }

    private void OnPrevClick()
    {
        if (currentPageIndex > 0)
        {
            currentPageIndex--;
            UpdateTooltip();
        }
    }

    void OnDestroy()
    {   
        nextButton.onClick.RemoveAllListeners();
        prevButton.onClick.RemoveAllListeners();
    }
}
