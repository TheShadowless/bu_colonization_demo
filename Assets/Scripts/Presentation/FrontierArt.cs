using UnityEngine;
using TMPro;

[CreateAssetMenu(menuName = "Frontier & Crown/Presentation Artwork")]
public class FrontierArt : ScriptableObject
{
    public TMP_FontAsset font;
    public Sprite harbor;
    public Sprite caravel;
    public Sprite[] portraits = new Sprite[7];
    public Sprite[] storyImages = new Sprite[7];
    public Sprite[] buildings = new Sprite[16];
}

