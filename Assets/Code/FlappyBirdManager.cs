using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class FlappyBirdManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject racky_temp;
    [SerializeField] private GameObject Scenario;
    [SerializeField] private GameObject PilarsPrefab;

    [Header("Bird")]
    public float flapStrength = 6.5f;
    public float maxUpSpeed = 8f;
    public float maxDownSpeed = -10f;

    [Header("Pillars")]
    public float pillarSpeed = 3.0f;
    public float spawnDistanceX = 6.0f;
    public float spawnRangeY = 2.0f;          // antes spawnRangeX, esto realmente es Y
    public float dropInterval = 1.5f;
    public float destroyXOffset = 8.0f;
    public float pillarCenterYOffset = 0f;    // corrige pivote raro del prefab si hace falta

    private float timer;
    private Rigidbody rb;
    private bool flapRequested;

    private readonly List<GameObject> spawnedPillars = new List<GameObject>();

    void Start()
    {
        Vector3 p = Scenario.transform.position;

        // Manteniendo tu offset relativo al escenario
        Vector3 birdStart = new Vector3(p.x, p.y - 3.30f, p.z - 1f);

        rb = racky_temp.GetComponent<Rigidbody>();
        rb.useGravity = true;
        rb.isKinematic = false;

        // Plano de juego
        rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
        rb.constraints |= RigidbodyConstraints.FreezePositionX; // Flappy típico

        racky_temp.transform.position = birdStart;

        timer = dropInterval;
    }

    void Update()
    {
        // Input (registramos y aplicamos en FixedUpdate)
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            flapRequested = true;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            SpawnPillars();
            timer = dropInterval;
        }

        MoveAndCleanupPillars();
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        // Flap con física estable
        if (flapRequested)
        {
            flapRequested = false;

            // Unity 6 tiene linearVelocity; si te da problemas, cambia a rb.velocity
            Vector3 v = rb.linearVelocity;
            v.y = 0f;
            rb.linearVelocity = v;

            rb.AddForce(Vector3.up * flapStrength, ForceMode.VelocityChange);
        }

        // Limitar velocidad vertical para que no "se vaya al infinito"
        Vector3 vel = rb.linearVelocity;
        vel.y = Mathf.Clamp(vel.y, maxDownSpeed, maxUpSpeed);
        rb.linearVelocity = vel;
    }

    void SpawnPillars()
    {
        if (PilarsPrefab == null)
        {
            Debug.LogError("No asignaste PilarsPrefab en el Inspector");
            return;
        }

        Vector3 s = Scenario.transform.position;

        // Centro = Scenario.y (esto arregla tu problema de y0)
        float yOffset = Random.Range(-spawnRangeY, spawnRangeY);
        float centerY = s.y + pillarCenterYOffset;

        Vector3 spawnPos = new Vector3(
            s.x + spawnDistanceX,
            centerY + yOffset,
            s.z - 1f
        );

        GameObject pillar = Instantiate(PilarsPrefab, spawnPos, Quaternion.identity);
        spawnedPillars.Add(pillar);

        // Sin empuje por física: kinematic + triggers
        Rigidbody prb = pillar.GetComponent<Rigidbody>();
        if (prb != null)
        {
            prb.useGravity = false;
            prb.isKinematic = true;
        }

        foreach (var col in pillar.GetComponentsInChildren<Collider>())
            col.isTrigger = true;
    }

    void MoveAndCleanupPillars()
    {
        float dx = pillarSpeed * Time.deltaTime;
        float destroyX = Scenario.transform.position.x - destroyXOffset;

        for (int i = spawnedPillars.Count - 1; i >= 0; i--)
        {
            GameObject go = spawnedPillars[i];
            if (go == null)
            {
                spawnedPillars.RemoveAt(i);
                continue;
            }

            go.transform.position += Vector3.left * dx;

            if (go.transform.position.x < destroyX)
            {
                Destroy(go);
                spawnedPillars.RemoveAt(i);
            }
        }
    }
}
