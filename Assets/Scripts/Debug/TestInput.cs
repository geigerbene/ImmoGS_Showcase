using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestInput : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            GSChanger.Instance.HandleLeftPressed();
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            GSChanger.Instance.HandleRightPressed();
        }
    }
}
