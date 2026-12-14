using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class start : MonoBehaviour
{
    public Text texts;
    public void startNow()
    {
        SceneManager.LoadScene("_in_game");
    }

    public void exit()
    {
        texts.enabled = true;
    }
}
