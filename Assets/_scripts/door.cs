using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class door : MonoBehaviour
{
    public player player;
    private GameObject character;
    private GameObject box;
    private TextMesh doorMesh;



    private TextVisible interaction;

    void Start()
    {
        character = GameObject.Find("Charcter");
        box = GameObject.Find("DoorText");
        interaction = box.GetComponent<TextVisible>();
        doorMesh = box.GetComponent<TextMesh>();





    }
    void OnCollisionEnter()
    {
        doorMesh.text = "Press E to Interact";
        interaction.SetVisible();
        interaction.Invoke("SetInvisible", 2);
    }
    void OnCollisionStay(Collision collision) {
        
        if (collision.gameObject == character){



            if (Input.GetKeyDown(KeyCode.E)){
                if(player.hasKey == true)
                {
                    Camera.main.transform.parent = null; 
                    SceneManager.MoveGameObjectToScene(Camera.main.gameObject, SceneManager.GetActiveScene());

                    SceneManager.LoadScene("_awake");
                }
                else
                {
                    //Debug.Log("E text no worky");
                    doorMesh.text = "Locked. I will need to find a key";
                    interaction.SetVisible();
                    interaction.Invoke("SetInvisible", 3);

                }
            }


                
        }
    }
       
}
