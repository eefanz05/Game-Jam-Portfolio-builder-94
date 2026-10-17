using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    public shipController shipController;
    float speed;
    [SerializeField] private Renderer bgRenderer;
    // Update is called once per frame
    void Update()
    {
        speed = shipController.shipSpeed;
        bgRenderer.material.mainTextureOffset = new Vector2(speed*10 * Time.deltaTime, 0);
    }
}
