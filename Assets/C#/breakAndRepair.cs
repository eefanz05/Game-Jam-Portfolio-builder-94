using UnityEngine;

public class breakAndRepair : MonoBehaviour
{
   [SerializeField] bool inRange = false;
   [SerializeField] bool Fixed = false;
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
        if (inRange && Input.GetKeyDown(KeyCode.F))
        {

            if (Fixed)
            {
                Debug.Log("NotBroken");

            }
            else 
            { 
                Fixed = true;
                Debug.Log("YouFixedTheObject");
            }
        }
    }
}
