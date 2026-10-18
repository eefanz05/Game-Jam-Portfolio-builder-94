using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
    public class Skill
    {
        public string skillName;
        public bool Owned;
        

    }

public class skillTreeHandler : MonoBehaviour
{
    [SerializeField] GameObject EpitaphButton;
    [SerializeField] GameObject StickyFingersButton;
    [SerializeField] gameController gameController;
    [SerializeField]xpHandler xpHandler;
    int currentSP;
    int SpCost;

    public List<Skill> SkillTree = new List<Skill>();

    private void Update()
    {
        currentSP = xpHandler.SkillPoints;
        
    }
    public void decideCost(int cost)
    {
       SpCost = cost;
        
    }
    public void ActivateSkill(string skillName )
    {
        Skill skill = SkillTree.Find(s => s.skillName == skillName);
        
        
            
            
            if (skill == null || skill.Owned)
            {
                return;

            }
            if (currentSP < SpCost) 
            { 
                return ;
            }
            xpHandler.TakeSP(SpCost);
            skill.Owned = true;
            
            ApplySkillEffect(skillName);
            
           
        
    }
    public void ApplySkillEffect(string skillName)
    {
        switch (skillName) 
        {
            case "Sticky Fingers":
                gameController.increaseGains();
                StickyFingersButton.SetActive(false);
                break;
            case "Epitaph":
                gameController.reduceSearchTime();
                EpitaphButton.SetActive(false);
                break;
            
        
        
        }
    }

}

