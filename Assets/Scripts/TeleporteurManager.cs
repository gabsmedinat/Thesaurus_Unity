using UnityEngine;

public class TeleporteurManager : MonoBehaviour
{
    void Update()
    {
        Ray ray = new Ray(transform.position, Vector3.down);
        if (Physics.Raycast(ray, out RaycastHit hit, 2f))
        {
            CaseLabyrinthe cas = hit.collider.GetComponent<CaseLabyrinthe>();
            if (cas != null && cas.typeCase == MazeGenerator.TRANSPORTEUR)
                Teleporter();
        }
    }

    void Teleporter()
    {
        CaseLabyrinthe[] toutesLesCases = FindObjectsOfType<CaseLabyrinthe>();
        System.Collections.Generic.List<Vector3> recepteurs =
            new System.Collections.Generic.List<Vector3>();

        foreach (CaseLabyrinthe cas in toutesLesCases)
        {
            if (cas.typeCase == MazeGenerator.RECEPTEUR)
                recepteurs.Add(cas.transform.position);
        }

        if (recepteurs.Count == 0) return;

        Vector3 destination = recepteurs[Random.Range(0, recepteurs.Count)];
        CharacterController cc = GetComponent<CharacterController>();
        cc.enabled = false;
        transform.position = new Vector3(destination.x, 0f, destination.z);
        cc.enabled = true;
    }
}