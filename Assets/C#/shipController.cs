using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.Searcher.SearcherWindow.Alignment;

public class shipController : MonoBehaviour
{
    public float shipSpeed;
   [SerializeField] private float blackHolePullForce;
    [SerializeField] private GameObject blackhole;
   Transform blackHoleX;
    

     private float vertical;
    // Update is called once per frame
    void Update()
    {
       
       

    }
    private void FixedUpdate()

    {
         
        transform.position = new Vector2(transform.position.x + (shipSpeed/3), transform.position.y);
        transform.position = Vector2.MoveTowards(transform.position, new Vector2(blackhole.transform.position.x,0), blackHolePullForce/3);
    }
    public void ShipSpeedsUp()
    {
        shipSpeed++;
    }
    public void ShipSlowsDown()
    {
        shipSpeed--;
    }
}
