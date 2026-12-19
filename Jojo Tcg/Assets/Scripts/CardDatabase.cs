using System.Collections.Generic;
using UnityEngine;

public class CardDatabase : MonoBehaviour
{

    public static List<Card> cardlist = new List<Card>();

    private void Awake()
    {
        cardlist.Clear();

        // Format: (id, name, type, cost, power, life, description)
        //Leaders
        cardlist.Add(new Card(0, "Jotaro Kujo", CardType.Leader, 0, 5000, 6, "Leader: Start the game with a one shared in play."));
        cardlist.Add(new Card(1, "Dio Brando", CardType.Leader, 0, 5000, 6, "Leader: Draw an extra card on your first ever turn."));

        //Arrow Shards/mana
        cardlist.Add(new Card(2, "Arrow Shard", CardType.ArrowShard, 0, 0, 0, "Mana: Tap to generate 1 Stand Energy."));

        //Stands
        cardlist.Add(new Card(3, "Star Purple", CardType.Stand, 6, 0, 0, "Stop time: take another turn."));
        cardlist.Add(new Card(4, "Crazy Gem", CardType.Stand, 6, 0, 0, "Recover: Trash two cards gain a life."));
        cardlist.Add(new Card(5, "The earth", CardType.Stand, 6, 0, 0, "Stop time: take another turn.."));
        cardlist.Add(new Card(6, "Silver Hourse", CardType.Stand, 6, 0, 0, "Six Speed: Evade a trap no matter the condition."));

        //Units 
        cardlist.Add(new Card(7, "Serch Goonie", CardType.Unit, 1, 0, 0, "Look at the top 5 Cards and find an Item card place the rest at the bottom"));
        cardlist.Add(new Card(8, "Grave digger", CardType.Unit, 1, 0, 0, "Grab a card from the trash"));
        cardlist.Add(new Card(9, "Treasure hunting", CardType.Unit, 1, 0, 0, "look at the top 5 take two shards place the rest at the bottom"));
        cardlist.Add(new Card(10, "Trash Finding", CardType.Unit, 1, 0, 0, "Grab a card from the trash"));
        cardlist.Add(new Card(11, "Searching ", CardType.Unit, 1, 0, 0, "Look at the top 5 Cards and find an Item card place the rest at the bottom"));

        
        cardlist.Add(new Card(12, "Vamprie Bat", CardType.Unit, 2, 5000, 0, "Die's after it attacks"));
        cardlist.Add(new Card(13, "Dolphines", CardType.Unit, 2, 5000, 0, "Die's after it attacks"));

        cardlist.Add(new Card(14, "Vamprie Goonies", CardType.Unit, 4, 5000, 0, " "));
        cardlist.Add(new Card(15, "The HAND", CardType.Unit, 4, 6000, 0, "Flip a coin to see if attack hit's"));
        
        cardlist.Add(new Card(16, "Iggy", CardType.Unit, 6, 6000, 0, " "));
        cardlist.Add(new Card(17, "Vamprie Hourse", CardType.Unit, 6, 6000, 0, " "));
        



        //Items
        cardlist.Add(new Card(18, "The Mask", CardType.Item, 4, 0, 0, " Boost damage to leader by 2000 "));
        cardlist.Add(new Card(19, "Throwing Knifes", CardType.Item, 1, 2000, 0, " Trow at units or leader to lower power for that attack "));
        cardlist.Add(new Card(20, "Steam Roller", CardType.Item, 6, 0, 0, "Clear the whole board"));
        cardlist.Add(new Card(21, "Quick Thinking ", CardType.Item, 3, 0, 0, " Place next to leader activates when Six Speed activates which allows the unit to take the blow"));
        cardlist.Add(new Card(22, "Bullet", CardType.Item, 1, 2000, 0, " If star platnum is in play it does 1000 more dmg"));
        cardlist.Add(new Card(23, "The fits hard", CardType.Item, 4, 0, 0, " Gain 1k health for one attack this turn"));
        cardlist.Add(new Card(24, "Call in reforcements", CardType.Item, 6, 0, 0, " Bring a unit from trash and play it and set a trap from the trash"));
        cardlist.Add(new Card(25, "Dig", CardType.Item, 1, 0, 0, " Look at the top 5 take two shards place the rest at the bottom "));




        //Traps
        cardlist.Add(new Card(26, " Magnet ", CardType.Trap, 3, 0, 0, "Place face down activate when time stop happens stop the ability from going through"));
        cardlist.Add(new Card(27, " Barrier ", CardType.Trap, 2, 0, 0, "When a attack is coming this takes the hit "));
        cardlist.Add(new Card(28, " Threaten", CardType.Trap, 3, 0, 0, "Place face down activate when recover happens you recover health too"));
       



    }

}
