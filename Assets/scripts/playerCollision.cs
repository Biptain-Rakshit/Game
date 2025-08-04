using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerCollision : MonoBehaviour
{

    public playerSript ps;
    public scoreCard score;
    public gameController gc;


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "pointsCollecctable")
        {
            score.addscore(1);
            Destroy(other.gameObject);
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if(other.gameObject.tag == "collisiontTag")
        {
            ps.enabled = false;
            gc.gameover();
        }
    }

}
