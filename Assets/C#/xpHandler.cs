using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class xpHandler : MonoBehaviour
{
    [SerializeField] Slider XPBar;
    public int SkillPoints = 0;
    [SerializeField] int currentXp = 0;
    [SerializeField] int XpToLevelUp = 10;
    [SerializeField] Button openSkillTreeButton;
    [SerializeField] TMP_Text SpCounter;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    

    // Update is called once per frame
    void Update()
    {
        SpCounter.text = "SP: " +SkillPoints.ToString();
        XPBar.value = currentXp;
        XPBar.maxValue = XpToLevelUp;
        if (currentXp >= XpToLevelUp)
        {
            SkillPoints++;
            currentXp = 0;
            XpToLevelUp++;
        }
        if (SkillPoints > 0)
        {
            openSkillTreeButton.gameObject.SetActive(true);

        }
        if(SkillPoints <= 0)
        {
            openSkillTreeButton.gameObject.SetActive(false);
        }
    }
    public void SmallXpGain()
    {
        currentXp++;
    }
    public void LargeXpGain() 
    {
        currentXp += 10;

    }
    public void MediumXpGain()
    {
        currentXp += 5;
    }
    public void TakeSP(int cost) 
    { 
    
        SkillPoints -= cost;
    
    }

}
