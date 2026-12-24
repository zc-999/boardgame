using System.Collections.Generic;
using UnityEngine;

public class GameControl : MonoBehaviour
{

    public List<Transform> cards;
    public List<string> cardName = new List<string>{"melee1", "melee2", "melee3", "melee4", "longRange1", "longRange2", "longRange3", "longRange4", "wizard1", "wizard2", "wizard3", "wizard4"};
    public bool cardNotShow;
    public List<string> Weapons;
    public int playerHeal;
    public int baseHeal;
    public int levelUp;
    public GameObject weaponTab;
    PlacedCards lastPlacedCard;

    void Start()
    {
        for (int i = 0; i < cards.Count; i++)
        {
            cards[i].gameObject.name = cardName[UnityEngine.Random.Range(0, cardName.Count)];
            if(i < 4)
            {
                cards[i].gameObject.SetActive(true);
            }
        }
    }

    void Update()
    {
        if (cards.TrueForAll(x => !x.gameObject.activeSelf))
            cardNotShow = true;
        else
            cardNotShow = false;
        
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if(!weaponTab.activeSelf)
            {
                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    if (hit.collider.GetComponent<PlacedCards>() && hit.collider.GetComponent<SpriteRenderer>().sprite != null)
                    {
                        hit.collider.GetComponent<PlacedCards>().ring.SetActive(true);
                        if(lastPlacedCard && lastPlacedCard != hit.collider.GetComponent<PlacedCards>())
                            lastPlacedCard.ring.SetActive(false);
                            lastPlacedCard = hit.collider.GetComponent<PlacedCards>();
                    }
                    else if (hit.collider.GetComponent<PlayerHeal>() && playerHeal > 0)
                    {
                        hit.collider.GetComponent<PlayerHeal>().Heal();
                        playerHeal--;
                    }
                    else if (hit.collider.GetComponent<PlayerLevelUp>() && levelUp > 0)
                    {
                        hit.collider.GetComponent<PlayerLevelUp>().LVLUp();
                        levelUp--;
                    }
                    else if (hit.collider.GetComponent<ApplyWeapon>())
                    {
                        hit.collider.GetComponent<ApplyWeapon>().ShowWeaponTab();
                    }
                    else if (hit.collider.GetComponent<BaseHeal>())
                    {
                        hit.collider.GetComponent<BaseHeal>().HealBase();
                    }
                    else if(lastPlacedCard != null)
                    {
                        lastPlacedCard.ring.SetActive(false);
                    }
                }
                else if(lastPlacedCard != null)
                {
                    lastPlacedCard.ring.SetActive(false);
                }
            }
        }
        
        if(Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.W))
            weaponTab.SetActive(false);
    }
}
