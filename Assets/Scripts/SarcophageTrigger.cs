using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SarcophageTrigger : MonoBehaviour
{
    private bool declenche = false;
    [Header("Son")]
    public AudioClip sonSarcophage;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        transform.localScale = new Vector3(1f, 3f, 0.5f);
        transform.position = new Vector3(999f, 999f, 999f); // position hors champ en attendant
        Invoke("PlacerAleatoire", 0.5f);
    }

    public void PlacerAleatoire()
    {
        int[,] dedale = MazeGenerator.dedaleStatic;
        float cellSize = MazeGenerator.cellSizeStatic;

        if (dedale == null || cellSize == 0) return;

        List<Vector3> casesVides = new List<Vector3>();

        for (int row = 1; row < dedale.GetLength(0) - 1; row++)
        {
            for (int col = 1; col < dedale.GetLength(1) - 1; col++)
            {
                if (dedale[row, col] != MazeGenerator.VIDE) continue;

                float dr = row - 16;
                float dc = col - 15;
                if (dr * dr + dc * dc < 36) continue;

                if (col >= 13 && col <= 17 && row >= 10 && row <= 20) continue;

                if (row >= 13 && row <= 17 && col >= 13 && col <= 17) continue;

                casesVides.Add(new Vector3(col * cellSize, 0f, -row * cellSize));
            }
        }

        if (casesVides.Count == 0) return;

        Vector3 pos = casesVides[Random.Range(0, casesVides.Count)];
        transform.position = pos;
    }

    void Update()
    {
        if (declenche) return;

        GameObject joueur = GameObject.FindWithTag("Player");
        if (joueur == null) return;

        float dist = Vector3.Distance(
            new Vector3(transform.position.x, 0f, transform.position.z),
            new Vector3(joueur.transform.position.x, 0f, joueur.transform.position.z)
        );

        if (dist < 2f)
        {
            declenche = true;
            GameManager.Instance.score += 10 * GameManager.Instance.tempsRestant;
            StartCoroutine(AnimationSarcophage());
        }
    }

    IEnumerator AnimationSarcophage()
    {
        if (audioSource && sonSarcophage)           
            audioSource.PlayOneShot(sonSarcophage);

        GameObject joueur = GameObject.FindWithTag("Player");
        CharacterController cc = joueur.GetComponent<CharacterController>();
        PlayerController pc = joueur.GetComponent<PlayerController>();
        Transform cam = joueur.transform;

        cc.enabled = false;
        pc.enabled = false;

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

        Vector3 posSpawn = new Vector3(30f, 0f, -32f);
        cam.position = new Vector3(posSpawn.x, 40f, posSpawn.z);
        cam.rotation = Quaternion.Euler(90f, 0f, 0f);

        yield return new WaitForSeconds(0.5f);

        float dureeDescente = 3f;
        temps = 0f;

        while (temps < dureeDescente)
        {
            temps += Time.deltaTime;
            float y = Mathf.Lerp(40f, 0f, temps / dureeDescente);
            cam.position = new Vector3(posSpawn.x, y, posSpawn.z);
            yield return null;
        }

        cam.position = posSpawn;
        cam.rotation = Quaternion.Euler(0f, 180f, 0f);
        cc.enabled = true;
        pc.enabled = true;

        GameManager.Instance.NiveauSuivant();
        declenche = false;
    }
}