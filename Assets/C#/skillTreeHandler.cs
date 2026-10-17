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


    public List<Skill> SkillTree = new List<Skill>();

    private void Start()
    {
        SkillTree.Add(new Skill
        {
            skillName = "StickyFingers", Owned= false


        });
        
    }
}
