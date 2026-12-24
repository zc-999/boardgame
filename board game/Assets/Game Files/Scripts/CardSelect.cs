using System.Collections.Generic;
using UnityEngine;
public class CardSelect : MonoBehaviour
{

    int orignalLayer;
    SpriteRenderer sp;
    public List<Transform> cardHolders;
    public List<Transform> cardBase;
    public Sprite meleeBase;
    public Sprite longRangeBase;
    public Sprite wizardBase;
    public CardsUpDown cardAnim;

    void Start()
    {
        sp = GetComponent<SpriteRenderer>();
        orignalLayer = sp.sortingOrder;
    }

    void OnMouseEnter()
    {
        sp.sortingOrder = 10;
    }

    void OnMouseExit()
    {
        sp.sortingOrder = orignalLayer;
    }

    void OnMouseDown()
    {
        try
        {
            cardHolders.RemoveAll(i => i.GetComponent<SpriteRenderer>().sprite != null);
            int holder = Random.Range(0,cardHolders.Count);
            cardHolders[holder].GetComponent<SpriteRenderer>().sprite = sp.sprite;
            cardHolders[holder].GetComponent<SpriteRenderer>().color = sp.color;
            cardHolders[holder].gameObject.name = gameObject.name;
            cardHolders[holder].GetComponent<PlacedCards>().Naming();
            cardAnim.cardPlaced++;
            gameObject.SetActive(false);
        }
        catch{}
        if(gameObject.name == "melee1" || gameObject.name == "melee2" || gameObject.name == "melee3" || gameObject.name == "melee4")
        {
            for (int i = 0; i < cardBase.Count; i++)
            {
                if(cardBase[i].GetComponent<SpriteRenderer>().sprite == null)
                {
                    cardBase[i].GetComponent<SpriteRenderer>().sprite = meleeBase;
                    cardBase[i].transform.GetChild(0).gameObject.SetActive(true);
                    break;
                }
            }
        }
        if(gameObject.name == "longRange1" || gameObject.name == "longRange2" || gameObject.name == "longRange3" || gameObject.name == "longRange4")
        {
            for (int i = 0; i < cardBase.Count; i++)
            {
                if(cardBase[i].GetComponent<SpriteRenderer>().sprite == null)
                {
                    cardBase[i].GetComponent<SpriteRenderer>().sprite = longRangeBase;
                    cardBase[i].transform.GetChild(0).gameObject.SetActive(true);
                    break;
                }
            }
        }
        if(gameObject.name == "wizard1" || gameObject.name == "wizard2" || gameObject.name == "wizard3" || gameObject.name == "wizard4")
        {
            for (int i = 0; i < cardBase.Count; i++)
            {
                if(cardBase[i].GetComponent<SpriteRenderer>().sprite == null)
                {
                    cardBase[i].GetComponent<SpriteRenderer>().sprite = wizardBase;
                    cardBase[i].transform.GetChild(0).gameObject.SetActive(true);
                    break;
                }
            }
        }
    }
}
