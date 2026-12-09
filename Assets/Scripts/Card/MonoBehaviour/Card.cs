using TMPro;
using UnityEngine;

public class Card : MonoBehaviour
{
    [Header("Components")]
    public SpriteRenderer cardSprite;
    public TextMeshPro costText, descriptionText, typeText, cardName;


    public CardDataSO cardData;

    private void Start()
    {
        Init(cardData);
    }

    public void Init(CardDataSO data)
    {
        this.cardData = data;
        cardSprite.sprite = data.cardImage;
        costText.text = data.cost.ToString();
        descriptionText.text = data.description;
        typeText.text = data.cardType switch
        {
            CardType.Attack => "攻击 Attack",
            CardType.Skill => "技能 Skill",
            CardType.Ability => "能力 Ability",
            _ => throw new System.NotImplementedException()
        };
        cardName.text = data.cardName;
    }
}
