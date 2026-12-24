using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine.UI;
using UnityEngine;

public class Shop : MonoBehaviour
{

    public CameraUpDown camAnim;
    public GameObject shopObj;
    public List<GameObject> items;
    public List<GameObject> itemsNames;
    public TextMeshProUGUI coins;
    List<string> itemPreset = new List<string>{"Sword\n(10 coins)", "Bow\n(10 coins)", "Fire Magic\n(10 coins)", "Level Up\n(15 coins)", "Character Heal\n(20 coins)", "Base Heal\n(25 coins)",
    "Iron Armor\n(20 coins)", "Leather Armor\n(20 coins)", "Wizard Clothes\n(20 coins)"};
    List<Color> itemPresetColors = new List<Color>{Color.silver, Color.silver, Color.silver, Color.gold, Color.green, Color.green, Color.gray, Color.gray, Color.gray};

    void Start()
    {
        var tempCoin = coins.text;
        coins.text = "20";
        RollTheShop();
        coins.text = tempCoin;

    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.D))
        {
            if(camAnim.camAnim.GetBool("shop"))
            {
                Invoke("ShopShow", 0.25f);
            }
            else
            {
                shopObj.SetActive(false);
            }
        }
    }

    void ShopShow()
    {
        shopObj.SetActive(true);
    }

    public void RollTheShop()
    {
        if(int.Parse(coins.text) >= 20)
        {
            for (int i = 0; i < itemPreset.Count; i++)
            {
                int randomItem = Random.Range(i, itemPreset.Count);

                var temp = itemPreset[i];
                itemPreset[i] = itemPreset[randomItem];
                itemPreset[randomItem] = temp;

                var tempColor = itemPresetColors[i];
                itemPresetColors[i] = itemPresetColors[randomItem];
                itemPresetColors[randomItem] = tempColor;
            }

            for (int i = 0; i < items.Count; i++)
            {
                itemsNames[i].GetComponent<TextMeshProUGUI>().text = itemPreset[i];
                itemsNames[i].SetActive(true);
                
                items[i].GetComponent<UnityEngine.UI.Image>().color = itemPresetColors[i];
                items[i].SetActive(true);
            }

            coins.text = (int.Parse(coins.text) - 20).ToString(); 
        }
    }

    public void ItemClick(TextMeshProUGUI itemText)
    {
        foreach (var i in itemPreset)
        {
            if(itemText.text == i)
            {
                Match match = Regex.Match(i, @"\d+");
                coins.text = (int.Parse(coins.text) - int.Parse(match.Value)).ToString();
            }
        }
    }
}
