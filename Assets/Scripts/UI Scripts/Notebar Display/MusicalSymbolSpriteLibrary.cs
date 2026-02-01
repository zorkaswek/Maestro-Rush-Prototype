using UnityEngine;

public class MusicalSymbolSpriteLibrary : MonoBehaviour
{
    public Sprite full;
    public Sprite half;
    public Sprite quarter;
    public Sprite eighth;
    public Sprite sixteenth;
    public Sprite sharp;

    public Sprite GetByDuration(int duration)
    {
        return duration switch
        {
            16 => full,
            8 => half,
            4 => quarter,
            2 => eighth,
            1 => sixteenth,
            _ => null
        };
    }
    public Sprite GetSharp()
    {
        return sharp;
    }
}
