using Unity.VisualScripting;
using UnityEngine;

public class storageBoxHandler : MonoBehaviour
{
    [SerializeField] bool Nuts;
    [SerializeField] bool Bolts;
    [SerializeField] bool Gears;
    gameController GameController;
    bool inRange;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            inRange = true;

        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            inRange = false;

        }
    }

    private void Update()
    {
        if(GameController == null) 
        { 
        
            GameController = GameObject.FindGameObjectWithTag("GameController").GetComponent<gameController>();
        
        }
        if (inRange && Input.GetKeyDown(KeyCode.F) && Nuts) 
        {
            GameController.giveNut();
            
        
        }
        if (inRange && Input.GetKeyDown(KeyCode.F) && Bolts)
        {
            GameController.giveBolt();


        }
        if (inRange && Input.GetKeyDown(KeyCode.F) && Gears)
        {
            GameController.giveGear();


        }
    }

}
