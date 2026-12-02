using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class main : MonoBehaviour
{
    private TextVisible text;

    void Start()
    {
        GameObject textBox = GameObject.Find("Dialog");
        text = textBox.GetComponent<TextVisible>();
        text.SetVisible();
        text.Invoke("SetInvisible", 3);
        DontDestroyOnLoad(this.gameObject);


        
    }

}
