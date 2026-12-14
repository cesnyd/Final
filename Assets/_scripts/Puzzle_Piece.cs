using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Puzzle_Piece : MonoBehaviour
{
    public Puzzle_Slots _puzzle_slots;
    [SerializeField] private Puzzle _puzzle;
   

    private Vector3 StartPos;
    private Transform child;

    public string color;
    public bool snapped = false;

    void Start()
    {
        child = transform.GetChild(0);
        child.transform.localPosition = Vector3.zero;
    }

    void Awake()
    {

        StartPos = this.transform.position;
        

    }
    void OnMouseDrag()
    {
        if(snapped == false){
        Vector3 mousePos2D = Input.mousePosition;

        mousePos2D.z = -Camera.main.transform.position.z;

        Vector3 mousePos3D = Camera.main.ScreenToWorldPoint(mousePos2D);

        Vector3 pos = this.transform.position;
        pos.x = mousePos3D.x;
        pos.y = mousePos3D.y;
        this.transform.position = pos;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        Puzzle_Slots Slot = collision.gameObject.GetComponent<Puzzle_Slots>();

        if(Slot != null){

            Vector3 SnapTo = collision.gameObject.transform.position;
            //Debug.Log("Collided with" + collision);
            if(!Slot.isFull){
            this.transform.position = SnapTo;
            snapped = true;
            Slot.isFull = true;
            _puzzle.Colors[Slot.spot] = this.gameObject;    
            _puzzle.Spots [Slot.spot] = collision.gameObject;
            //Debug.Log($"Put: {this.gameObject} in: {Slot.spot}");
            }
            else
            {
                Set();
            }
        }
        
    
    }

    public void Set()
    {
        this.transform.position = StartPos;
    }



}
