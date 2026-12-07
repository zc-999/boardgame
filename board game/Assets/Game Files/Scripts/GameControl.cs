using System;
using System.Collections.Generic;
using UnityEngine;

public class GameControl : MonoBehaviour
{

    public List<Transform> cards;
    List<string> cardName = new List<string>{"melee1", "melee2", "melee3", "longRange1", "longRange2", "longRange3", "wizard1", "wizard2", "wizard3"};
    public bool cardNotShow;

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
    }
}
