using UnityEngine;

public class Labyrinthe : MonoBehaviour
{
    [Header("Paramètres de génération")]
    [Tooltip("Glisser ici le Prefab du cube:")]
    public GameObject prefabMur;

    [Tooltip("Taille du bloc en unités cube (ex: 1 = 1^3).")]
    public float tailleBloc = 1f;

    private void Start()
    {
        // 1. VOICI LA LIGNE POUR INSTANCIER TON NIVEAU :
        Niveau monNiveau = new Niveau();

        // 2. On lance la construction avec la matrice qu'il contient
        Construire(monNiveau.MatriceCarte);
    }
    public void Construire(int[,] matriceNiveau)
    {
        // Récupérer les dimensions de la matrice
        int largeurX = matriceNiveau.GetLength(0);
        int profondeurZ = matriceNiveau.GetLength(1);

        // Parcourir chaque case de la matrice
        for (int x = 0; x < largeurX; x++)
        {
            for (int z = 0; z < profondeurZ; z++)
            {
                // Si la case contient un mur (valeur 1)
                
                if (matriceNiveau[x, z] != 0 )
                {
                    // 1. Calculer la position dans le monde 3D
                    Vector3 positionMur = new Vector3(x * tailleBloc, 0f, z * tailleBloc);

                    // 2. Instancier le Prefab à cette position, sans rotation (Quaternion.identity)
                    GameObject nouveauMur = Instantiate(prefabMur, positionMur, Quaternion.identity);

                    // 3. Optionnel : Mettre le nouveau mur en "enfant" de l'objet Labyrinthe 
                    // pour garder la hiérarchie Unity propre
                    nouveauMur.transform.parent = this.transform;
                }
            }
        }
    }
}