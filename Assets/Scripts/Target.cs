using UnityEngine;

public class Target : MonoBehaviour
{
    public int health = 50;
    public int damage = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Arrow"))
        {
            health -= damage;
            if (health <= 0)
            {
                Destroy(gameObject);
                Destroy(collision.gameObject);
            }
        }
    }
}
