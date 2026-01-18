using UnityEngine;

public class BowScrips : MonoBehaviour
{
    public Vector2 direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 mouseDir = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector2 bowPos = transform.position;

        direction = mouseDir - bowPos; // Calculate direction from bow to mouse position
        FaceMovement();
    }

    void FaceMovement()
    {
        transform.right = direction; // Make the bow face the direction
    }
}
