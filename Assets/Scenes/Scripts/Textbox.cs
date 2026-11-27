using UnityEngine;
//When you start theres a textbox telling you what you need to do.
//Meant to be called once!
public class Textbox : MonoBehaviour
{
    public string[] IntroText = new string[6];
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        IntroText[0] = "Hello player";
        IntroText[1] = "In this game you will be expected to avoid incoming objects.";
        IntroText[2] = "You will have 60 seconds. Upon completetion you will see a 'You win' text.";
        IntroText[3] = "If you fail you will have to run this simulation again.";
        IntroText[4] = "Good Luck";
        IntroText[5] = "Use WASD to control your player at the center of the screen. Click shift to dash.";
        
       //string.Empty 
    }

    // Update is called once per frame
    void Update()
    {
        //gameObject.SetActive(false);
    }
}
