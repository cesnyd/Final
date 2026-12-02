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
        GameObject box = GameObject.Find("DoorText");
        interaction = box.GetComponent<TextVisible>();


    }

    void OnCollisionStay(Collision collision) {
        if (collision.gameObject == character){
            
            if (Input.GetKey(KeyCode.E)){
                if(player.hasKey == true)
                {
                    SceneManager.LoadScene("_end_screen_2");
                }
                else
                {
                    interaction.SetVisible();
                    interaction.Invoke("SetInvisible", 3);
                }
            }


                
        }
    }
       
}
