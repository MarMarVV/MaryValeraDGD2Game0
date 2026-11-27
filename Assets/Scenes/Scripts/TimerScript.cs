using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class TimerScript : MonoBehaviour
{
    public float Timer = 60f;
    public int DisplayTimer;
    public TextMeshProUGUI text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        text.text = "Timer: " + DisplayTimer + "s";
        if(Timer > 0){
        Timer = Timer - Time.deltaTime;
        DisplayTimer = Mathf.FloorToInt(Timer);
        //Debug.Log(Timer);
        } else{
            Timer = 0;
        }
        if(Timer == 0){
        SceneManager.LoadScene("GameWon");
        }
    }
}
