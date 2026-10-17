using Unity.VisualScripting;
using UnityEngine;
using TMPro;
public class breakAndRepair : MonoBehaviour
{
   [SerializeField] private bool inRange = false;
   [SerializeField] private bool Fixed = false;
    [SerializeField] private Sprite[] fixableSprites;
    Sprite newSprite;
   [SerializeField] xpHandler xpHandler;
    [SerializeField] private TMP_Text repReqTXT;
    int gearsMin = 0;
    int boltsMin = 0;
    int nutsMin = 0;
    int gearsMax = 2;
    int boltsMax = 2;
    int nutsMax = 2;
   [SerializeField] int reqGears;
    [SerializeField] int reqBolts;
    [SerializeField] int reqNuts;
    int gears;
    int bolts;
    int nuts;
   [SerializeField] private gameController gameControllerScript;
    private GameObject Gamecontroller;


    float timeToBreakMax =50;
    float timeToBreakMin = 10;
    [SerializeField] private float timetoBreak;
    private bool sentFixPing = false;
    private bool sentPing= false;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            inRange = true;
            Debug.Log("InRangeToFix");
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            inRange = false;
            Debug.Log("OutOfRangeToFix");
        }
    }
    private void Update()
        
    {
        if(xpHandler == null)
        {
            xpHandler = GameObject.FindGameObjectWithTag("XpHandler").GetComponent<xpHandler>();
        }
        if (reqBolts > 0 && reqNuts > 0 && reqGears > 0)
        {
            repReqTXT.text = (" Bolts: " + reqBolts + " Nuts: " + reqNuts + " Gears: " + reqGears);
        }
        if (reqBolts == 0 && reqNuts > 0 && reqGears > 0)
        {
            repReqTXT.text = (" Nuts: " + reqNuts + " Gears: " + reqGears);

        }
        if (reqBolts == 0 && reqNuts == 0 && reqGears > 0)
        {
            repReqTXT.text = (" Gears: " + reqGears);
        }
        if (reqBolts == 0 && reqNuts == 0 && reqGears == 0)
        {
            repReqTXT.text = ("Free");
        }
        if (reqBolts > 0 && reqNuts == 0 && reqGears > 0)
        {
            repReqTXT.text = (" Bolts: " + reqBolts + " Gears: " + reqGears);
        }
        if (reqBolts > 0 && reqNuts > 0 && reqGears == 0)
        {
            repReqTXT.text = (" Bolts: " + reqBolts + " Nuts: " + reqNuts);
        }
        if (reqBolts > 0 && reqNuts == 0 && reqGears == 0)
        {
            repReqTXT.text = (" Bolts: " + reqBolts);
        }
        if (reqBolts == 0 && reqNuts > 0 && reqGears == 0)
        {
            repReqTXT.text = (" Nuts: " + reqNuts);
        }
        if (!Fixed)
        {
                    
              
            
           repReqTXT.gameObject.SetActive(true);
               



        }
        if (Fixed)
        {
            
            repReqTXT.gameObject.SetActive(false);
        }
        nuts = gameControllerScript.nuts;
        bolts = gameControllerScript.bolts;
        gears = gameControllerScript.gears;
        gameObject.GetComponent<SpriteRenderer>().sprite = newSprite;
        if(timetoBreak == 0)
        {
            timetoBreak = Random.Range(timeToBreakMin, timeToBreakMax);
        }
        
        
        if (Gamecontroller == null)
        {
            Gamecontroller = GameObject.FindGameObjectWithTag("GameController");
        }
        if(gameControllerScript == null)
        {
            gameControllerScript = GameObject.FindGameObjectWithTag("GameController").GetComponent<gameController>();
        }
        if (inRange && Input.GetKeyDown(KeyCode.F) && nuts>=reqNuts && bolts>=reqBolts && gears>=reqGears)
        {

            if (Fixed)
            {
                Debug.Log("NotBroken");
                
                
            }
            else
            {
                gameControllerScript.removeBolt(reqBolts);
                gameControllerScript.removeGear(reqGears);
                gameControllerScript.removeNut(reqNuts);
                Fixed = true;
                Debug.Log("YouFixedTheObject");
                sentPing = false;
                xpHandler.SmallXpGain();

            }
        }
        if (!Fixed && !sentPing)
        {
            gameControllerScript.Broken();
            sentPing = true;
           
        }
        if (Fixed && !sentFixPing )
        {
            newSprite = fixableSprites[1];
            
            timetoBreak = Random.Range(timeToBreakMin, timeToBreakMax);
            sentFixPing = true;
            gameControllerScript.Fixed();
            Invoke("objectWillBreak", timetoBreak);
        }
        
    }
    public void objectWillBreak()
    {
        reqBolts = Random.Range(boltsMin,boltsMax);
        reqGears = Random.Range(gearsMin,gearsMax);
        reqNuts = Random.Range(nutsMin,nutsMax);
        newSprite = fixableSprites[0];
        Fixed = false;
        sentFixPing = false;
    }
}
