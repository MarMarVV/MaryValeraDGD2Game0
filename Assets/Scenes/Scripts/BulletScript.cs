using UnityEngine;
using System.Collections;

public class BulletScript : MonoBehaviour
{
    public PlayerControlScript textbox;
    public GameObject PreFabBullet;
    public GameObject Bullets;
    public Vector3 StartingPos;
    //public Rigidbody bullet;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       StartingPos = new Vector3(0f,30f,0f);
      // if(textbox.inUse == 1){
         SpawnBullets();
      // }
    }

    // Update is called once per frame
    void Update()
    {
    }
    void SpawnBullets(){
       for(int i = 0; i < 10; i++){
       
       Bullets = Instantiate(PreFabBullet,StartingPos, Quaternion.identity);
       Debug.Log("SpawnedBullet");
        }
    }
}
