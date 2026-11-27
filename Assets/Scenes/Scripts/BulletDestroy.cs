using UnityEngine;

public class BulletDestroy : MonoBehaviour
{
    void Update(){
    }
   void OnCollisionEnter(Collision collision){
        if(collision.gameObject.CompareTag("Player")){
            Debug.Log("bulletDestroyed");
            Destroy(gameObject);
        }
    }
}
