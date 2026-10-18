using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class storageBoxHandler : MonoBehaviour
{
    [SerializeField] bool Nuts;
    [SerializeField] bool Bolts;
    [SerializeField] bool Gears;
    [SerializeField]gameController GameController;
    [SerializeField] float timeToSearch;
    [SerializeField] float timeSearched;
    [SerializeField] Slider searchBar;
    
    [SerializeField] Sprite[] WhatsInsideSprites;
    Sprite newSprite;
    [SerializeField] GameObject whatsinside;
    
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
        
        whatsinside.GetComponent<SpriteRenderer>().sprite = newSprite;
        if (Bolts)
        {
            newSprite = WhatsInsideSprites[0];

        }
        if (Gears)
        {
            newSprite = WhatsInsideSprites[1];

        }
        if (Nuts)
        {
            newSprite = WhatsInsideSprites[2];

        }

        searchBar.maxValue = timeToSearch;
        searchBar.value = timeSearched;
        if (inRange && timeSearched < timeToSearch && Input.GetKey(KeyCode.F))
        {
            timeSearched += Time.deltaTime;
        }
        if (GameController == null)
        {

            GameController = GameObject.FindGameObjectWithTag("GameController").GetComponent<gameController>();

        }
        if (inRange && timeSearched >= timeToSearch && Nuts)
        {
            GameController.giveNut();
            timeSearched = 0;

        }
        if (inRange && timeSearched >= timeToSearch && Bolts)
        {
            GameController.giveBolt();
            timeSearched = 0;


        }
        if (inRange && timeSearched >= timeToSearch && Gears)
        {
            GameController.giveGear();
            timeSearched = 0;

        }
        if (!inRange)
        {
            timeSearched = 0;
            searchBar.gameObject.SetActive(false);
        }
        if (inRange)
        {
            searchBar.gameObject.SetActive(true);
        }
        if (inRange && Input.GetKeyUp(KeyCode.F))
        {
            timeSearched = 0;
        }
        timeToSearch = GameController.TimeToSearchStorageBox;

    }
    

}
