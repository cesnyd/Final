using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextVisible : MonoBehaviour
{
    private MeshRenderer meshRenderer;

    void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    public void SetVisible()
    {
        if(meshRenderer != null)
        {
            meshRenderer.enabled = true;
        }
    }public void SetInvisible()
    {
        if(meshRenderer != null)
        {
            meshRenderer.enabled = false;
        }
    }
    
}
