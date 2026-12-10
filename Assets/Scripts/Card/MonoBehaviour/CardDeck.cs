using System.Collections.Generic;
using UnityEngine;

public class CardDeck : MonoBehaviour
{
    public CardManager cardManager;

    private List<CardDataSO> drawDeck = new();
    private List<CardDataSO> discardDeck = new();
    private List<Card> handCardObjectList = new();


    private void Start()
    {
        //for test
        InitializeDeck();
    }

    public void InitializeDeck()
    {
        drawDeck.Clear();
        discardDeck.Clear();
        handCardObjectList.Clear();

        foreach (var entry in cardManager.currentCardLibrary.cardLibraryList)
        {
            for (int i = 0; i < entry.amount; i++)
            {
                drawDeck.Add(entry.cardData);
            }
        }
        // TODO: Shuffle the drawDeck, number of drawDeck and discardDeck
    }

    [ContextMenu("Test Draw Card")]
    public void TestDrawCard()
    {
        DrawCard(1);
    }

    private void DrawCard(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            if (drawDeck.Count == 0)
            {
                // TODO: Shuffle the drawDeck
            }
            if (drawDeck.Count > 0)
            {
                CardDataSO currentCardData = drawDeck[0];
                drawDeck.RemoveAt(0);
                // Instantiate the card object using cardManager and add it to handCardObjectList
                var card = cardManager.GetCardObject().GetComponent<Card>();
                card.Init(currentCardData);
                handCardObjectList.Add(card);
            }
        }
    }
}
