using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CardDataSO", menuName = "Card/CardDataSO")]
public class CardDataSO : ScriptableObject
{
    public string cardName;
    public Sprite cardImage;
    public int cost;
    public CardType cardType;
    [TextArea]
    public string description;

    //TODO: Actual implementation for card effects and behavior
    public List<Effect> effects;
}
