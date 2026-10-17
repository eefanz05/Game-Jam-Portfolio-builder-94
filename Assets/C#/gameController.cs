using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;


public class gameController : MonoBehaviour
{
    public int brokenObjectCounter;
    public TMP_Text BreakCounter;
    public shipController shipScript;
    [SerializeField] TMP_Text gearsCounter;
    [SerializeField] TMP_Text boltsCounter;
    [SerializeField] TMP_Text nutsCounter;
    [SerializeField] GameObject ship;
    [SerializeField] GameObject blackHole;
    public int gears;
    public int bolts;
    public int nuts;
    public int DistanceFromHole;
    [SerializeField] TMP_Text distanceCounter;
    [SerializeField] skillTreeHandler skillTreeHandler;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()

    {
        distanceCounter.text = DistanceFromHole.ToString() + "KM";
        float distance = Vector2.Distance(blackHole.transform.position, ship.transform.position);
        DistanceFromHole = ((int)distance);
        nutsCounter.text = nuts.ToString();
        boltsCounter.text = bolts.ToString();
        gearsCounter.text = gears.ToString();
        BreakCounter.text = brokenObjectCounter.ToString();
        if (brokenObjectCounter <= 0)
        {
            brokenObjectCounter = 0;
        }
    }
    public void Broken()
    {
        brokenObjectCounter++;
        shipScript.ShipSlowsDown();

    }
    public void Fixed()
    {
        brokenObjectCounter--;
        shipScript.ShipSpeedsUp();

    }
    public void giveGear()
    {
        if (skillTreeHandler.SkillTree[0].Owned == true)
        {
            gears++;
        }
        gears++;
    }
    public void giveNut()
    {
        if (skillTreeHandler.SkillTree[0].Owned == true)
        {
            nuts++;
        }
        nuts++;
    }
    public void giveBolt()
    {
        if (skillTreeHandler.SkillTree[0].Owned == true)
        {
            bolts++;
        }
        bolts++;
    }
    public void removeGear(int gearReq)
    {
        gears -= gearReq;
    }
    public void removeNut(int nutReq)
    {
        nuts -= nutReq;
    }
    public void removeBolt(int boltReq)
    {
        bolts -= boltReq;
    }
    public void PausePlay()
    {
        
            Time.timeScale = 0;
        
    }
    public void StartPlay()
    {

        Time.timeScale = 1;

    }
}
