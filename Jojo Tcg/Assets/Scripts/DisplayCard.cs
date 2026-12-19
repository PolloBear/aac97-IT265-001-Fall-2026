using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DisplayCard : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Card displayCard;
    public int displayId;

    public Text nameText;
    public Text costText;
    public Text powerText;
    public Text descriptionText;
    public Image cardBackground;

    public int ownerIndex = 0;// Set to 0 for P1, 1 for P2

    public GameObject faceDownOverlay;

    public int tempPowerBoost = 0;

    public bool isEnemy = false;
    public bool isFaceDown = false;
    public bool hasAttackedThisTurn = false;

    void Awake()
    {
        Button btn = GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.AddListener(OnCardClicked);
        }
    }

    public void LoadCard(int idToLoad)
    {
        displayId = idToLoad;

        if (idToLoad < 0 || idToLoad >= CardDatabase.cardlist.Count)
        {
            Debug.LogError("Card ID out of range: " + idToLoad);
            return;
        }

        displayCard = CardDatabase.cardlist[idToLoad];

        nameText.text = displayCard.cardName;
        costText.text = displayCard.cost.ToString();
        powerText.text = displayCard.power.ToString();
        descriptionText.text = displayCard.cardDescription;

        powerText.gameObject.SetActive(displayCard.power > 0);
        costText.gameObject.SetActive(displayCard.cardType != CardType.Leader && displayCard.cardType != CardType.ArrowShard);

        if (cardBackground != null)
        {
            switch (displayCard.cardType)
            {
                case CardType.Leader: cardBackground.color = new Color(0.85f, 0.7f, 0.2f); break;
                case CardType.ArrowShard: cardBackground.color = new Color(0.2f, 0.7f, 0.8f); break;
                case CardType.Stand: cardBackground.color = new Color(0.6f, 0.3f, 0.85f); break;
                case CardType.Unit: cardBackground.color = new Color(0.3f, 0.55f, 0.9f); break;
                case CardType.Item: cardBackground.color = new Color(0.3f, 0.75f, 0.4f); break;
                case CardType.Trap: cardBackground.color = new Color(0.85f, 0.25f, 0.3f); break;
            }
        }
    }

    void OnCardClicked()
    {
        GameManager.Instance.OnCardClicked(this);
    }

    public void SetRested(bool rested)
    {
        hasAttackedThisTurn = rested;

        if (rested)
        {
            transform.localRotation = Quaternion.Euler(0, 0, -90f);
        }
        else
        {
            transform.localRotation = Quaternion.identity;
        }
    }

    public int GetTotalPower()
    {
        return displayCard.power + tempPowerBoost;
    }

    public void SetFaceDown(bool faceDown)
    {
        isFaceDown = faceDown;
        if (faceDownOverlay != null)
        {
            faceDownOverlay.SetActive(faceDown);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ShowCardPreview(this);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.HideCardPreview();
        }
    }
}
