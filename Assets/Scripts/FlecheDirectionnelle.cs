using UnityEngine;

public class FlecheDirectionnelle : MonoBehaviour
{
    private float vitesseRotation = 90f;
    private float timer = 0f;
    private Vector3 posDepart;
    private float angleDepart;
    private Vector3 dernierPosSarco;

    void Start()
    {
        posDepart = transform.position;
        OrienterVersSarcophage();
    }

    void OrienterVersSarcophage()
    {
        SarcophageTrigger sarco = FindObjectOfType<SarcophageTrigger>();
        if (sarco == null) return;

        // Ne recalcule que si le sarcophage a bougé
        if (sarco.transform.position == dernierPosSarco) return;
        dernierPosSarco = sarco.transform.position;

        Vector3 direction = sarco.transform.position - transform.position;
        direction.y = 0f;

        float angle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        float snapped = Mathf.Round(angle / 90f) * 90f;
        angleDepart = snapped;
    }

    void Update()
    {
        OrienterVersSarcophage();

        timer += Time.deltaTime;
        float angle = timer * vitesseRotation;

        transform.rotation = Quaternion.Euler(0f, angleDepart, angle);

        float y = posDepart.y + Mathf.Sin(timer * 2f) * 0.2f;
        transform.position = new Vector3(posDepart.x, y, posDepart.z);
    }
}