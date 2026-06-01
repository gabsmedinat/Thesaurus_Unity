using UnityEngine;

public static class FormesTeleporteur
{
    public static Mesh CreerPyramide()
    {
        Mesh mesh = new Mesh();

        Vector3[] vertices = new Vector3[]
        {
            new Vector3(-0.5f, 0f, -0.5f),
            new Vector3( 0.5f, 0f, -0.5f),
            new Vector3( 0.5f, 0f,  0.5f),
            new Vector3(-0.5f, 0f,  0.5f),
            new Vector3(0f, 1f, 0f)
        };

        Vector2[] uv = new Vector2[]
        {
            new Vector2(0f,   0f),
            new Vector2(1f,   0f),
            new Vector2(1f,   1f),
            new Vector2(0f,   1f),
            new Vector2(0.5f, 0.5f),
        };

        int[] triangles = new int[]
        {
            0, 2, 1,
            0, 3, 2,
            0, 1, 4,
            1, 2, 4,
            2, 3, 4,
            3, 0, 4
        };

        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        return mesh;
    }

    public static Mesh CreerLosange()
    {
        Mesh mesh = new Mesh();
        Vector3[] vertices = new Vector3[]
        {
            new Vector3(0f,  1f, 0f),
            new Vector3(0f, -1f, 0f),
            new Vector3(-1f, 0f, 0f),
            new Vector3( 1f, 0f, 0f),
            new Vector3(0f, 0f, -1f),
            new Vector3(0f, 0f,  1f),
        };


        Vector2[] uv = new Vector2[]
        {
            new Vector2(0.5f, 1f),
            new Vector2(0.5f, 0f),
            new Vector2(0f, 0.5f),
            new Vector2(1f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
        };

        int[] triangles = new int[]
        {
            0, 4, 3,
            0, 3, 5,
            0, 5, 2,
            0, 2, 4,
            1, 3, 4,
            1, 5, 3,
            1, 2, 5,
            1, 4, 2
        };

        mesh.vertices = vertices;
        mesh.uv = uv;  // ← ligne ajoutée
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        return mesh;
    }
}