using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndManager : MonoBehaviour
{
    public string nextLevel;
    public string againLevel;
    public string exitLevel;

    public void NextLevel()
    {
        Debug.Log("1");
        SceneManager.LoadScene(nextLevel);
    }

    public void AgainLevel()
    {
        Debug.Log("2");
        SceneManager.LoadScene(againLevel);
    }

    public void ExitLevel()
    {
        Debug.Log("3");
        SceneManager.LoadScene(exitLevel);
    }
}
