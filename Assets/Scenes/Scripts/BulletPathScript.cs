using UnityEngine;

public class BulletPathScript : MonoBehaviour
{
    public GameObject Bullet;
    public float RandomX;
    public float RandomY;
    public float RandomZ;
    public float RandomAmp;
    public float RandomPosition;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RandomX = Random.Range(0f,10f);
        RandomY = Random.Range(500f,1000f);
        RandomZ = Random.Range(-15f,6f);
        RandomAmp = Random.Range(0f,1f);
        RandomPosition = Random.Range(-20f,20f);

    }

    // Update is called once per frame
    void Update()
    {
        if(RandomPosition > 0){
            RandomX = -RandomX;
        }
        //Degree to radians
        //Time.time => Time elapsed since game started. Most important scales! 
        //Time.deltaTime => time since last in game frame.
        //Mathf.Sin(frequency(aka speed between amp)), * amp!
        //new Vector3(Starting pos + Speed*TimeScale, Starting pos +SinWave, 0)
        transform.position = new Vector3(RandomPosition + RandomX* Time.time,22f+Mathf.Sin((RandomY*Mathf.Deg2Rad)*Time.time)*RandomAmp,RandomZ);
    }
}
