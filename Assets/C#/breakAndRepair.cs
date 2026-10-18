using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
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
   [SerializeField] float TimeToRepair;
   [SerializeField] float TimeRepairing;
    [SerializeField] Slider RepairBar;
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
        RepairBar.maxValue = TimeToRepair;
        RepairBar.value = TimeRepairing;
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
           RepairBar.gameObject.SetActive(true);



        }
        if (Fixed)
        {
            
            repReqTXT.gameObject.SetActive(false);
            RepairBar.gameObject.SetActive(false);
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
        if (inRange && Input.GetKey(KeyCode.F) && nuts>=reqNuts && bolts>=reqBolts && gears>=reqGears)
        {
            TimeRepairing += Time.deltaTime;
            if (Fixed)
            {
                Debug.Log("NotBroken");
                
                
            }
            else
            {
                if (TimeRepairing >= TimeToRepair)
                {
                    TimeRepairing = 0;
                    gameControllerScript.removeBolt(reqBolts);
                    gameControllerScript.removeGear(reqGears);
                    gameControllerScript.removeNut(reqNuts);
                    Fixed = true;
                    Debug.Log("YouFixedTheObject");
                    sentPing = false;
                    xpHandler.SmallXpGain();
                    gameControllerScript.SmallPayPacket();

                }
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
        if (!inRange)
        {
            TimeRepairing = 0;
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
