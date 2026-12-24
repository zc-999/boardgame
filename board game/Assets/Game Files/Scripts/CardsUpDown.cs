using UnityEngine;

public class CardsUpDown : MonoBehaviour
{

    public Animator cards;
    public CameraUpDown cam;
    public bool start = true;
    public int cardPlaced;
    public GameControl control;

    void Start()
    {
        cards.SetBool("up", true);
    }

    void Update()
    {
        if(!start)
        {
            if(!control.cardNotShow)
            {
                if(cam.camAnim.GetBool("up") == false && cam.camAnim.GetBool("shop") == false)
                {
                    if(Input.GetKeyDown(KeyCode.S))
                    {
                        cards.SetBool("up", !cards.GetBool("up"));
                    }
                }
            }
            else
                cards.SetBool("up", false);
        }
        if(cardPlaced == 3)
            start = false;
    }
}
