using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class scoreCard : MonoBehaviour
{

    
    public TMP_Text scoreLine;

    int score = 0;
    



    // Update is called once per frame
    void Update()
    {
        
       scoreLine.text = score.ToString();
        
    }

    public void addscore(int sc)
    {
        score = score + sc;
    }

    
   

}
