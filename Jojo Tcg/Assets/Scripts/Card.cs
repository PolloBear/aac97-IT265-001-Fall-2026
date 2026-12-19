using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]



public enum CardType
{
    Leader,
    ArrowShard,
    Stand,
    Unit,
    Item,
    Trap
}

public class Card
{

    public int id;
    public string cardName;
    public CardType cardType;
    public int cost;
    public int power;
    public int life;
    public string cardDescription;


    public Card()
    {


    }

    public Card(int id, string cardName, CardType cardType, int cost, int power, int life, string cardDescription)
    {
        this.id = id;
        this.cardName = cardName;
        this.cardType = cardType;
        this.cost = cost;
        this.power = power;
        this.life = life;
        this.cardDescription = cardDescription;
    } 
}
