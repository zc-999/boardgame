using UnityEngine;

public class CameraUpDown : MonoBehaviour
{

    public Animator camAnim;
    public CardsUpDown card;

    void Start()
    {
        
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.W))
        {
            if(card.cards.GetBool("up") == false)
            {
                camAnim.SetBool("up", !camAnim.GetBool("up"));
            } 
        }

        if(Input.GetKeyDown(KeyCode.D))
        {
            if(!card.cards.GetBool("up"))
            {
                if(!camAnim.GetBool("up"))
                {
                    camAnim.SetBool("shop", !camAnim.GetBool("shop"));
                }
                else
                {
                    camAnim.SetBool("right", true);
                }
            }
        }
        if(Input.GetKeyUp(KeyCode.D) && camAnim.GetBool("right"))
        {
            camAnim.SetBool("right", false);
        }

        if(Input.GetKeyDown(KeyCode.A))
        {
            if(!card.cards.GetBool("up") && camAnim.GetBool("up"))
            {
                camAnim.SetBool("left", true);
            }
        }
        if(Input.GetKeyUp(KeyCode.A) && camAnim.GetBool("left"))
        {
            camAnim.SetBool("left", false);
        }
    }
}
