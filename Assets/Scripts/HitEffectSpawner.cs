using UnityEngine;

public static class HitEffectSpawner
{
    public static void PlayCoinCollect(Vector3 position)
    {
        SpawnBurst(position, new Color(1f, 0.88f, 0.2f), 14, 3f, 0.18f, 0.45f);
        CrashLightFlash.Spawn(
            position,
            new Color(1f, 0.9f, 0.35f),
            intensity: 5f,
            lightRange: 6f,
            duration: 0.25f
        );
    }

    public static void PlayLifeCollect(Vector3 position)
    {
        SpawnBurst(position, new Color(1f, 0.25f, 0.35f), 16, 3.2f, 0.2f, 0.5f);
        CrashLightFlash.Spawn(
            position,
            new Color(1f, 0.35f, 0.45f),
            intensity: 6f,
            lightRange: 7f,
            duration: 0.35f
        );
    }

    public static void PlayBorderHit(Vector3 position)
    {
        CrashLightFlash.Spawn(
            position,
            new Color(1f, 0.9f, 0.35f),
            intensity: 8f,
            lightRange: 12f,
            duration: 0.45f
        );
    }

    public static void PlayCrashHit(Vector3 position)
    {
        CrashLightFlash.Spawn(
            position,
            new Color(1f, 0.45f, 0.1f),
            intensity: 18f,
            lightRange: 22f,
            duration: 0.9f
        );
        CrashLightFlash.Spawn(
            position + Vector3.up * 0.5f,
            new Color(1f, 0.95f, 0.75f),
            intensity: 10f,
            lightRange: 14f,
            duration: 0.35f
        );
    }

    static void SpawnBurst(Vector3 position, Color color, int count, float speed, float size, float lifetime)
    {
        GameObject effectObject = new GameObject("HitEffect");
        effectObject.transform.position = position;

        ParticleSystem particles = effectObject.AddComponent<ParticleSystem>();
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule main = particles.main;
        main.duration = lifetime;
        main.loop = false;
        main.startLifetime = lifetime;
        main.startSpeed = speed;
        main.startSize = size;
        main.startColor = color;
        main.maxParticles = count;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.playOnAwake = false;
        main.stopAction = ParticleSystemStopAction.None;

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

        ParticleSystem.ShapeModule shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.35f;

        ParticleSystemRenderer renderer = effectObject.GetComponent<ParticleSystemRenderer>();
        renderer.material = new Material(Shader.Find("Particles/Standard Unlit"));

        particles.Play();
        Object.Destroy(effectObject, lifetime + 0.5f);
    }
}
