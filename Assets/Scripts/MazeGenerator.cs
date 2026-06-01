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

    [Header("Mat�riaux")]
    public Material matMurOuv;
    public Material matMurNoOuv;
    public Material matMurExterieur;
    public Material matSol;
    public Material matTransporteur;
    public Material matRecepteur;
    public Material matSarcophage;
    public Material matFleche;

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

    void Awake()
    {
        cellSizeStatic = cellSize;
        dedaleStatic = dedale;
        GenererLabyrinthe();
    }

    void GenererLabyrinthe()
    {
        int rows = dedale.GetLength(0);
        int cols = dedale.GetLength(1);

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

                if (row == 17 && col == 15)
                    cube.AddComponent<MurDepart>();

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
        GameObject obj = new GameObject($"Fleche_{row}_{col}");
        obj.transform.SetParent(this.transform);
        obj.transform.position = new Vector3(x, 0.5f, z);
        obj.transform.localScale = new Vector3(cellSize * 0.8f, cellSize * 0.8f, cellSize * 0.8f);

        MeshFilter mf = obj.AddComponent<MeshFilter>();
        mf.mesh = FormeFleche.CreerFleche3D();

        MeshRenderer mr = obj.AddComponent<MeshRenderer>();

        if (matFleche != null)
            mr.material = matFleche;
        else
        {
            mr.material = new Material(Shader.Find("Standard"));
            mr.material.color = new Color(0.2f, 0.6f, 1.0f); // fallback bleu
        }

        BoxCollider bc = obj.AddComponent<BoxCollider>();
        bc.size = new Vector3(1f, 1f, 1f);

        CaseLabyrinthe cl = obj.AddComponent<CaseLabyrinthe>();
        cl.typeCase = FLECHE;

        obj.AddComponent<FlecheDirectionnelle>();
    }

    public static GameObject CreerTransporteur(Vector3 position, float cellSize, Material mat)
    {
        GameObject obj = new GameObject("Transporteur");
        obj.transform.position = position;
        obj.transform.localScale = new Vector3(cellSize * 0.6f, cellSize * 0.8f, cellSize * 0.6f);

        MeshFilter mf = obj.AddComponent<MeshFilter>();
        mf.mesh = FormesTeleporteur.CreerPyramide();

        MeshRenderer mr = obj.AddComponent<MeshRenderer>();
        if (mat) mr.material = mat;
        else
        {
            mr.material = new Material(Shader.Find("Standard"));
            mr.material.color = new Color(0.8f, 0.2f, 0.8f);
        }

        BoxCollider bc = obj.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.size = new Vector3(1f, 2f, 1f);

        CaseLabyrinthe cl = obj.AddComponent<CaseLabyrinthe>();
        cl.typeCase = TRANSPORTEUR;

        Rotateur rot = obj.AddComponent<Rotateur>();
        rot.vitesseRotation = new Vector3(0f, 90f, 0f);
        rot.flotter = true;

        return obj;
    }

    public static GameObject CreerRecepteur(Vector3 position, float cellSize, Material mat)
    {
        GameObject obj = new GameObject("Recepteur");
        obj.transform.position = position;
        obj.transform.localScale = new Vector3(cellSize * 0.4f, cellSize * 0.4f, cellSize * 0.4f);

        MeshFilter mf = obj.AddComponent<MeshFilter>();
        mf.mesh = FormesTeleporteur.CreerLosange();

        MeshRenderer mr = obj.AddComponent<MeshRenderer>();
        if (mat) mr.material = mat;
        else
        {
            mr.material = new Material(Shader.Find("Standard"));
            mr.material.color = new Color(1.0f, 0.4f, 0.0f);
        }

        CaseLabyrinthe cl = obj.AddComponent<CaseLabyrinthe>();
        cl.typeCase = RECEPTEUR;

        Rotateur rot = obj.AddComponent<Rotateur>();
        rot.vitesseRotation = new Vector3(90f, 90f, 0f);
        rot.flotter = true;

        return obj;
    }
}