using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemShop : MonoBehaviour
{

    public Shop shop;
    public TextMeshProUGUI itemName;
    public GameControl control;

    public void ItemClick()
    {
        gameObject.SetActive(false);
        shop.ItemClick(itemName);
        if(itemName.text == "Character Heal\n(20 coins)")
        {
            control.playerHeal++;
        }
        else if(itemName.text == "Base Heal\n(25 coins)")
        {
            control.baseHeal++;
        }
        else if(itemName.text == "Level Up\n(15 coins)")
        {
            control.levelUp++;
        }
        else
        {
            control.Weapons.Add(itemName.text);
        }
    }
}
