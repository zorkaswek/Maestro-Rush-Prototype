using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// Responsible for building and displaying any text in the dialogue box
/// </summary>
public class DialogueBuilder
{
    private TextMeshProUGUI tmpro_ui;
    private TextMeshPro tmpro_world;
    public TMP_Text tmpro => tmpro_ui != null ? tmpro_ui : tmpro_world;
    public string currentText => tmpro.text;
    public string targetText { get; private set; } = ""; // What we want to add
    public string preText { get; private set; } = ""; // What was already cached before
    public string fullTargetText => preText + targetText; // Full text that the architect should be building
    public enum BuildMethod { instant, typeWriter, fade };
    public BuildMethod buildMethod = BuildMethod.instant; // The type of display
    public Color textColor { get { return tmpro.color; } set { tmpro.color = value; } }
    public float speed { get { return baseSpeed * speedMultiplier; } set { speedMultiplier = value; } }
    private const float baseSpeed = 1;
    private float speedMultiplier = 1f;
    public int charactersPerCycle { get { return speed <= 2f ? characterMultiplier : speed <= 2.5f ? characterMultiplier * 2 : characterMultiplier * 3; } } // Actual display speed
    private int characterMultiplier = 1;
    public bool hurryUp = false; // Whether we want the text to display faster
    private Coroutine buildProcess = null; // Reference to current running coroutine
    public bool isBuilding => buildProcess != null;

    public DialogueBuilder(TextMeshProUGUI tmpro_ui)
    {
        this.tmpro_ui = tmpro_ui;
    }
    public DialogueBuilder(TextMeshPro tmpro_world)
    {
        this.tmpro_world = tmpro_world;
    }
    // Builds the text, removing what was previously in the text architect
    public Coroutine Build(string text)
    {
        preText = "";
        targetText = text;

        Stop();

        buildProcess = tmpro.StartCoroutine(Building());
        return buildProcess;
    }
    // Appends the text to what is already in the text architect
    public Coroutine Append(string text)
    {
        preText = tmpro.text;
        targetText = text;

        Stop();

        buildProcess = tmpro.StartCoroutine(Building());
        return buildProcess;
    }
    // Stop the current running coroutine
    public void Stop()
    {
        if (!isBuilding) return;

        tmpro.StopCoroutine(buildProcess);
    }
    IEnumerator Building()
    {
        Prepare();

        switch (buildMethod)
        {
            case BuildMethod.typeWriter:
                yield return Build_TypeWriter();
                break;
        }

        OnComplete();
    }
    // Runs on completion of the build process
    private void OnComplete()
    {
        buildProcess = null;
        hurryUp = false;
    }
    // Instantly complete building process
    public void ForceComplete()
    {
        switch (buildMethod)
        {
            case BuildMethod.typeWriter:
                tmpro.maxVisibleCharacters = tmpro.textInfo.characterCount;
                break;
        }

        Stop();
        OnComplete();
    }
    // Runs before starting the build process
    private void Prepare()
    {
        switch (buildMethod)
        {
            case BuildMethod.instant:
                Prepare_Instant();
                break;
            case BuildMethod.typeWriter:
                Prepare_TypeWriter();
                break;
        }
    }
    private void Prepare_Instant()
    {
        tmpro.color = tmpro.color;
        tmpro.text = fullTargetText;
        tmpro.ForceMeshUpdate(); // immediate update of text (content, font size, style, alignment, etc.)
        tmpro.maxVisibleCharacters = tmpro.textInfo.characterCount; // ensure all characters are rendered
    }
    private void Prepare_TypeWriter()
    {
        tmpro.color = tmpro.color;
        tmpro.maxVisibleCharacters = 0;
        tmpro.text = preText;

        if (preText != "")
        {
            tmpro.ForceMeshUpdate();
            tmpro.maxVisibleCharacters = tmpro.textInfo.characterCount; // Show pretext
        }
        tmpro.text += targetText; // Adding the new text we want to display
        tmpro.ForceMeshUpdate();
    }
    private IEnumerator Build_TypeWriter()
    {
        float charProgress = 0f; // Tracks partial character progress
        
        // While not all characters are visible
        while (tmpro.maxVisibleCharacters < tmpro.textInfo.characterCount)
        {   
            // Characters per second (recalculate each frame in case hurryUp changes)
            float charsPerSecond = (hurryUp ? charactersPerCycle * 5f : charactersPerCycle) * speed * 70f;
            
            // Add characters based on time elapsed THIS frame
            charProgress += charsPerSecond * Time.deltaTime;
            
            // Convert progress to actual character count
            int charsToAdd = Mathf.FloorToInt(charProgress);
            if (charsToAdd > 0)
            {
                tmpro.maxVisibleCharacters += charsToAdd;
                charProgress -= charsToAdd; // Keep the fractional remainder
                
                // Clamp to total character count
                tmpro.maxVisibleCharacters = Mathf.Min(tmpro.maxVisibleCharacters, tmpro.textInfo.characterCount);
            }

            yield return null; // Wait one frame
        }
    }
}
