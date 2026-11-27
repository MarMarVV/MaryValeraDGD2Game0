using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;
public class PlayerControlScript : MonoBehaviour
{
    public BulletDestroy BD;
    public GameObject Textbox;
    public Textbox Lines;
    public TextMeshProUGUI text;
    public TextMeshProUGUI Hits;
    public int Index = 0;
    public float Speed = 0.15f;
    public float Timer = 0.0f;
    public float Dash = 0;
    public int inUse = 0;
    public int Count = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Count == 3){
        SceneManager.LoadScene("GameOver");    
        }
        Hits.text = ("Hits: " + Count);
        /*
        Timer -= Time.deltaTime;
        Debug.Log(Timer);
        if(Timer > 0.0f){
            Speed = 0.3f;
            Timer = 3.0f;
        }
        Double Dash will be for the next game.
        */
        transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        //Goal to swap between object behavior. When shift click the travel margin increases to 0.25
        if(Keyboard.current.wKey.isPressed){
            transform.position = new Vector3(transform.position.x,transform.position.y,transform.position.z + Speed);
        }
        if(Keyboard.current.sKey.isPressed){
            transform.position = new Vector3(transform.position.x,transform.position.y,transform.position.z - Speed);
        }
        if(Keyboard.current.aKey.isPressed){
            transform.position = new Vector3(transform.position.x - Speed,transform.position.y,transform.position.z);
        }
        if(Keyboard.current.dKey.isPressed){
            transform.position = new Vector3(transform.position.x + Speed,transform.position.y,transform.position.z);
        }
        //Restrict to key press 2-3 times.
        if(Keyboard.current.spaceKey.isPressed){
            transform.position = new Vector3(transform.position.x,transform.position.y + Speed,transform.position.z);
        }
        if(Mouse.current.leftButton.wasPressedThisFrame){
             NextText();
           // CharArrayFunction();
        }
        
    }
    void NextText(){  
        if(Index < Lines.IntroText.Length){
        text.text = Lines.IntroText[Index];
        Debug.Log(Lines.IntroText[Index]);
        } else {
        Textbox.SetActive(false);
        inUse = 1;
        }
        Index += 1;  
    }
     void OnCollisionEnter(Collision collision){
        if(collision.gameObject.CompareTag("Bullets")){
            Count++; 
        }
    }
}
    