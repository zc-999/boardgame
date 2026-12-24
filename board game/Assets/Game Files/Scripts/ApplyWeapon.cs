using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class ApplyWeapon : MonoBehaviour
{

    public PlacedCards pcard;
    public GameObject weaponTab;
    public List<GameObject> weaponsShown;
    public List<TextMeshProUGUI> weaponsShownText;
    public GameControl control;

    public void ShowWeaponTab()
    {
        if(pcard.weapon == "" || pcard.armor == "")
        {
            weaponTab.SetActive(true);
            if(pcard.myName == "m")
            {
                weaponsShownText[0].text = control.Weapons.Count(x => x == "Sword\n(10 coins)").ToString();
                weaponsShownText[1].text = control.Weapons.Count(x => x == "Iron Armor\n(20 coins)").ToString();
            }
            else if(pcard.myName == "l")
            {
                weaponsShownText[0].text = control.Weapons.Count(x => x == "Bow\n(10 coins)").ToString();
                weaponsShownText[1].text = control.Weapons.Count(x => x == "Leather Armor\n(20 coins)").ToString();
            }
            else if(pcard.myName == "w")
            {
                weaponsShownText[0].text = control.Weapons.Count(x => x == "Fire Magic\n(10 coins)").ToString();
                weaponsShownText[1].text = control.Weapons.Count(x => x == "Wizard Clothes\n(20 coins)").ToString();
            }
        }
    }

    public void CancleWeaponTab()
    {
        weaponTab.SetActive(false);
    }

    public void UseWeapn(GameObject clickedOn)
    {
        if(clickedOn == weaponsShown[0] && pcard.weapon == "" && weaponsShownText[0].text != "0")
        {
            if(pcard.myName == "m")
            {
                pcard.weapon = "sword";
                control.Weapons.Remove("Sword\n(10 coins)");
                weaponsShownText[0].text = (int.Parse(weaponsShownText[0].text) - 1).ToString();
            }
            else if(pcard.myName == "l")
            {
                pcard.weapon = "bow";
                control.Weapons.Remove("Bow\n(10 coins)");
                weaponsShownText[0].text = (int.Parse(weaponsShownText[0].text) - 1).ToString();
            }
            else if(pcard.myName == "w")
            {
                pcard.weapon = "fire magic";
                control.Weapons.Remove("Fire Magic\n(10 coins)");
                weaponsShownText[0].text = (int.Parse(weaponsShownText[0].text) - 1).ToString();
            }
        }
        else if(clickedOn == weaponsShown[1] && pcard.armor == "" && weaponsShownText[1].text != "0")
        {
            if(pcard.myName == "m")
            {
                pcard.armor = "iron armor";
                control.Weapons.Remove("Iron Armor\n(20 coins)");
                weaponsShownText[1].text = (int.Parse(weaponsShownText[1].text) - 1).ToString();
            }
            else if(pcard.myName == "l")
            {
                pcard.armor = "leather armor";
                control.Weapons.Remove("Leather Armor\n(20 coins)");
                weaponsShownText[1].text = (int.Parse(weaponsShownText[1].text) - 1).ToString();
            }
            else if(pcard.myName == "w")
            {
                pcard.armor = "wizard clothes";
                control.Weapons.Remove("Wizard Clothes\n(20 coins)");
                weaponsShownText[1].text = (int.Parse(weaponsShownText[1].text) - 1).ToString();
            }
        }
    }
}
