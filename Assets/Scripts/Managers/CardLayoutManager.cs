using System.Collections.Generic;
using UnityEngine;

public class CardLayoutManager : MonoBehaviour
{
    public bool isHorizontal;
    public float maxWidth = 7f;
    public float cardSpacing = 2f;
    public Vector3 centerPoint;

    [SerializeField]private List<Vector3> cardPositions = new();
    private List<Quaternion> cardRotations = new();


    public CardTransform GetCardTransform(int index, int totalCards)
    {
        CalculatePositions(totalCards, isHorizontal);
        return new CardTransform(cardPositions[index], cardRotations[index]);
    }


    private void CalculatePositions(int numberOfCards, bool horizontal)
    {
        cardPositions.Clear();
        cardRotations.Clear();
        if (horizontal)
        {
            float currentWidth = cardSpacing * (numberOfCards - 1);
            float totalWidth = Mathf.Min(currentWidth, maxWidth);

            float currentSpacing = totalWidth > 0 ? totalWidth / (numberOfCards - 1) : 0f;
            

            for (int i = 0; i < numberOfCards; i++)
            {
                float xPosition = 0 - totalWidth / 2 + i * currentSpacing;

                var pos = new Vector3(xPosition, centerPoint.y, 0);
                var rotation = Quaternion.identity;
                cardPositions.Add(pos);
                cardRotations.Add(rotation);
            }
        }
        else
        {
            //TODO
        }
    }
}
