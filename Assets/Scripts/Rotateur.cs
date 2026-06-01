using UnityEngine;

public class Rotateur : MonoBehaviour
{
    public Vector3 vitesseRotation = new Vector3(0f, 90f, 0f);
    public bool flotter = true;

    private Vector3 posDepart;
    private float timer = 0f;

    void Start()
    {
        posDepart = transform.position;
    }

    void Update()
    {
        transform.Rotate(vitesseRotation * Time.deltaTime);

        if (flotter)
        {
            timer += Time.deltaTime;
            float y = posDepart.y + Mathf.Sin(timer * 2f) * 0.3f;
            transform.position = new Vector3(transform.position.x, y, transform.position.z);
        }
    }
}