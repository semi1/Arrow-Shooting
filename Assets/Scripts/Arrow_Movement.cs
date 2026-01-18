using UnityEngine;

public class Arrow_Movement : MonoBehaviour
{

    public float launchForce;

    public GameObject arrow;
    

    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            ArrowMov();
        }
    }

    private void ArrowMov()
    {
        GameObject arrowIns = Instantiate(arrow, transform.position, transform.rotation);
        arrowIns.GetComponent<Rigidbody2D>().AddForce(transform.right * launchForce);
    }
}
