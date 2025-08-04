using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerSript : MonoBehaviour
{
    public Rigidbody rb;
    public float speed = 10f;
    public float forwardspeed = 1000f;
    public float maxX;
    public float minX;

  

    

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            if(transform.position.x < maxX)
            {
                transform.position = transform.position + new Vector3(speed*Time.deltaTime, 0, 0);
            }

        }

        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            if(transform.position.x > minX)
            {
                transform.position = transform.position - new Vector3(speed*Time.deltaTime, 0, 0);
            }    
            
        }

        

    }

    public void FixedUpdate()
    {
        rb.AddForce(0, 0, forwardspeed * Time.deltaTime);
    }
}
