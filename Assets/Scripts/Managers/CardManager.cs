using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class CardManager : MonoBehaviour
{
    public PoolTool poolTool;
    public List<CardDataSO> cardDataList; // all the cards in the game

    [Header("Card Library")]
    public CardLibrarySO newGameCardLibrary;
    public CardLibrarySO currentCardLibrary;

    private void Awake()
    {
        InitializeCardDataList();

        foreach (var item in newGameCardLibrary.cardLibraryList)
        {
            currentCardLibrary.cardLibraryList.Add(item);
        }
    }


    #region Get Project cards
    /// <summary>
    /// Initializes the card data list by loading all CardDataSO assets from the Addressables system.
    /// </summary>
    private void InitializeCardDataList()
    {
        Addressables.LoadAssetsAsync<CardDataSO>("CardData", null).Completed += OnDataLoaded;
    }
    
    /// <summary>
    /// Callback method
    /// </summary>
    /// <param name="handle"></param>
    private void OnDataLoaded(AsyncOperationHandle<IList<CardDataSO>> handle)
    {
        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            cardDataList = new List<CardDataSO>(handle.Result);
        }else
        {
            Debug.LogError("No CardData Found!");
        }
    }
    #endregion


    public GameObject GetCardObject()
    {
        return poolTool.GetObjectFromPool();
    }

    public void DiscardCard(GameObject cardObject)
    {
        poolTool.ReturnObjectToPool(cardObject);
    }
}
