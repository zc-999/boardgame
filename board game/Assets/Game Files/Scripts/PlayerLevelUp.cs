using UnityEngine;

public class PlayerLevelUp : MonoBehaviour
{
    public PlacedCards pCard;

    public void LVLUp()
    {
        pCard.level += 1;
        if(pCard.level > 10)
            pCard.level = 10;

        if(pCard.level % 2 == 0)
        {
            pCard.maxHealth += 10;
            pCard.health = pCard.maxHealth;
            pCard.damage++;
            pCard.defence++;
            pCard.speed++;
        }
    }
}
