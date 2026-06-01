using UnityEngine;

public static class FormeFleche
{
    public static Mesh CreerFleche3D()
    {
        Mesh mesh = new Mesh();

        Vector3[] vertices = new Vector3[]
        {
            new Vector3(-0.15f, 0f,   -0.5f),
            new Vector3( 0.15f, 0f,   -0.5f),
            new Vector3( 0.15f, 0f,    0.1f),
            new Vector3(-0.15f, 0f,    0.1f),

            new Vector3(-0.15f, 0.3f, -0.5f),
            new Vector3( 0.15f, 0.3f, -0.5f),
            new Vector3( 0.15f, 0.3f,  0.1f),
            new Vector3(-0.15f, 0.3f,  0.1f),

            new Vector3(-0.4f,  0f,    0.1f),
            new Vector3( 0.4f,  0f,    0.1f),
            new Vector3( 0f,    0f,    0.5f),
            
            new Vector3(-0.4f,  0.3f,  0.1f),
            new Vector3( 0.4f,  0.3f,  0.1f),
            new Vector3( 0f,    0.3f,  0.5f),
        };

        Vector2[] uv = new Vector2[]
        {
            new Vector2(0f,   0f),
            new Vector2(0.3f, 0f),
            new Vector2(0.3f, 0.6f),
            new Vector2(0f,   0.6f),

            new Vector2(0f,   0f),
            new Vector2(0.3f, 0f),
            new Vector2(0.3f, 0.6f),
            new Vector2(0f,   0.6f),

            new Vector2(0f,   0.6f),
            new Vector2(1f,   0.6f),
            new Vector2(0.5f, 1f),

            new Vector2(0f,   0.6f),
            new Vector2(1f,   0.6f),
            new Vector2(0.5f, 1f),
        };

        int[] triangles = new int[]
        {
            0, 2, 1,   0, 3, 2,
            4, 5, 6,   4, 6, 7,
            0, 1, 5,   0, 5, 4,
            2, 3, 7,   2, 7, 6,
            0, 4, 7,   0, 7, 3,
            1, 2, 6,   1, 6, 5,
            8, 10, 9,
            11, 12, 13,
            8,  9, 12,  8, 12, 11,
            9, 10, 13,  9, 13, 12,
            8, 11, 13,  8, 13, 10,
        };

        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        return mesh;
    }
}