using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Puzzle_Slots : MonoBehaviour
{
    public int spot;
    public string CorrectColor;
    public bool isFull = false;

    public void ChangeColor(int degree)
    {
        MaterialPropertyBlock block = new MaterialPropertyBlock();
        
        switch (degree)
        {
            case 0:
                block.SetColor("_Color", Color.red);
                GetComponent<Renderer>().SetPropertyBlock(block);
                //Debug.Log("Set RED");
                break;
            case 1:
                block.SetColor("_Color", Color.green);
                GetComponent<Renderer>().SetPropertyBlock(block);
                //Debug.Log("Set GREEN");
                break;
            case 2:
                block.SetColor("_Color", Color.yellow);
                GetComponent<Renderer>().SetPropertyBlock(block);
                //Debug.Log("Set YELLOW");
                break;
        }

    }

    public bool colorCheck()
    {
        MaterialPropertyBlock block = new MaterialPropertyBlock();
        GetComponent<Renderer>().GetPropertyBlock(block);
        Color currColor = block.GetColor("_Color");

        if(currColor == Color.green)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
