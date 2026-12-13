using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using DG.Tweening;

public class CardDeck : MonoBehaviour
{
    public CardManager cardManager;
    public CardLayoutManager cardLayoutManager;
    public Vector3 deckPosition;

    private List<CardDataSO> drawDeck = new();
    private List<CardDataSO> discardDeck = new();
    private List<Card> handCardObjectList = new();


    private void Start()
    {
        //for test
        InitializeDeck();

        DrawCard(3);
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
        ShuffleDeck();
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
            CardDataSO currentCardData = drawDeck[0];
            drawDeck.RemoveAt(0);
            if (drawDeck.Count == 0)
            {
                foreach (var cardData in discardDeck)
                {
                    drawDeck.Add(cardData);
                }
                ShuffleDeck();
            }

            // TODO: Update UI numbers

            // Instantiate the card object using cardManager and add it to handCardObjectList
            var card = cardManager.GetCardObject().GetComponent<Card>();
            // Initialize
            card.Init(currentCardData);
            card.transform.position = deckPosition;

            handCardObjectList.Add(card);
            var delay = 0.2f;
            SetCardLayout(delay);
        }
    }

    private void SetCardLayout(float delay)
    {
        for (int i = 0; i < handCardObjectList.Count; i++)
        {
            Card currentCard = handCardObjectList[i];

            CardTransform cardTransform = cardLayoutManager.GetCardTransform(i, handCardObjectList.Count);

            // currentCard.transform.SetPositionAndRotation(cardTransform.pos, cardTransform.rotation);

            currentCard.isAnimating = true;

            currentCard.transform.DOScale(Vector3.one, 0.2f).SetDelay(delay).onComplete = () =>
            {
                currentCard.transform.DOMove(cardTransform.pos, 0.5f).onComplete = () => currentCard.isAnimating = false;
                currentCard.transform.DORotateQuaternion(cardTransform.rotation, 0.5f);
            };

            //set card sorting order
            currentCard.GetComponent<SortingGroup>().sortingOrder = i;
            currentCard.UpdatePositionRotation(cardTransform.pos, cardTransform.rotation);
        }
    }

    /// <summary>
    /// Shuffle logic
    /// </summary>
    private void ShuffleDeck()
    {
        discardDeck.Clear();
        // TODO: Update UI

        for (int i = 0; i < drawDeck.Count; i++)
        {
            CardDataSO temp = drawDeck[i];
            int randomIndex = Random.Range(i, drawDeck.Count);
            drawDeck[i] = drawDeck[randomIndex];
            drawDeck[randomIndex] = temp;
        }
    }

    /// <summary>
    /// Discard logic, event method
    /// </summary>
    /// <param name="card">The card to discard</param>
    public void DiscardCard(object obj)
    {
        Card card = obj as Card;
        discardDeck.Add(card.cardData);
        handCardObjectList.Remove(card);

        cardManager.DiscardCard(card.gameObject);

        SetCardLayout(0);
    }
}
