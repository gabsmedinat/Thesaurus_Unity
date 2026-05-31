using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SarcophageTrigger : MonoBehaviour
{
    private bool declenche = false;

    void Start()
    {
        transform.localScale = new Vector3(1f, 3f, 0.5f);
        PlacerAleatoire();
    }

    public void PlacerAleatoire()
    {
        int[,] dedale = MazeGenerator.dedaleStatic;
        float cellSize = MazeGenerator.cellSizeStatic;

        if (dedale == null) return;

        int spawnRow = 16, spawnCol = 15;
        float rayonExclusion = 3f;

        List<Vector3> casesVides = new List<Vector3>();

        for (int row = 1; row < dedale.GetLength(0) - 1; row++)
        {
            for (int col = 1; col < dedale.GetLength(1) - 1; col++)
            {
                if (dedale[row, col] != MazeGenerator.VIDE) continue;

                float dr = row - spawnRow;
                float dc = col - spawnCol;
                if (dr * dr + dc * dc < rayonExclusion * rayonExclusion) continue;

                float x = col * cellSize;
                float z = -row * cellSize;
                casesVides.Add(new Vector3(x, 1.5f, z));
            }
        }

        if (casesVides.Count == 0) return;
        Vector3 pos = casesVides[Random.Range(0, casesVides.Count)];
        transform.position = pos;

        Collider col2 = GetComponent<Collider>();
        if (col2) col2.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (declenche) return;
        if (!other.CompareTag("Player")) return;

        declenche = true;
        GameManager.Instance.score += 10 * GameManager.Instance.tempsRestant;
        StartCoroutine(AnimationSarcophage());
    }

    IEnumerator AnimationSarcophage()
    {
        GameObject joueur = GameObject.FindWithTag("Player");
        CharacterController cc = joueur.GetComponent<CharacterController>();
        PlayerController pc = joueur.GetComponent<PlayerController>();
        Transform cam = joueur.transform;

        cc.enabled = false;
        pc.enabled = false;

        // Phase 1 : zoom vers le sarcophage
        float dureeZoom = 1.5f;
        float temps = 0f;
        Vector3 posDepart = cam.position;
        Vector3 posSarco = new Vector3(transform.position.x, 0f, transform.position.z);

        while (temps < dureeZoom)
        {
            temps += Time.deltaTime;
            cam.position = Vector3.Lerp(posDepart, posSarco, temps / dureeZoom);
            cam.LookAt(transform.position);
            yield return null;
        }

        // Phase 2 : téléporter en vue aérienne au spawn
        Vector3 posSpawn = new Vector3(30f, 0f, -32f);
        cam.position = new Vector3(posSpawn.x, 40f, posSpawn.z);
        cam.rotation = Quaternion.Euler(90f, 0f, 0f);

        yield return new WaitForSeconds(0.5f);

        // Phase 3 : descente progressive
        float dureeDescente = 3f;
        temps = 0f;

        while (temps < dureeDescente)
        {
            temps += Time.deltaTime;
            float y = Mathf.Lerp(40f, 0f, temps / dureeDescente);
            cam.position = new Vector3(posSpawn.x, y, posSpawn.z);
            yield return null;
        }

        // Phase 4 : replacer au spawn, réactiver contrôles
        cam.position = posSpawn;
        cam.rotation = Quaternion.Euler(0f, 180f, 0f);
        cc.enabled = true;
        pc.enabled = true;

        GameManager.Instance.NiveauSuivant();
        declenche = false;
        PlacerAleatoire();
    }
}