using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class door : MonoBehaviour
{
    public player player;
    private GameObject character;
    private TextVisible interaction;

    void Start()
    {
        character = GameObject.Find("Charcter");
        GameObject box = GameObject.Find("Instructions");
        interaction = box.GetComponent<TextVisible>();


    }

    void OnCollisionStay(Collision collision) {
        if (collision.gameObject == character){
            interaction.SetVisible();
            interaction.Invoke("SetInvisible", 3);
            if (Input.GetKey(KeyCode.E)){
                if(player.hasKey == true)
                {
                    Debug.Log("You win!"); 
                }
                else
                {
                    Debug.Log("need key");
                }
            }
            Debug.Log("Player touched door");


                
        }
    }
       
}
