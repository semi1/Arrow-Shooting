using System.Collections;
using UnityEngine;

public class ArrowRotation : MonoBehaviour
{
    Rigidbody2D _rb;
    bool isHit;
    public float arrowdestroyTime = 2f;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (!isHit)
            TrackMovement();
    }

    void TrackMovement()
    {
        Vector2 direction = _rb.linearVelocity;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        isHit = true;
        _rb.linearVelocity = Vector2.zero;
        _rb.isKinematic = true;
        StartCoroutine(Destroy());
    }

    IEnumerator Destroy()
    {
        yield return new WaitForSeconds(arrowdestroyTime);
        Destroy(gameObject);
    }
}
