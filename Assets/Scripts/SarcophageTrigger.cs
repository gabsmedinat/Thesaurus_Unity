using UnityEngine;
using System.Collections;

public class SarcophageTrigger : MonoBehaviour
{
    private bool declenche = false;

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
        // Fondu noir
        yield return new WaitForSeconds(1f);

        GameManager.Instance.NiveauSuivant();

        // Replacer le joueur au spawn
        GameObject joueur = GameObject.FindWithTag("Player");
        if (joueur) joueur.transform.position = new Vector3(30f, 0f, -32f);

        declenche = false;
    }
}