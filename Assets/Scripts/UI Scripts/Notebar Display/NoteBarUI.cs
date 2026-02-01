using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using Random = UnityEngine.Random;

public class NoteBarUI : MonoBehaviour
{
    [SerializeField] private RectTransform collector;
    [SerializeField] private NoteWriter noteWriter;

    [SerializeField] private GameObject notePrefab;
    [SerializeField] private MusicalSymbolSpriteLibrary noteSprites;

    [SerializeField] private GameObject restPrefab;
    [SerializeField] private MusicalSymbolSpriteLibrary restSprites;

    [SerializeField] private float unitWidth = 46f;
    [SerializeField] private float symbolSpacing = 12f;

    private GameObject blockedNoteObject;
    private GameObject blockedRestObject;
    private Note blockedNote;
    private Rest blockedRest;

    void Start()
    {
        this.blockedNote = Note.Sentinel;
        this.blockedRest = Rest.Sentinel;
    }

    private void OnEnable()
    {
        this.noteWriter.OnAddNote += this.AddNote;
        this.noteWriter.OnAddRest += this.AddRest;
        this.noteWriter.OnAddBlockedShot += this.ShowBlockedNote;
        this.noteWriter.OnAddBlockedReload += this.ShowBlockedReload;
    }
    private void OnDisable()
    {
        this.noteWriter.OnAddNote -= this.AddNote;
        this.noteWriter.OnAddRest -= this.AddRest;
        this.noteWriter.OnAddBlockedShot -= this.ShowBlockedNote;
        this.noteWriter.OnAddBlockedReload -= this.ShowBlockedReload;
    }

    private void ClearBar()
    {
        foreach (Transform note in this.collector)
            Destroy(note.gameObject);

        this.blockedNote = Note.Sentinel;
        this.blockedRest = Rest.Sentinel;
    }

    private void ShowBlockedNote(int remainingNoteSpace, Note note)
    {
        // Skip when current and previous notes are the same.
        if (this.blockedNote == note) return;

        // New blocked note, so destroy drawn object and update note value.
        if (this.blockedNoteObject) Destroy(this.blockedNoteObject);
        this.blockedNote = note;

        // Add object.
        GameObject noteObject = Instantiate(notePrefab, this.collector);
        this.blockedNoteObject = noteObject;

        // Add sharp.
        bool sharp = IsSharpPitch(note.pitch - 1);
        if (sharp) AddSharp(noteObject, Color.red);

        // Add line.
        if(note.pitch == 1 || note.pitch == 2)
            AddLine(noteObject, note.duration, Color.red);

        // Set correct sprite and color.
        Image noteImage = noteObject.GetComponent<Image>();
        noteImage.sprite = this.noteSprites.GetByDuration(note.duration);
        noteImage.color = Color.red;

        // Set position.
        float x = GetXForPlace(16 - remainingNoteSpace);
        float y = GetYForPitch(note.pitch);
        RectTransform placement = noteObject.GetComponent<RectTransform>();
        placement.anchoredPosition = new Vector2(x, y);

        // Make it shake, and delete after shake period.
        this.StartCoroutine(this.ShakeBlockedSymbol(placement, false, x, y, 0.5f));
    }
    private void AddNote(int remainingDuration, Note note)
    {
        // Clear Bar if full.
        if(remainingDuration == 16) this.ClearBar();

        // Add object.
        GameObject noteObject = Instantiate(notePrefab, this.collector);

        // Add sharp.
        bool sharp = IsSharpPitch(note.pitch - 1);
        if (sharp) AddSharp(noteObject, Color.white);

        // Add line.
        if(note.pitch == 1 || note.pitch == 2)
            AddLine(noteObject, note.duration, Color.black);

        // Set correct sprite.
        Image noteImage = noteObject.GetComponent<Image>();
        noteImage.sprite = this.noteSprites.GetByDuration(note.duration);

        // Set position.
        float x = GetXForPlace(16 - remainingDuration);
        float y = GetYForPitch(note.pitch);
        RectTransform placement = noteObject.GetComponent<RectTransform>();
        placement.anchoredPosition = new Vector2(x, y);
    }

