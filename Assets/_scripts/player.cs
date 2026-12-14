using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class player : MonoBehaviour
{
    [Header("Inscribed")]
    public float speed = 30;
    public float jumpHeight = 30;

    private Rigidbody rigid;
    private Vector3 input;
    private float hAxis;

    public bool hasKey = false;
    public Text text;


    void Start()
    {
        rigid = GetComponent<Rigidbody>();
        rigid.sleepThreshold = 0f;
    }

    void Update()
    {
        Scene puzzle = SceneManager.GetSceneByName("_chest_puzzel");
        if(!puzzle.isLoaded){
         hAxis = Input.GetAxis("Horizontal");

        // Vector3 pos = transform.position;
        // pos.x += hAxis * speed * Time.deltaTime;
        // transform.position = pos;

        if (Input.GetKeyDown(KeyCode.D))
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);



        }
        if (Input.GetKeyDown(KeyCode.A))
            {
                transform.rotation = Quaternion.Euler(0, -180, 0);

            }

       
        if (transform.position.y <= -300f)
        {
            Camera.main.transform.parent = null; 
            SceneManager.MoveGameObjectToScene(Camera.main.gameObject, SceneManager.GetActiveScene());
            SceneManager.LoadScene("_end_screen_1");
        }
        }
        if (hasKey)
        {
            text.enabled = true;
        }
    }

    void FixedUpdate() {
    
    rigid.velocity = new Vector3(Input.GetAxis("Horizontal") * speed, rigid.velocity.y, 0);
    }



    void OnCollisionStay(Collision collision)
    {
         if (Input.GetKeyDown(KeyCode.W))
        {
            Jump();
        }
    }

    void Jump()
    {
        Vector3 vel = rigid.velocity; 
        vel.y = 0f;
        rigid.velocity = vel;
        rigid.AddForce(Vector3.up * jumpHeight, ForceMode.VelocityChange);
    }
}
