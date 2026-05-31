using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    public const int VIDE         = 0;
    public const int MUR_OUV      = 1;
    public const int MUR_NOOUV    = 2;
    public const int TRESOR       = 3;
    public const int FLECHE       = 4;
    public const int TRANSPORTEUR = 5;
    public const int RECEPTEUR    = 6;
    public const int MUR_EXTERIEUR= 7;
    public const int SARCOPHAGE   = 8;

    public float cellSize = 2f;

    public static int[,] dedaleStatic;
    public static float cellSizeStatic;

    [Header("Matériaux")]
    public Material matMurOuv;
    public Material matMurNoOuv;
    public Material matMurExterieur;
    public Material matSol;
    public Material matTransporteur;
    public Material matRecepteur;
    public Material matSarcophage;

    private int[,] dedale = new int[,]
    {
        {7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7},
        {7,0,0,0,0,0,0,0,4,0,0,0,0,0,0,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,7},
        {7,0,1,1,1,1,1,1,0,1,1,1,1,1,0,1,0,1,1,1,1,1,0,1,1,1,1,1,1,0,7},
        {7,6,0,0,0,0,0,0,4,1,0,0,0,1,0,1,0,1,0,0,0,1,0,0,0,0,0,0,0,0,7},
        {7,1,1,1,1,1,1,1,0,1,1,0,1,1,0,1,0,1,1,0,1,1,0,1,1,1,1,1,1,1,7},
        {7,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,7},
        {7,1,1,1,0,1,1,1,0,1,0,1,1,1,0,1,0,1,1,1,0,1,0,1,1,1,0,1,1,1,7},
        {7,0,0,0,0,0,0,0,0,1,0,1,0,1,0,1,0,1,0,1,0,1,0,0,0,0,0,0,0,0,7},
        {7,1,1,1,0,1,1,1,0,1,0,1,0,1,0,1,0,1,0,1,0,1,0,1,1,1,0,1,1,1,7},
        {7,0,0,0,0,0,0,0,0,1,0,1,0,1,0,1,0,1,0,1,0,1,0,0,0,0,0,0,0,0,7},
        {7,0,1,1,1,1,1,1,0,1,0,1,0,1,0,1,0,1,0,1,0,1,0,1,1,1,1,1,1,0,7},
        {7,0,0,0,0,0,0,1,0,1,1,1,0,1,0,1,0,1,0,1,1,1,0,1,0,0,0,0,0,0,7},
        {7,1,1,1,1,1,0,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,0,1,1,1,1,1,7},
        {7,0,0,0,0,0,0,1,0,1,1,1,0,2,2,2,2,2,0,1,1,1,0,1,0,0,0,0,0,0,7},
        {7,0,1,1,1,1,1,1,0,1,0,1,0,2,0,0,0,2,0,1,0,1,0,1,1,1,1,1,1,0,7},
        {7,0,0,0,0,0,0,0,0,1,0,1,0,2,0,0,0,2,0,1,0,1,0,0,0,0,0,0,0,0,7},
        {7,1,1,1,1,1,1,1,0,1,0,1,0,2,0,0,0,2,0,1,0,1,0,1,1,1,1,1,1,1,7},
        {7,0,0,0,0,0,0,0,0,1,0,1,0,2,2,1,2,2,0,1,0,1,0,0,0,0,0,0,0,0,7},
        {7,0,1,1,1,1,1,1,0,1,0,1,0,0,0,0,0,0,0,1,0,1,0,1,1,1,1,1,1,0,7},
        {7,0,1,0,0,0,0,0,0,1,0,1,1,1,1,0,1,1,1,1,0,1,0,0,0,0,0,0,1,0,7},
        {7,0,1,0,1,1,1,1,0,1,0,0,0,0,1,0,1,0,0,0,0,1,0,1,1,1,1,0,1,0,7},
        {7,0,1,0,1,0,0,0,0,1,0,1,0,0,1,0,1,0,0,1,0,1,0,0,0,0,1,0,1,0,7},
        {7,0,1,0,1,1,1,1,0,1,0,1,0,1,1,0,1,1,0,1,0,1,0,1,1,1,1,0,1,0,7},
        {7,0,0,0,0,0,0,1,0,1,0,0,0,1,0,0,0,1,0,0,0,1,0,1,0,0,0,0,0,0,7},
        {7,0,1,1,1,1,0,1,0,1,0,1,1,1,0,1,0,1,1,1,0,1,0,1,0,1,1,1,1,0,7},
        {7,0,0,0,0,0,0,1,0,0,0,1,0,0,0,0,0,0,0,1,0,0,0,1,0,0,0,0,0,0,7},
        {7,0,1,0,1,1,0,1,0,1,1,1,0,1,1,0,1,1,0,1,1,1,0,1,0,1,1,0,1,0,7},
        {7,0,1,0,1,0,0,1,0,1,0,0,0,1,0,0,0,1,0,0,0,1,0,1,0,0,1,0,1,0,7},
        {7,1,1,0,1,1,1,1,0,1,0,1,1,1,1,1,1,1,1,1,0,1,0,1,1,1,1,0,1,1,7},
        {7,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,7},
        {7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7}
    };

    void Start()
    {
        GenererLabyrinthe();
    }

    void GenererLabyrinthe()
    {
        int rows = dedale.GetLength(0);
        int cols = dedale.GetLength(1);

        dedaleStatic = dedale;
        cellSizeStatic = cellSize;

        GameObject sol = GameObject.CreatePrimitive(PrimitiveType.Plane);
        sol.name = "Sol";
        sol.transform.position = new Vector3(cols * cellSize / 2f, -1f, -rows * cellSize / 2f);
        sol.transform.localScale = new Vector3(cols * cellSize / 10f, 1f, rows * cellSize / 10f);
        if (matSol) sol.GetComponent<Renderer>().material = matSol;
        else sol.GetComponent<Renderer>().material.color = new Color(0.76f, 0.6f, 0.42f);

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                int type = dedale[row, col];
                if (type == VIDE) continue;

                float x = col * cellSize;
                float z = -row * cellSize;

                if (type == FLECHE)
                {
                    CreerFleche(x, z, row, col);
                    continue;
                }

                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.name = $"Case_{row}_{col}_T{type}";
                cube.transform.SetParent(this.transform);

                CaseLabyrinthe cl = cube.AddComponent<CaseLabyrinthe>();
                cl.typeCase = type;

                if (type == RECEPTEUR || type == TRANSPORTEUR)
                {
                    cube.transform.position = new Vector3(x, -0.9f, z);
                    cube.transform.localScale = new Vector3(cellSize, 0.1f, cellSize);
                }
                else
                {
                    cube.transform.position = new Vector3(x, 0f, z);
                    cube.transform.localScale = new Vector3(cellSize, cellSize * 2f, cellSize);
                }

                Renderer rend = cube.GetComponent<Renderer>();
                Material mat = type switch
                {
                    MUR_OUV       => matMurOuv,
                    MUR_NOOUV     => matMurNoOuv,
                    MUR_EXTERIEUR => matMurExterieur,
                    TRANSPORTEUR  => matTransporteur,
                    RECEPTEUR     => matRecepteur,
                    SARCOPHAGE    => matSarcophage,
                    _             => null
                };

                if (mat != null)
                    rend.material = mat;
                else
                {
                    Color couleur = type switch
                    {
                        TRESOR => new Color(1.0f, 0.85f, 0.0f),
                        _      => Color.white
                    };
                    rend.material.color = couleur;
                }
            }
        }
    }

    void CreerFleche(float x, float z, int row, int col)
    {
        GameObject parent = new GameObject($"Fleche_{row}_{col}");
        parent.transform.SetParent(this.transform);

        GameObject corps = GameObject.CreatePrimitive(PrimitiveType.Cube);
        corps.transform.SetParent(parent.transform);
        corps.transform.position = new Vector3(x, -0.9f, z - cellSize * 0.1f);
        corps.transform.localScale = new Vector3(cellSize * 0.3f, 0.1f, cellSize * 0.6f);
        corps.GetComponent<Renderer>().material.color = new Color(0.2f, 0.6f, 1.0f);
        Destroy(corps.GetComponent<Collider>());

        GameObject pointe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pointe.transform.SetParent(parent.transform);
        pointe.transform.position = new Vector3(x, -0.9f, z + cellSize * 0.25f);
        pointe.transform.localScale = new Vector3(cellSize * 0.7f, 0.1f, cellSize * 0.4f);
        pointe.transform.rotation = Quaternion.Euler(0f, 45f, 0f);
        pointe.GetComponent<Renderer>().material.color = new Color(0.2f, 0.6f, 1.0f);
        Destroy(pointe.GetComponent<Collider>());

        GameObject colliderObj = new GameObject("ColliderFleche");
        colliderObj.transform.SetParent(parent.transform);
        colliderObj.transform.position = new Vector3(x, -0.9f, z);
        BoxCollider bc = colliderObj.AddComponent<BoxCollider>();
        bc.size = new Vector3(cellSize, 0.5f, cellSize);
        CaseLabyrinthe cl = colliderObj.AddComponent<CaseLabyrinthe>();
        cl.typeCase = FLECHE;
    }
}