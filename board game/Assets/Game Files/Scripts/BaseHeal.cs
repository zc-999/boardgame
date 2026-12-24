using UnityEngine;

public class BaseHeal : MonoBehaviour
{

    public float maxHealth = 100;
    public float health;
    public GameControl control;


    void Start()
    {
        health = maxHealth;
    }

    public void HealBase()
    {
        if(control.baseHeal > 0)
        {
            health += Random.Range(15, 25);
            if(health > maxHealth)
            {
                health = maxHealth;
            }
            control.baseHeal -= 1;
        }
    }
}
