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
        if(Input.GetKeyDown(KeyCode.W) && !card.cards.GetBool("up") && !camAnim.GetBool("shop"))
        {
            camAnim.SetBool("up", !camAnim.GetBool("up"));
            camAnim.SetBool("right", false);
            camAnim.SetBool("left", false);
        }

        if(Input.GetKeyDown(KeyCode.D) && !card.cards.GetBool("up"))
        {
            if(!camAnim.GetBool("up"))
            {
                camAnim.SetBool("shop", !camAnim.GetBool("shop"));
            }
            else
            {
                camAnim.SetBool("left", false);
                camAnim.SetBool("right", !camAnim.GetBool("right"));
            }
        }

        if(Input.GetKeyDown(KeyCode.A) && !card.cards.GetBool("up") && camAnim.GetBool("up"))
        {
            camAnim.SetBool("right", false);
            camAnim.SetBool("left", !camAnim.GetBool("left"));
        }
    }
}
