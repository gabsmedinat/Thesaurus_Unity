using UnityEngine;
using System.Collections;

public class MurDepart : MonoBehaviour
{
    private bool ouvert = false;
    private bool referme = false;
    private float seuilEloignement = 10f;
    private Vector3 posSpawn = new Vector3(30f, 0f, -32f);
    private Vector3 posInitiale;

    void Start()
    {
        posInitiale = transform.position;
        StartCoroutine(OuvrirAuDebut());
    }

    public void Reinitialiser()
    {
        ouvert = false;
        referme = false;
        transform.position = posInitiale;

        Collider col = GetComponent<Collider>();
        if (col) col.isTrigger = true;

        CaseLabyrinthe cas = GetComponent<CaseLabyrinthe>();
        if (cas) cas.typeCase = MazeGenerator.MUR_OUV;

        StartCoroutine(OuvrirAuDebut());
    }

    IEnumerator OuvrirAuDebut()
    {
        Vector3 posDepart = transform.position;
        Vector3 posFin = posDepart + new Vector3(0f, -4f, 0f);
        float duree = 1.5f;
        float temps = 0f;

        while (temps < duree)
        {
            temps += Time.deltaTime;
            transform.position = Vector3.Lerp(posDepart, posFin, temps / duree);
            yield return null;
        }

        transform.position = posFin;
        ouvert = true;
    }

    void Update()
    {
        if (!ouvert || referme) return;

        GameObject joueur = GameObject.FindWithTag("Player");
        if (joueur == null) return;

        float dist = Vector3.Distance(
            new Vector3(joueur.transform.position.x, 0f, joueur.transform.position.z),
            posSpawn
        );

        if (dist > seuilEloignement)
        {
            referme = true;
            StartCoroutine(RemonterMur());
        }
    }

    IEnumerator RemonterMur()
    {
        Vector3 posDepart = transform.position;
        Vector3 posFin = posInitiale;
        float duree = 1.5f;
        float temps = 0f;

        while (temps < duree)
        {
            temps += Time.deltaTime;
            transform.position = Vector3.Lerp(posDepart, posFin, temps / duree);
            yield return null;
        }

        transform.position = posFin;

        // Rendre solide et non ouvrable
        Collider col = GetComponent<Collider>();
        if (col) col.isTrigger = false;

        CaseLabyrinthe cas = GetComponent<CaseLabyrinthe>();
        if (cas) cas.typeCase = MazeGenerator.MUR_NOOUV;
    }
}