using UnityEngine;
using System.Collections.Generic;

public class TeleporteurManager : MonoBehaviour
{
    private bool enTeleportation = false;

    [Header("Son")]
    public AudioClip sonTeleportation;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (enTeleportation) return;

        CaseLabyrinthe[] toutesLesCases = FindObjectsOfType<CaseLabyrinthe>();
        foreach (CaseLabyrinthe cas in toutesLesCases)
        {
            if (cas.typeCase != MazeGenerator.TRANSPORTEUR) continue;

            float dist = Vector3.Distance(
                new Vector3(transform.position.x, 0f, transform.position.z),
                new Vector3(cas.transform.position.x, 0f, cas.transform.position.z)
            );

            if (dist < 1.5f)
            {
                Teleporter();
                return;
            }
        }
    }

    void Teleporter()
    {
        CaseLabyrinthe[] toutesLesCases = FindObjectsOfType<CaseLabyrinthe>();
        List<Vector3> recepteurs = new List<Vector3>();

        foreach (CaseLabyrinthe cas in toutesLesCases)
        {
            if (cas.typeCase == MazeGenerator.RECEPTEUR)
                recepteurs.Add(cas.transform.position);
        }

        if (recepteurs.Count == 0) return;

        if (audioSource && sonTeleportation)            
            audioSource.PlayOneShot(sonTeleportation);  

        enTeleportation = true;
        Vector3 destination = recepteurs[Random.Range(0, recepteurs.Count)];
        CharacterController cc = GetComponent<CharacterController>();
        cc.enabled = false;
        transform.position = new Vector3(destination.x, 0f, destination.z);
        cc.enabled = true;

        Invoke("ReactiverTeleportation", 2f);
    }

    void ReactiverTeleportation()
    {
        enTeleportation = false;
    }
}