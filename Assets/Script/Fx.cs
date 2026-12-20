using UnityEngine;

public static class Fx
{
    static Material mat;

    public static void Burst(Vector3 pos, Color color)
    {
        if (mat == null)
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null) return;
            mat = new Material(shader);
        }

        var go = new GameObject("Burst");
        go.transform.position = pos;
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = 0.3f;
        main.loop = false;
        main.startLifetime = 0.45f;
        main.startSpeed = 4f;
        main.startSize = 0.18f;
        main.startColor = color;
        main.gravityModifier = 1.5f;

        var em = ps.emission;
        em.rateOverTime = 0;
        em.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 12) });

        var shp = ps.shape;
        shp.shapeType = ParticleSystemShapeType.Circle;
        shp.radius = 0.1f;

        var r = go.GetComponent<ParticleSystemRenderer>();
        r.material = mat;
        r.sortingOrder = 20;

        ps.Play();
        Object.Destroy(go, 1f);
    }
}