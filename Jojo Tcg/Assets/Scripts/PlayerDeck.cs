using System.Collections.Generic;
using UnityEngine;

public class PlayerDeck : MonoBehaviour
{
    public List<Card> deck = new List<Card>();

    [Header("UI References")]
    public GameObject cardPrefab;   
    public Transform handZone;      

    public int ownerIndex = 0;// Set to 0 for P1, 1 for P2
    public int[] standIds = new int[] { 3, 6 }; // P1: Star Platinum (3) & Silver Chariot (6).
    void Start()
    {
        BuildDeck();
        ShuffleDeck();
        DrawStartingHand(5);
    }

    void BuildDeck()
    {
        deck.Clear();

        //Add 12 Arrow Shards 
        for (int i = 0; i < 12; i++)
        {
            deck.Add(CardDatabase.cardlist[2]);
        }

        foreach (int standId in standIds)
        {
            deck.Add(CardDatabase.cardlist[standId]);
        }

        // Fill the remaining 26 slots with Units, Items, and Traps 
        for (int i = 0; i < 26; i++)
        {
            int randomId = Random.Range(7, CardDatabase.cardlist.Count);
            deck.Add(CardDatabase.cardlist[randomId]);
        }
    }

    void ShuffleDeck()
    {
        for (int i = 0; i < deck.Count; i++)
        {
            Card temp = deck[i];
            int randomIndex = Random.Range(i, deck.Count);
            deck[i] = deck[randomIndex];
            deck[randomIndex] = temp;
        }
    }

    void DrawStartingHand(int count)
    {
        for (int i = 0; i < count; i++)
        {
            DrawCard();
        }
    }

    public void DrawCard()
    {
        if (deck.Count == 0)
        {
            Debug.Log("Deck is empty!");
            return;
        }

        // Grab the top card and remove it from the deck
        Card drawnCard = deck[0];
        deck.RemoveAt(0);

        // Spawn the Card Prefab inside the Hand Zone
        GameObject newCardObj = Instantiate(cardPrefab, handZone);
        DisplayCard display = newCardObj.GetComponent<DisplayCard>();
        display.LoadCard(drawnCard.id);
        display.ownerIndex = ownerIndex;
    }
}