using UnityEngine;

public class PlayerHeal : MonoBehaviour
{
    public PlacedCards pCard;

    public void Heal()
    {
        pCard.health += Random.Range(15, 25);
        if(pCard.health > pCard.maxHealth)
            pCard.health = pCard.maxHealth;
    }
}
