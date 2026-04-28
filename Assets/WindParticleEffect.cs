using UnityEngine;

public class WindParticleEffect : MonoBehaviour
{
    [Header("Particle Settings")]
    public float areaSize = 80f;
    public float particleSpeed = 10f;
    public int particleCount = 400;
    public float particleSize = 0.4f;
    public Color particleColor = new Color(1f, 1f, 1f, 0.25f);
    public float heightAboveWater = 1.5f;

    private ParticleSystem windParticles;
    private WindSystem windSystem;
    private Transform shipTransform;
    private float currentWindAngle = 0f;

    void Start()
    {
        windSystem = FindFirstObjectByType<WindSystem>();
        ShipController ship = FindFirstObjectByType<ShipController>();
        if (ship != null) shipTransform = ship.transform;

        BuildParticleEffect();
        WindSystem.OnWindChanged += UpdateWindDirection;

        if (windSystem != null)
            currentWindAngle = windSystem.GetCurrentWindAngle();
    }

    void OnDestroy()
    {
        WindSystem.OnWindChanged -= UpdateWindDirection;
    }

    void Update()
    {
        // Follow the ship
        if (shipTransform != null)
        {
            transform.position = new Vector3(
                shipTransform.position.x,
                heightAboveWater,
                shipTransform.position.z
            );
        }
    }

    void BuildParticleEffect()
    {
        windParticles = gameObject.AddComponent<ParticleSystem>();

        var main = windParticles.main;
        main.loop = true;
        main.startLifetime = areaSize / particleSpeed;
        main.startSpeed = particleSpeed;
        main.startSize = particleSize;
        main.startColor = particleColor;
        main.maxParticles = particleCount;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = windParticles.emission;
        emission.rateOverTime = particleCount / (areaSize / particleSpeed);

        var shape = windParticles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(areaSize, 0.5f, areaSize * 1.5f);
        shape.position = new Vector3(0f, 0f, areaSize * 0.25f);

        var renderer = windParticles.GetComponent<ParticleSystemRenderer>();
        renderer.material = new Material(Shader.Find("Particles/Standard Unlit"));
        renderer.material.color = particleColor;

        UpdateWindDirection(currentWindAngle);
        windParticles.Play();
    }

    void UpdateWindDirection(float angle)
    {
        currentWindAngle = angle;
        if (windParticles == null) return;

        float radians = angle * Mathf.Deg2Rad;
        Vector3 windDir = new Vector3(Mathf.Sin(radians), 0f, Mathf.Cos(radians));
        transform.rotation = Quaternion.LookRotation(windDir);
    }
}