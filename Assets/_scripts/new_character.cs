using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class new_character : MonoBehaviour
{
    [Header("Inscribed")]
    public float speed = 30;

    private Rigidbody rigid;
    private Vector3 input;
    private TextMesh text;

    public Transform sink;
    public Transform door;
    private float range = 250f;
    private GameObject textbox;
    private TextVisible hidden;
    private bool sinkEvent = false;
    private bool bobbypin = false;
    

    void Start()
    {
        textbox = GameObject.Find("Dialog");
        rigid = GetComponent<Rigidbody>();
        rigid.sleepThreshold = 0f;
        text = textbox.GetComponent<TextMesh>();
        hidden = textbox.GetComponent<TextVisible>();
        
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
            {
                transform.rotation = Quaternion.Euler(0, 0, 90);

            }
        if (Input.GetKeyDown(KeyCode.D))
            {
                transform.rotation = Quaternion.Euler(0, 0, -90);

            }
        if (Input.GetKeyDown(KeyCode.W))
            {
                transform.rotation = Quaternion.Euler(0, 0, 0);

            }
        if (Input.GetKeyDown(KeyCode.S))
            {
                transform.rotation = Quaternion.Euler(0, 0, -180);


            }
        float dist = Vector3.Distance(transform.position, sink.position);
        float distDoor = Vector3.Distance(transform.position, door.position);
        if (dist <= range)
        {
            if(sinkEvent == false){
                sinkEvent = true;
                text.text = "Ooh a sink!";
                hidden.Invoke("SetVisible", 2);
                hidden.Invoke("SetInvisible", 6);
                
            }
            if(bobbypin == false)
            {
                if (Input.GetKeyDown(KeyCode.E))
                {
                    bobbypin = true;
                    text.text = "Nice a Bobby pin";
                    hidden.Invoke("SetVisible", 2);
                    hidden.Invoke("SetInvisible", 6);
                }
            }
            
        }
        if(distDoor <= range - 50)
        {
                text.text = "A door, I need to get out";
                hidden.Invoke("SetVisible", 2);
                hidden.Invoke("SetInvisible", 6);
                if (Input.GetKeyDown(KeyCode.E) && bobbypin == true)
            {
                Camera.main.transform.parent = null; 
                SceneManager.MoveGameObjectToScene(Camera.main.gameObject, SceneManager.GetActiveScene());
                SceneManager.LoadScene("_end_screen_2");
            }
        }

    }

    void FixedUpdate() {
    
        rigid.velocity = new Vector3(Input.GetAxis("Horizontal") * speed, Input.GetAxis("Vertical") * speed, 0);
        
    

    }
}