    private void ShowBlockedReload(int remainingDuration, Rest rest)
    {
        // Skip when current and previous rest are the same.
        if (this.blockedRest == rest) return;

        // New blocked rest, so destroy drawn object and update note value.
        if (this.blockedRestObject) Destroy(this.blockedRestObject);
        this.blockedRest = rest;

        // Add object.
        GameObject restObject = Instantiate(this.restPrefab, this.collector);
        this.blockedRestObject = restObject;

        // Set correct sprite.
        Image restImage = restObject.GetComponent<Image>();
        restImage.sprite = this.restSprites.GetByDuration(rest.duration);
        restImage.color = Color.red;

        // Set position.
        float x = GetXForPlace(16 - remainingDuration);
        float y = GetYForPitch(6);
        RectTransform placement = restObject.GetComponent<RectTransform>();
        placement.anchoredPosition = new Vector2(x, y);

        // Make it shake, and delete after shake period.
        this.StartCoroutine(this.ShakeBlockedSymbol(placement, true, x, y, 0.5f));
    }
    private void AddRest(int remainingDuration, Rest rest)
    {
        // Clear Bar if full.
        if(remainingDuration == 16) this.ClearBar();

        // Add object.
        GameObject restObject = Instantiate(this.restPrefab, this.collector);

        // Set correct sprite.
        Image restImage = restObject.GetComponent<Image>();
        restImage.sprite = this.restSprites.GetByDuration(rest.duration);

        // Set position.
        float x = GetXForPlace(16 - remainingDuration);
        float y = GetYForPitch(6);
        RectTransform placement = restObject.GetComponent<RectTransform>();
        placement.anchoredPosition = new Vector2(x, y);
    }

    private IEnumerator ShakeBlockedSymbol(RectTransform placement, bool isRest, float originalX, float y, float duration)
    {
        // Movement information
        float maxOffset = this.unitWidth / 4;
        bool isLeft = false;

        // For a certain duration, shake the note.
        float elapsedTime = 0;
        while (elapsedTime < duration)
        {
            // For if notebar was cleared.
            if (!placement) yield break;

            // Move left or right, with random offset.
            float offset = Random.Range(0, maxOffset);
            float x = isLeft ? originalX + offset : originalX - offset;
            isLeft = !isLeft;
            placement.anchoredPosition = new Vector2(x, y);

            // Update routine and time.
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        if (isRest)
        {
            // Finally destroy the note.
            Destroy(this.blockedRestObject);
            this.blockedRest = Rest.Sentinel;
        }
        else
        {
            // Finally destroy the note.
            Destroy(this.blockedNoteObject);
            this.blockedNote = Note.Sentinel;
        }
    }

    float GetXForPlace(int usedSpace)
    {
        return usedSpace * this.unitWidth;
    }

    bool IsSharpPitch(int pitch)
    {
        return pitch == 1 || pitch == 3 || pitch == 6 || pitch == 8 || pitch == 10;
    }

    void AddLine(GameObject noteObj, int duration, Color color)
    {
        Transform line = noteObj.transform.Find("LedgerLine");
        if (line == null) return;

        Image img = line.GetComponent<Image>();
        img.enabled = true;
        img.color = color;

        RectTransform rt = line.GetComponent<RectTransform>();
        Vector2 offset;

        switch (duration)
        {
            case 1:    
                offset = new Vector2(-9f, -36f);
                break;

            case 2:     
                offset = new Vector2(-12f, -36f);
                break;

            case 4:     
                offset = new Vector2(0f, -36f);
                break;

            case 8:     
                offset = new Vector2(0f, -33f);
                break;

            case 16:    
                offset = new Vector2(3f, -36f);
                break;

            default:
                offset = Vector2.zero;
                break;
        }

        rt.anchoredPosition = offset;
    }

    void AddSharp(GameObject noteObj, Color color)
    {
        GameObject sharpObj = new("Sharp");
        sharpObj.transform.SetParent(noteObj.transform, false);

        Image sharpImage = sharpObj.AddComponent<Image>();
        sharpImage.sprite = this.noteSprites.GetSharp();
        sharpImage.color = color;
        if (sharpImage.sprite == null)
        {
            Debug.LogError("Sharp sprite is null!");
        }

        RectTransform rt = sharpObj.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(30f, 30f);
        rt.pivot = new Vector2(1f, 0.5f);
        rt.anchoredPosition = new Vector2(30f, -32f);
    }

    float GetYForPitch(int pitch)
    {
        int yMultiplication = 1;
        switch (pitch - 1)
        {
            case (0):
            case (1):
                yMultiplication = 1;
                break;
            case (2):
            case (3):
                yMultiplication = 2;
                break;
            case (4):
                yMultiplication = 3;
                break;
            case (5):
            case (6):
                yMultiplication = 4;
                break;
            case (7):
            case (8):
                yMultiplication = 5;
                break;
            case (9):
            case (10):
                yMultiplication = 6;
                break;
            case (11):
                yMultiplication = 7;
                break;
            case (12):
                yMultiplication = 8;
                break;
        }
        return (yMultiplication - 1) * this.symbolSpacing;
    }
}

