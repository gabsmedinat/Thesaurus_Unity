using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float vitesse = 6f;
    public float vitesseRotation = 80f;

    private CharacterController cc;
    private float angleY = 180f;

    private bool vueAerienne = false;
    private Vector3 posSauvegardee;
    private float angleSauvegarde;
    private float HAUTEUR_AERIENNE = 40f;

    private bool modeTriche = false;
    private GameObject fleche;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        cc.enabled = false;
        transform.position = new Vector3(30f, 0f, -32f);
        transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        cc.enabled = true;
        modeTriche = false;
        angleY = 180f;
        CreerFleche();
    }

    void CreerFleche()
    {
        fleche = GameObject.CreatePrimitive(PrimitiveType.Cube);
        fleche.name = "FlecheJoueur";
        fleche.transform.localScale = new Vector3(0.8f, 0.1f, 1.5f);
        fleche.GetComponent<Renderer>().material.color = Color.red;
        Destroy(fleche.GetComponent<Collider>());
        fleche.SetActive(false);
    }

    public void DesactiverTriche()
    {
        modeTriche = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            if (!vueAerienne)
            {
                if (GameManager.Instance.score < 10) return;
                ActiverVueAerienne();
            }
            else
            {
                DesactiverVueAerienne();
            }
        }

        if (Input.GetKeyDown(KeyCode.T) && Input.GetKey(KeyCode.LeftControl))
        {
            modeTriche = !modeTriche;
            Debug.Log("Mode triche : " + modeTriche);
        }

        if (Input.GetKeyDown(KeyCode.N))
            GameManager.Instance.NiveauSuivant();

        if (vueAerienne)
        {
            GererVueAerienne();
            fleche.transform.position = new Vector3(posSauvegardee.x, 0.1f, posSauvegardee.z);
            fleche.transform.rotation = Quaternion.Euler(0f, angleSauvegarde, 0f);
            return;
        }

        if (Input.GetKey(KeyCode.RightArrow)) angleY += vitesseRotation * Time.deltaTime;
        if (Input.GetKey(KeyCode.LeftArrow))  angleY -= vitesseRotation * Time.deltaTime;

        transform.rotation = Quaternion.Euler(0f, angleY, 0f);

        Vector3 direction = Vector3.zero;
        if (Input.GetKey(KeyCode.UpArrow))   direction =  transform.forward;
        if (Input.GetKey(KeyCode.DownArrow)) direction = -transform.forward;

        if (modeTriche)
            transform.position += direction * vitesse * Time.deltaTime;
        else
            cc.Move(direction * vitesse * Time.deltaTime);
    }

    void ActiverVueAerienne()
    {
        vueAerienne = true;
        GameManager.Instance.vueAerienneActive = true;
        posSauvegardee = transform.position;
        angleSauvegarde = angleY;

        fleche.SetActive(true);
        fleche.transform.position = new Vector3(posSauvegardee.x, 0.1f, posSauvegardee.z);
        fleche.transform.rotation = Quaternion.Euler(0f, angleSauvegarde, 0f);

        cc.enabled = false;
        transform.position = new Vector3(transform.position.x, HAUTEUR_AERIENNE, transform.position.z);
        transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }

    void DesactiverVueAerienne()
    {
        vueAerienne = false;
        GameManager.Instance.vueAerienneActive = false;
        fleche.SetActive(false);
        transform.position = posSauvegardee;
        transform.rotation = Quaternion.Euler(0f, angleSauvegarde, 0f);
        angleY = angleSauvegarde;
        cc.enabled = true;
    }

    void GererVueAerienne()
    {
        Vector3 deplacement = Vector3.zero;
        if (Input.GetKey(KeyCode.UpArrow))    deplacement += Vector3.forward;
        if (Input.GetKey(KeyCode.DownArrow))  deplacement += Vector3.back;
        if (Input.GetKey(KeyCode.LeftArrow))  deplacement += Vector3.left;
        if (Input.GetKey(KeyCode.RightArrow)) deplacement += Vector3.right;

        transform.position += deplacement * vitesse * Time.deltaTime;
    }
}