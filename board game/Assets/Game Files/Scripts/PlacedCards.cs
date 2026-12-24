using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

public class PlacedCards : MonoBehaviour
{

    public GameObject ring;
    public GameControl control;
    public TextMeshPro healText;
    public TextMeshPro LevelText;
    public CameraUpDown camAnim;
    public CardsUpDown cardAnim;
    public string myName;
    public int maxHealth = 100;
    public int health;
    public int level;
    public float damage;
    public float defence;
    public float speed;
    public string weapon;
    public string armor;

    void Start()
    {
        maxHealth = 100;
        health = maxHealth;
        damage = 1;
        defence = 1;
        speed = 1;
    }

    void Update()
    {
        healText.text = control.playerHeal.ToString();
        LevelText.text = control.levelUp.ToString();

        if(Input.GetKeyDown(KeyCode.S) || cardAnim.cards.GetBool("up") || Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.W) || camAnim.camAnim.GetBool("up"))
        {
            ring.SetActive(false);
        }
    }

    public void Naming()
    {
        Match match = Regex.Match(gameObject.name, @"\D");
        Match match1 = Regex.Match(gameObject.name, @"\d+");
        myName = match.Value;

        if(match.Value == "m")
        {
            damage++;
            if(match1.Value == "1")
                damage++;
            else if(match1.Value == "2")
                defence++;
            else if(match1.Value == "3")
                speed++;
        }
        else if(match.Value == "l")
        {
            speed++;
            if(match1.Value == "1")
                damage++;
            else if(match1.Value == "2")
                defence++;
            else if(match1.Value == "3")
                speed++;
        }
        else if(match.Value == "w")
        {
            defence++;
            if(match1.Value == "1")
                damage++;
            else if(match1.Value == "2")
                defence++;
            else if(match1.Value == "3")
                speed++;
        }
    }
}
