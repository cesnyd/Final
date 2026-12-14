using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextVisible : MonoBehaviour
{
    private MeshRenderer meshRenderer;
 


    private Quaternion fixedRotation;
    private TextMesh textMesh;
    private float height = 30f;

    void Awake()
    {
        textMesh = GetComponent<TextMesh>();

        fixedRotation = transform.rotation;
        meshRenderer = GetComponent<MeshRenderer>();
        Invoke("SetInvisible", 3);
        


    
    }
    void LateUpdate()
    {
        Vector3 parentPos = transform.parent.position;
        transform.position = new Vector3(parentPos.x - 75, parentPos.y + height, parentPos.z);
        transform.rotation = Quaternion.identity;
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
