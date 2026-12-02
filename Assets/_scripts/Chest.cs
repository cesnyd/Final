using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Chest : MonoBehaviour
{
    public player player;
    private GameObject character;
    private TextVisible interaction;
    private Rigidbody rigid;

    void Start()
    {
        character = GameObject.Find("Charcter");
        GameObject box = GameObject.Find("Chest_text");
        interaction = box.GetComponent<TextVisible>();
        rigid = player.GetComponent<Rigidbody>();

    }

    void OnCollisionStay(Collision collision) {
        bool puzzle_opening = false;
        if (puzzle_opening)  {return;}
        if (collision.gameObject == character){
            interaction.SetVisible();
            interaction.Invoke("SetInvisible", 3);
            if (Input.GetKeyDown(KeyCode.E)){
                if(player.hasKey == false)
                {
                    Scene puzzel = SceneManager.GetSceneByName("_chest_puzzel");
                    if(!puzzel.isLoaded){
                        puzzle_opening = true;
                        SceneManager.LoadScene("_chest_puzzel", LoadSceneMode.Additive);
                        rigid.constraints |= RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionY;
                    }
                }

            }
          


                
        }
    }
}
