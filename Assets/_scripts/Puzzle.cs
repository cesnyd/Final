using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Puzzle : MonoBehaviour
{

    public player player;
    private Rigidbody rigid;
     public GameObject[] Colors = new GameObject[5];
    public GameObject[] Spots = new GameObject[5];
    private GameObject[] CorrectList = new GameObject[5];
    private TextVisible text;
    private TextMesh textbox;



        void Awake()
    {
        // Answer = new string[5];
        // Answer[0] = "Blue";
        // Answer[1] = "Purple";
        // Answer[2] = "Black";
        // Answer[3] = "Pink";
        // Answer[4] = "Orange";
        GameObject box = GameObject.Find("Chest_text");
        text = box.GetComponent<TextVisible>();
        textbox = box.GetComponent<TextMesh>();


        player = FindObjectOfType<player>();
        rigid = player.GetComponent<Rigidbody>();
    }


    public void BackToGame()
    {
        rigid.constraints &= ~(RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionY);
        SceneManager.UnloadSceneAsync("_chest_puzzel");

    }

    public void Clear()
    {
        for(int i = 0; i < 5; i++)
        {
             if(Spots[i] == null) continue;
            GameObject tempPiece = Colors[i];
            GameObject another = Spots[i];
            Puzzle_Slots slot = another.GetComponent<Puzzle_Slots>();
            if(tempPiece == null) continue;
            if (slot.colorCheck()) continue;
            Puzzle_Piece AHHH = tempPiece.GetComponent<Puzzle_Piece>();
            AHHH.Set();
            AHHH.snapped = false;
            slot.isFull = false;
            Colors[i] = null;
        }
    }

    public void CheckPuzzle()
    {
        for (int i = 0; i < 5; i++)
        {
            GameObject x = Colors[i];
            GameObject y = Spots[i];
            if(x == null)
            {
                Puzzle_Slots temporarySlot = y.GetComponent<Puzzle_Slots>();
                temporarySlot.ChangeColor(0);
                continue;
            }
            Puzzle_Piece tempPiece = x.GetComponent<Puzzle_Piece>();
            Puzzle_Slots tempySlot = y.GetComponent<Puzzle_Slots>();
            if(tempPiece.color == tempySlot.CorrectColor)
            {
                tempySlot.ChangeColor(1);
            }
            else
            {
                for(int j = 0; j < 5; j++)
                {
                    GameObject z = Spots[j];
                    Puzzle_Slots tempSpot = z.GetComponent<Puzzle_Slots>();
                    if(tempPiece.color == tempSpot.CorrectColor)
                    {
                        tempySlot.ChangeColor(2);
                        break;
                    }
                    if(j == 4)
                    {
                        tempySlot.ChangeColor(0);
                    }


                }
            }

            
        }
        for(int k = 0; k < 5; k++)
        {
            GameObject anotherOne = Spots[k];
            Puzzle_Slots anotherSlot = anotherOne.GetComponent<Puzzle_Slots>();
            if(!anotherSlot.colorCheck()) break;
            else
            {
                if(k == 4)
                {
                    player hotFix = player.GetComponent<player>();
                    hotFix.hasKey = true;
                    textbox.text = "You got the key already!";
                    

                    BackToGame();
                    
  
                }
            }
            
        }


    }
}
