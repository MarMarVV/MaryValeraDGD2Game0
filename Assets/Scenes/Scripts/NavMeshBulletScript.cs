using UnityEngine;
using UnityEngine.AI;

public class NavMeshBulletScript : MonoBehaviour
{
    public NavMeshAgent bullet;
    public Transform whereto;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        bullet.SetDestination(whereto.position);
    }
}
