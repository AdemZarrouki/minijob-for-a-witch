using System.Collections;
using System.Collections.Generic;
using RPGM.Core;
using RPGM.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Meldung : MonoBehaviour
{
    public string textLabel;

    public float index;

    public void Erfolgsmeldung()
    {
        SceneManager.LoadScene(2);
    }

    public void Scheiternsmeldung()
    {
        SceneManager.LoadScene(3);
    }

    public void GameOver()
    {
        if (index == 2.6)
        {
            if (textLabel == "Ich werde nur Aepfel essen")
            {
                Erfolgsmeldung();
            }
            else
            {
                Scheiternsmeldung();
            }
        }
    }


}
