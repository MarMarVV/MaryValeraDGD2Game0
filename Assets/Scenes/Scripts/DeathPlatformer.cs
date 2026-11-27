using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
//When you fall on this platform you die , switch scene to game over.
public class DeathPlatformer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnCollisionEnter(Collision collision){
        Debug.Log("collided with deathplane");
        NextScene();
    }
    void NextScene(){
        Debug.Log("SceneLoaded!");
        SceneManager.LoadScene("GameOver");
    }
}
