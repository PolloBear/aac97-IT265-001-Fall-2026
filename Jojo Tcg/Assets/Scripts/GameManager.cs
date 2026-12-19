using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[System.Serializable]


public class PlayerState
{
    public string playerName = "Player 1";
    public int leaderId = 0; // 0 = Jotaro, 1 = Dio

    [Header("Zones")]
    public Transform handZone;
    public Transform fieldZone;
    public Transform shardZone;
    public Transform leaderZone;
    public Transform itemZone;
    public Transform standZone;

    [Header("References")]
    public PlayerDeck deck;
    public Text lifeText;
    

    // Runtime state
    [HideInInspector] public int life = 6;
    [HideInInspector] public DisplayCard leaderCard;
    [HideInInspector] public List<Transform> activeShards = new List<Transform>();
    [HideInInspector] public List<Transform> restedShards = new List<Transform>();
    [HideInInspector] public int shardsPlayedThisTurn = 0;
    [HideInInspector] public bool standAttached = false;
    [HideInInspector] public bool standUltimateUsed = false;
    [HideInInspector] public int leaderExtraAttacks = 0;

    // Armed Item state
    [HideInInspector] public DisplayCard armedItem;
    [HideInInspector] public bool armedItemIsLeaderOnly;
    [HideInInspector] public int armedItemPowerDelta;

    [HideInInspector] public DisplayCard debuffedTarget;

