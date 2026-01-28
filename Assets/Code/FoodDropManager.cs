using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
public class FoodDropManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject racky_temp; 
    [SerializeField] private GameObject Scenario; 
    [SerializeField] private GameObject FoodPrefab; 
    public int  puntos = 0;
    public float speed = 5f;
    public float spawnRangeX = 2.0f;
    public float dropInterval = 1.0f;
    private float timer;
    private Rigidbody rb;

    void Start()
    {   
        Vector3 p = Scenario.transform.position;
        Vector3 targetPos = new Vector3(p.x, p.y - 3.30f, p.z - 1f);
        rb = racky_temp.GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = false; 
        rb.mass = 0f;
        rb.position = targetPos;
    }

    void Update()
    {
        int x = 0;
        if(Keyboard.current.aKey.isPressed)
        {
            x = -1;
        }
        else if(Keyboard.current.dKey.isPressed)
        {
            x = 1;
        }
        Vector3 dir = new Vector3(x, 0f, 0f).normalized;
        racky_temp.transform.position += dir * speed * Time.deltaTime;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            SpawnFood();
            timer = dropInterval;
        }

    }
    void SpawnFood()
    {


        Vector3 spawnPos = Scenario.transform.position + new Vector3(Random.Range(-spawnRangeX, spawnRangeX), 3.30f, -1f);

        Instantiate(FoodPrefab, spawnPos, Quaternion.identity);
    }
}
