using UnityEngine;
using System.Collections;

public class OuvreurManager : MonoBehaviour
{
    public AudioClip sonOuvreur;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.O))
            TenterOuverture();
    }

    void TenterOuverture()
    {
        if (GameManager.Instance.nbrOuvreurs <= 0) return;
        if (GameManager.Instance.score < 50) return;

        Ray ray = new Ray(transform.position, transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, 3f))
        {
            CaseLabyrinthe cas = hit.collider.GetComponent<CaseLabyrinthe>();
            if (cas != null && cas.typeCase == MazeGenerator.MUR_OUV)
            {
                GameManager.Instance.nbrOuvreurs--;
                GameManager.Instance.score -= 50;

                if (audioSource && sonOuvreur)
                    audioSource.PlayOneShot(sonOuvreur);

                StartCoroutine(DescenteMur(cas.gameObject));
            }
        }
    }

    IEnumerator DescenteMur(GameObject mur)
    {
        float duree = 1.5f;
        float temps = 0f;
        Vector3 posDepart = mur.transform.position;
        Vector3 posFin = posDepart + new Vector3(0f, -4f, 0f);

        while (temps < duree)
        {
            temps += Time.deltaTime;
            mur.transform.position = Vector3.Lerp(posDepart, posFin, temps / duree);
            yield return null;
        }

        mur.SetActive(false);
    }
}