    [HideInInspector] public List<Card> trash = new List<Card>();

}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public PlayerState p1;
    public PlayerState p2;

    [Header("Match UI")]
    public Text turnText;
    public GameObject winPanel;
    public Text winText;

    [Header("Defense Popup UI")]
    public GameObject defensePanel;
    public Text defenseText;

    [Header("Hover Preview UI")]
    public DisplayCard previewCard;

    private bool waitingForDefense = false;
    private DisplayCard pendingAttacker;
    private DisplayCard pendingTarget;
    private int currentAttackPower;

    private int currentPlayerIndex = 0; // 0 = P1, 1 = P2
    private int turnNumber = 1;
    private bool extraTurnQueued = false;
    private bool gameOver = false;
    private DisplayCard selectedAttacker;
    private DisplayCard pendingDebuffItem;

    public Text actionLogText;
    private List<string> actionLogLines = new List<string>();

    private PlayerState Current
    {
        get
        {
            if (currentPlayerIndex == 0)
            {
                return p1;
            }
            else
            {
                return p2;
            }
        }
    }
    private PlayerState Opponent
    {
        get
        {
            if (currentPlayerIndex == 0)
            {
                return p2;
            }
            else
            {
                return p1;
            }
        }
    }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (winPanel != null) winPanel.SetActive(false);
        if (defensePanel != null) defensePanel.SetActive(false);
        if (previewCard != null) previewCard.gameObject.SetActive(false); SpawnLeader(p1, 0);
        SpawnLeader(p2, 1);
        StartCoroutine(ApplyLeaderStartAbilities());
        UpdateUI();
    }

    void SpawnLeader(PlayerState player, int ownerIndex)
    {
        GameObject obj = Instantiate(player.deck.cardPrefab, player.leaderZone);
        SnapToSlot(obj.transform, player.leaderZone);
        player.leaderCard = obj.GetComponent<DisplayCard>();
        player.leaderCard.LoadCard(player.leaderId);
        player.leaderCard.ownerIndex = ownerIndex;
    }

    public void OnCardClicked(DisplayCard cardUI)
    {
        if (gameOver || waitingForDefense) return;

        // Clicked an other players card to resolve attack
        if (cardUI.ownerIndex != currentPlayerIndex)
        {
            bool isValidTarget = (cardUI == Opponent.leaderCard || cardUI.transform.parent == Opponent.fieldZone);
            if (!isValidTarget) return;

            // If players are choosing a target for Throwing Knifes / Bullet
            if (pendingDebuffItem != null)
            {
                Current.armedItem = pendingDebuffItem;
                Current.armedItemIsLeaderOnly = false;
                Current.armedItemPowerDelta = 2000;
                Current.debuffedTarget = cardUI;

                cardUI.tempPowerBoost -= 2000;
                cardUI.powerText.text = cardUI.GetTotalPower().ToString();

                pendingDebuffItem.SetRested(true); // Turn sideways
                LogAction(pendingDebuffItem.displayCard.cardName + " debuffed " + cardUI.displayCard.cardName + " to " + cardUI.GetTotalPower() + "!");
                pendingDebuffItem = null;
                return;
            }

            if (selectedAttacker == null)
            {
                LogAction("Select one of your Units or your Leader first!");
                return;
            }

            ResolveAttack(selectedAttacker, cardUI);
            return;
        }

        //Clicked a card in hand zone to play it 
        if (cardUI.transform.parent == Current.handZone)
        {
            TryPlayCard(cardUI);
            return;
        }

        //Clicked an the item to use it
        if (cardUI.transform.parent == Current.itemZone)
        {
            ActivateItemInZone(cardUI);
            return;
        }

        //Click the attached Stand to use ultimate
        if (cardUI.transform.parent == Current.standZone)
        {
            UseStandUltimate(cardUI);
            return;
        }

        //Clicked the leader or unit on field and select an attacker
        if (cardUI.transform.parent == Current.fieldZone || cardUI.transform.parent == Current.leaderZone)
        {
            if (turnNumber == 1) { LogAction("Player 1 can't attack on Turn 1!"); return; }
            if (cardUI.hasAttackedThisTurn) { LogAction(cardUI.displayCard.cardName + " already attacked!"); return; }
            if (cardUI.GetTotalPower() <= 0) { LogAction("0 Power cards can't attack!"); return; }

            if (selectedAttacker != null) selectedAttacker.transform.localScale = Vector3.one * 0.6f;
            selectedAttacker = cardUI;
            selectedAttacker.transform.localScale = Vector3.one * 0.7f;
            LogAction("Selected Attacker: " + cardUI.displayCard.cardName);
        }
    }

    void ResolveAttack(DisplayCard attacker, DisplayCard target)
    {
        LogAction(attacker.displayCard.cardName + " (" + attacker.GetTotalPower() + ") attacks " +
                  target.displayCard.cardName + " (" + target.GetTotalPower() + ")!");

        // Checks if there is a trap on the feild to block the attack 
        foreach (Transform child in Opponent.fieldZone)
        {
            DisplayCard fieldCard = child.GetComponent<DisplayCard>();
            if (fieldCard != null && fieldCard.displayCard.cardType == CardType.Trap &&
                fieldCard.displayCard.cardName.ToLower().Contains("barrier"))
            {
                LogAction("Barrier absorbed the attack and was destroyed");
                SendToTrash(Opponent, fieldCard);
                FinishAttack(attacker, target);
                return;
            }
        }

        // Compares the power of leaders
        if (attacker.GetTotalPower() >= target.GetTotalPower())
        {
            if (target == Opponent.leaderCard)
            {
                if (Opponent.activeShards.Count > 0 && defensePanel != null)
                {
                    pendingAttacker = attacker;
                    pendingTarget = target;
                    currentAttackPower = attacker.GetTotalPower();
                    waitingForDefense = true;

                    defensePanel.SetActive(true);
                    UpdateDefenseUI();
                    return;
                }

                ApplyLeaderDamage(attacker);
            }
            else
            {
               
                LogAction("KO " + target.displayCard.cardName);
                SendToTrash(Opponent, target);
                FinishAttack(attacker, target);
            }
        }
        else
        {
            LogAction("Attack failed Not enough Power.");
            FinishAttack(attacker, target);
        }
    }

    public void OnBlockWithShardClicked()
    {
        if (!waitingForDefense || Opponent.activeShards.Count <= 0) return;

        // Sacrifice 1 active Shard to lower incoming attack by 1000
        Transform shardToSacrifice = Opponent.activeShards[0];
        Opponent.activeShards.RemoveAt(0);
        Destroy(shardToSacrifice.gameObject);

        currentAttackPower -= 1000;
        LogAction(Opponent.playerName + " sacrificed a Shard! Incoming attack dropped to " + currentAttackPower);

       
        if (currentAttackPower < pendingTarget.GetTotalPower())
        {
            LogAction("Attack successfully blocked!");
            defensePanel.SetActive(false);
            waitingForDefense = false;
            FinishAttack(pendingAttacker, pendingTarget);
            return;
        }

        if (Opponent.activeShards.Count == 0)
        {
            LogAction("No active Shards left — attack goes through!");
            defensePanel.SetActive(false);
            waitingForDefense = false;
            ApplyLeaderDamage(pendingAttacker);
            return;
        }

        UpdateDefenseUI();
    }

    // Allowing the player to click on cards to damage them
    public void OnTakeDamageClicked()
    {
        if (!waitingForDefense) return;

        defensePanel.SetActive(false);
        waitingForDefense = false;
        ApplyLeaderDamage(pendingAttacker);
    }

    void UpdateDefenseUI()
    {
        if (defenseText != null)
        {
            defenseText.text = Opponent.playerName + " — Incoming Attack: " + currentAttackPower + " vs Your Leader: " + pendingTarget.GetTotalPower() + "\nActive Shards Left: " + Opponent.activeShards.Count;
        }
    }

    void ApplyLeaderDamage(DisplayCard attacker)
    {
        Opponent.life--;
        UpdateUI();
        LogAction("Hit " + Opponent.playerName + " Life: " + Opponent.life);

        if (Opponent.life <= 0)
        {
            TriggerWin(Current.playerName);
        }

        FinishAttack(attacker, Opponent.leaderCard);
    }

    void FinishAttack(DisplayCard attacker, DisplayCard target)
    {
        // Item consumable 
        if (Current.armedItem != null)
        {
            if (Current.armedItemIsLeaderOnly && attacker == Current.leaderCard)
            {
                Current.leaderCard.tempPowerBoost -= Current.armedItemPowerDelta;
                Current.leaderCard.powerText.text = Current.leaderCard.GetTotalPower().ToString();
                SendToTrash(Current, Current.armedItem);
                Current.armedItem = null;
            }
            else if (!Current.armedItemIsLeaderOnly && target == Current.debuffedTarget)
            {
                if (Current.debuffedTarget != null)
                {
                    Current.debuffedTarget.tempPowerBoost += Current.armedItemPowerDelta;
                    Current.debuffedTarget.powerText.text = Current.debuffedTarget.GetTotalPower().ToString();
                    Current.debuffedTarget = null;
                }
                SendToTrash(Current, Current.armedItem);
                Current.armedItem = null;
            }
        }

        // Dolphines & Vampire Bat die after attacking
        string unitName = attacker.displayCard.cardName.ToLower();
        if (unitName.Contains("dolphine") || unitName.Contains("bat"))
        {
            LogAction(attacker.displayCard.cardName + " died after attacking!");
            SendToTrash(Current, attacker);
        }
        else
        {
            // Reset scale & rest attacker
            attacker.transform.localScale = Vector3.one * 0.6f;
            if (attacker == Current.leaderCard && Current.leaderExtraAttacks > 0)
            {
                Current.leaderExtraAttacks--;
                LogAction("Silver hourse! Leader stays upright for another attack!");
            }
            else
            {
                attacker.SetRested(true);
            }
        }

        selectedAttacker = null;
        pendingAttacker = null;
        pendingTarget = null;
    }
    void TryPlayCard(DisplayCard cardUI)
    {
        Card card = cardUI.displayCard;

        // Arrow Shard
        if (card.cardType == CardType.ArrowShard)
        {
            if (Current.activeShards.Count + Current.restedShards.Count >= 6) return;
            if (Current.shardsPlayedThisTurn >= 2) return;

            cardUI.transform.SetParent(Current.shardZone, false);
            Current.activeShards.Add(cardUI.transform);
            Current.shardsPlayedThisTurn++;
            return;
        }

        // Stand
        if (card.cardType == CardType.Stand)
        {
            if (Current.standAttached) return;
            if (Current.activeShards.Count + Current.restedShards.Count < 6) return;

            SnapToSlot(cardUI.transform, Current.standZone);
            Current.standAttached = true;
            return;
        }

        // Limit of 6 cards on the feild 
        if ((card.cardType == CardType.Unit || card.cardType == CardType.Trap) && Current.fieldZone.childCount >= 6)
        {
            LogAction("Field is full! Max 6 cards.");
            return;
        }

        // Check Shard Cost
        if (Current.activeShards.Count < card.cost)
        {
            LogAction("Not enough active Shards!");
            return;
        }

        RestShards(Current, card.cost);

        if (card.cardType == CardType.Item)
        {
            if (card.id == 20 || card.id == 25)
            {
                TriggerInstantItem(card);
                SendToTrash(Current, cardUI);
            }
            else
            {
                foreach (Transform oldItem in Current.itemZone) Destroy(oldItem.gameObject);
                SnapToSlot(cardUI.transform, Current.itemZone);
            }
        }
        else
        {
            cardUI.transform.SetParent(Current.fieldZone, false);
            if (card.cardType == CardType.Trap)
            {
                cardUI.SetFaceDown(true);
            }
        }

        if (card.cardType == CardType.Unit)
        {
            TriggerUnitOnPlay(card);
        }
    }

    public void AwakenStandFromDeck()
    {
        if (gameOver || Current.standAttached) return;
        if (Current.activeShards.Count + Current.restedShards.Count < 6)
        {
            LogAction("Need 6 Shards to Awaken a Stand!");
            return;
        }

        for (int i = 0; i < Current.deck.deck.Count; i++)
        {
            if (Current.deck.deck[i].cardType == CardType.Stand)
            {
                Card found = Current.deck.deck[i];
                Current.deck.deck.RemoveAt(i);

                GameObject standObj = Instantiate(Current.deck.cardPrefab, Current.standZone);
                SnapToSlot(standObj.transform, Current.standZone);
                DisplayCard disp = standObj.GetComponent<DisplayCard>();
                disp.LoadCard(found.id);
                disp.ownerIndex = currentPlayerIndex;

                Current.standAttached = true;
                LogAction(Current.playerName + " Awakened: " + found.cardName);
                return;
            }
        }
    }

    void UseStandUltimate(DisplayCard standUI)
    {
        if (Current.standUltimateUsed) return;
        int id = standUI.displayCard.id;

        if (id == 3 || id == 5) // Star Platinum / The World
        {
            extraTurnQueued = true;
            LogAction("STOP TIME ! " + Current.playerName + " will take an extra turn!");
        }
        else if (id == 6) // Silver Chariot
        {
            Current.leaderExtraAttacks = 1;
            LogAction("SILVER HOURSE! Leader can attack twice this turn!");
        }
        else if (id == 4) // Crazy Diamond
        {
            Current.life++;
            UpdateUI();
            LogAction("CRAZY GEM! +1 Life!");
        }

        Current.standUltimateUsed = true;
        standUI.SetRested(true);
    }

    void TriggerInstantItem(Card item)
    {
        if (item.id == 20) // Steam Roller: Clear BOTH fields
        {
            foreach (Transform c in p1.fieldZone) Destroy(c.gameObject);
            foreach (Transform c in p2.fieldZone) Destroy(c.gameObject);
            LogAction("Road Roller clears both fields!");
        }
        else if (item.id == 25) // Dig: Top 5 for up to 2 Shards
        {
            int found = 0;
            int check = Mathf.Min(5, Current.deck.deck.Count);
            for (int i = 0; i < check && found < 2; i++)
            {
                if (Current.deck.deck[i].cardType == CardType.ArrowShard)
                {
                    Card shard = Current.deck.deck[i];
                    Current.deck.deck.RemoveAt(i);
                    i--; check--;

                    GameObject obj = Instantiate(Current.deck.cardPrefab, Current.handZone);
                    DisplayCard disp = obj.GetComponent<DisplayCard>();
                    disp.LoadCard(shard.id);
                    disp.ownerIndex = currentPlayerIndex;
                    found++;
                }
            }
        }
    }

    void ActivateItemInZone(DisplayCard itemUI)
    {
        if (itemUI.hasAttackedThisTurn) return;
        int id = itemUI.displayCard.id;

        if (id == 18) // The Mask 
        {
            Current.armedItem = itemUI;
            Current.armedItemIsLeaderOnly = true;
            Current.armedItemPowerDelta = 2000;
            Current.leaderCard.tempPowerBoost += 2000;
            Current.leaderCard.powerText.text = Current.leaderCard.GetTotalPower().ToString();
            itemUI.SetRested(true);
        }
        else if (id == 19 || id == 22) // Throwing Knifes  and bullet 
        {
            pendingDebuffItem = itemUI;
            LogAction("Select an enemy Leader or Unit to debuff by -2000!");
        }
    }

    void RestShards(PlayerState player, int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            Transform shard = player.activeShards[0];
            player.activeShards.RemoveAt(0);
            player.restedShards.Add(shard);
            shard.localEulerAngles = new Vector3(0, 0, -90f);
        }
    }

    public void EndTurn()
    {

        if (gameOver || waitingForDefense) return;

        ResetUnusedArmedItem(Current);
        pendingDebuffItem = null;

        if (selectedAttacker != null)
        {
            selectedAttacker.transform.localScale = Vector3.one * 0.6f;
            selectedAttacker = null;
            pendingDebuffItem = null;
        }

        // Swap active player unless Time Stop was activated
        if (extraTurnQueued)
        {
            extraTurnQueued = false;
            LogAction("TIME STOP! " + Current.playerName + " takes another turn!");
        }
        else
        {
            if (currentPlayerIndex == 0)
            {
                currentPlayerIndex = 1;
            }
            else
            {
                currentPlayerIndex = 0;
            }
        }

        turnNumber++;
        Current.shardsPlayedThisTurn = 0;

        // Untap new active player's Shards, Leader, and Units
        foreach (Transform shard in Current.restedShards)
        {
            shard.localEulerAngles = Vector3.zero;
            Current.activeShards.Add(shard);
        }
        Current.restedShards.Clear();

        if (Current.leaderCard != null) Current.leaderCard.SetRested(false);
        foreach (Transform child in Current.fieldZone)
        {
            DisplayCard unit = child.GetComponent<DisplayCard>();
            if (unit != null) unit.SetRested(false);
        }

        Current.deck.DrawCard();
        UpdateUI();
    }

    void SnapToSlot(Transform cardTransform, Transform slot)
    {
        cardTransform.SetParent(slot, false);
        cardTransform.localPosition = Vector3.zero;
        cardTransform.localEulerAngles = Vector3.zero;
    }

    void UpdateUI()
    {
        if (p1.lifeText != null) p1.lifeText.text = "P1 Life: " + p1.life;
        if (p2.lifeText != null) p2.lifeText.text = "P2 Life: " + p2.life;
        if (turnText != null) turnText.text = Current.playerName + "'s Turn (Turn " + turnNumber + ")";
    }

    void TriggerWin(string winnerName)
    {
        gameOver = true;
        if (winPanel != null) winPanel.SetActive(true);
        if (winText != null) winText.text = winnerName + " WINS!";
        LogAction(winnerName + " WINS!");
    }

    void ResetUnusedArmedItem(PlayerState player)
    {
        if (player.armedItem == null) return;

        if (player.armedItemIsLeaderOnly)
        {
            player.leaderCard.tempPowerBoost -= player.armedItemPowerDelta;
            player.leaderCard.powerText.text = player.leaderCard.GetTotalPower().ToString();
        }
        else if (player.debuffedTarget != null)
        {
            player.debuffedTarget.tempPowerBoost += player.armedItemPowerDelta;
            player.debuffedTarget.powerText.text = player.debuffedTarget.GetTotalPower().ToString();
            player.debuffedTarget = null;
        }

        // Untap the item so it's ready to use on their next turn
        player.armedItem.SetRested(false);
        player.armedItem = null;
    }

    public void ShowCardPreview(DisplayCard cardUI)
    {
        if (previewCard == null || cardUI == null) return;

        previewCard.gameObject.SetActive(true);

        if (cardUI.isFaceDown && cardUI.ownerIndex != currentPlayerIndex)
        {
            previewCard.SetFaceDown(true);
            return;
        }

        previewCard.SetFaceDown(false);
        previewCard.LoadCard(cardUI.displayId);

        
        if (cardUI.displayCard.power > 0)
        {
            previewCard.powerText.text = cardUI.GetTotalPower().ToString();
        }
    }

    public void HideCardPreview()
    {
        if (previewCard != null) previewCard.gameObject.SetActive(false);
    }

    void SendToTrash(PlayerState owner, DisplayCard cardUI)
    {
        if (cardUI == null) return;
        owner.trash.Add(cardUI.displayCard);
        Destroy(cardUI.gameObject);
    }

    void TriggerUnitOnPlay(Card card)
    {
        string name = card.cardName.ToLower();

        // Grave digger: it just grabs the most recent card from your trash back to your hand
        if (name.Contains("grave"))
        {
            if (Current.trash.Count == 0)
            {
                LogAction("Grave digger: Your Trash is empty!");
                return;
            }

            int lastIndex = Current.trash.Count - 1;
            Card recovered = Current.trash[lastIndex];
            Current.trash.RemoveAt(lastIndex);

            SpawnCardToHand(recovered);
            LogAction("Grave digger grabbed " + recovered.cardName + " from the Trash");
        }
        // Treasure hunting: Look at top 5, take up to 2 Arrow Shards, put rest on bottom
        else if (name.Contains("treasure"))
        {
            SearchTopDeck(5, CardType.ArrowShard, 2, "Treasure hunting");
        }
        // Serch goonie: Look at top 5, take 1 Item, put rest on bottom
        else if (name.Contains("goonie") || name.Contains("serch"))
        {
            SearchTopDeck(5, CardType.Item, 1, "Serch Goonie");
        }
    }

    void SearchTopDeck(int lookAmount, CardType targetType, int maxTake, string sourceName)
    {
        List<Card> deck = Current.deck.deck;
        int checkCount = Mathf.Min(lookAmount, deck.Count);
        List<Card> putOnBottom = new List<Card>();
        int taken = 0;

        for (int i = 0; i < checkCount; i++)
        {
            Card topCard = deck[0];
            deck.RemoveAt(0);

            if (topCard.cardType == targetType && taken < maxTake)
            {
                SpawnCardToHand(topCard);
                taken++;
            }
            else
            {
                putOnBottom.Add(topCard);
            }
        }

        // Place the rest at the bottom of the deck
        deck.AddRange(putOnBottom);
        LogAction(sourceName + " found " + taken + " " + targetType + "(s) from the top " + checkCount + "!");
    }

    void SpawnCardToHand(Card card)
    {
        GameObject obj = Instantiate(Current.deck.cardPrefab, Current.handZone);
        DisplayCard disp = obj.GetComponent<DisplayCard>();
        disp.LoadCard(card.id);
        disp.ownerIndex = currentPlayerIndex;
    }

    void LogAction(string message)
    {
        Debug.Log(message);

        if (actionLogText == null) return;

        actionLogLines.Add(message);
        if (actionLogLines.Count > 3)
        {
            actionLogLines.RemoveAt(0);
        }

        actionLogText.text = "";
        foreach (string line in actionLogLines)
        {
            actionLogText.text += line + "\n";
        }
    }
    IEnumerator ApplyLeaderStartAbilities()
    {
        yield return null;

        TriggerLeaderStartAbility(p1, 0);
        TriggerLeaderStartAbility(p2, 1);
    }

    void TriggerLeaderStartAbility(PlayerState player, int ownerIndex)
    {
        if (player.leaderId == 0) 
        {
            for (int i = 0; i < player.deck.deck.Count; i++)
            {
                if (player.deck.deck[i].cardType == CardType.ArrowShard)
                {
                    Card shard = player.deck.deck[i];
                    player.deck.deck.RemoveAt(i);

                    GameObject obj = Instantiate(player.deck.cardPrefab, player.shardZone);
                    DisplayCard disp = obj.GetComponent<DisplayCard>();
                    disp.LoadCard(shard.id);
                    disp.ownerIndex = ownerIndex;

                    player.activeShards.Add(obj.transform);
                    LogAction(player.playerName + " (Jotaro) starts with 1 Arrow Shard in play!");
                    return;
                }
            }
        }
        else if (player.leaderId == 1) 
        {
            player.deck.DrawCard();
            LogAction(player.playerName + " (Dio) draws 1 extra card!");
        }
    }
}
