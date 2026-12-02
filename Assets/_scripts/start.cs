using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class start : MonoBehaviour
{
    public void startNow()
    {
        SceneManager.LoadScene("_in_game");
    }
}
