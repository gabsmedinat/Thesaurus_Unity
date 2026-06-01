using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("HUD")]
    public TextMeshProUGUI txtNiveau;
    public TextMeshProUGUI txtScore;
    public TextMeshProUGUI txtTemps;
    public TextMeshProUGUI txtOuvreurs;

    [Header("Écrans")]
    public GameObject ecranGameOver;
    public GameObject ecranVictoire;
    public TextMeshProUGUI txtScoreGameOver;
    public TextMeshProUGUI txtScoreVictoire;

    [Header("Sons")]
    public AudioClip sonGameOver;
    private AudioSource audioSource;

    public int niveauActuel  = 1;
    public int score         = 300;
    public int tempsRestant  = 60;
    public int nbrOuvreurs   = 4;
    public bool vueAerienneActive = false;

    private float timer = 0f;

    public static int[] ouvreurParNiveau      = { 4, 4, 3, 3, 2, 2, 1, 1, 0, 0 };
    public static int[] transporteurParNiveau = { 0, 1, 1, 2, 2, 3, 3, 4, 4, 5 };
    public static int[] recepteurParNiveau    = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };

    void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
        nbrOuvreurs = ouvreurParNiveau[niveauActuel - 1];
        if (ecranGameOver) ecranGameOver.SetActive(false);
        if (ecranVictoire) ecranVictoire.SetActive(false);
        if (niveauActuel > 1)
            Invoke("PlacerTransporteurs", 0.6f);
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 1f)
        {
            timer = 0f;
            tempsRestant--;

            if (vueAerienneActive)
                score -= 10;

            if (tempsRestant <= 0)
                TempsEcoule();

            MettreAJourHUD();
        }
    }

    void MettreAJourHUD()
    {
        if (txtNiveau)   txtNiveau.text   = "Niveau : "   + niveauActuel;
        if (txtScore)    txtScore.text    = "Score : "    + score;
        if (txtTemps)    txtTemps.text    = "Temps : "    + tempsRestant + "s";
        if (txtOuvreurs) txtOuvreurs.text = "Ouvreurs : " + nbrOuvreurs;
    }

    void TempsEcoule()
    {
        if (score < 200)
        {
            AfficherGameOver();
            return;
        }
        score -= 200;
        RecommencerNiveau();
    }

    public void RecommencerNiveau()
    {
        tempsRestant = 60;
        timer = 0f;
        nbrOuvreurs = ouvreurParNiveau[niveauActuel - 1];
        RestaurationMurs();

        PlayerController pc = FindObjectOfType<PlayerController>();
        if (pc) pc.DesactiverTriche();

        MettreAJourHUD();
    }

    public void NiveauSuivant()
    {
        score += 10 * tempsRestant;

        if (niveauActuel >= 10)
        {
            AfficherVictoire();
            return;
        }

        niveauActuel++;
        tempsRestant = 60;
        timer = 0f;
        nbrOuvreurs = ouvreurParNiveau[niveauActuel - 1];

        RestaurationMurs();

        PlayerController pc = FindObjectOfType<PlayerController>();
        if (pc) pc.DesactiverTriche();

        SarcophageTrigger sarco = FindObjectOfType<SarcophageTrigger>();
        if (sarco) sarco.PlacerAleatoire();

        MurDepart murDepart = FindObjectOfType<MurDepart>();
        if (murDepart) murDepart.Reinitialiser();

        PlacerTransporteurs();
        MettreAJourHUD();
    }

    void RestaurationMurs()
    {
        CaseLabyrinthe[] toutesLesCases = FindObjectsOfType<CaseLabyrinthe>(true);
        foreach (CaseLabyrinthe cas in toutesLesCases)
        {
            if (cas.typeCase == MazeGenerator.MUR_OUV && !cas.gameObject.activeSelf)
            {
                cas.gameObject.SetActive(true);
                Vector3 pos = cas.gameObject.transform.position;
                cas.gameObject.transform.position = new Vector3(pos.x, 0f, pos.z);
            }
        }
    }

    void PlacerTransporteurs()
    {
        int nbTrans = transporteurParNiveau[niveauActuel - 1];
        int nbRec   = recepteurParNiveau[niveauActuel - 1];

        // Supprimer anciens
        CaseLabyrinthe[] toutesLesCases = FindObjectsOfType<CaseLabyrinthe>();
        List<CaseLabyrinthe> anciens = new List<CaseLabyrinthe>();
        foreach (CaseLabyrinthe cas in toutesLesCases)
        {
            if (cas.typeCase == MazeGenerator.TRANSPORTEUR ||
                cas.typeCase == MazeGenerator.RECEPTEUR)
                anciens.Add(cas);
        }
        foreach (CaseLabyrinthe cas in anciens)
            Destroy(cas.gameObject);

        int[,] dedale = MazeGenerator.dedaleStatic;
        float cellSize = MazeGenerator.cellSizeStatic;
        if (dedale == null) return;

        List<Vector3> casesVides = new List<Vector3>();
        for (int row = 1; row < dedale.GetLength(0) - 1; row++)
        {
            for (int col = 1; col < dedale.GetLength(1) - 1; col++)
            {
                if (dedale[row, col] != MazeGenerator.VIDE) continue;

                float dr = row - 16;
                float dc = col - 15;
                if (dr * dr + dc * dc < 9) continue;

                if (row >= 13 && row <= 17 && col >= 13 && col <= 17) continue;

                casesVides.Add(new Vector3(col * cellSize, 0.5f, -row * cellSize));
            }
        }

        for (int i = casesVides.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            Vector3 tmp = casesVides[i];
            casesVides[i] = casesVides[j];
            casesVides[j] = tmp;
        }

        MazeGenerator mg = FindObjectOfType<MazeGenerator>();
        int index = 0;

        for (int i = 0; i < nbTrans && index < casesVides.Count; i++, index++)
            MazeGenerator.CreerTransporteur(casesVides[index], cellSize, mg ? mg.matTransporteur : null);

        for (int i = 0; i < nbRec && index < casesVides.Count; i++, index++)
            MazeGenerator.CreerRecepteur(casesVides[index], cellSize, mg ? mg.matRecepteur : null);
    }

    void AfficherGameOver()
    {
        if (audioSource && sonGameOver)       // ← ajouté
            audioSource.PlayOneShot(sonGameOver); // ← ajouté
        if (txtScoreGameOver) txtScoreGameOver.text = "Score final : " + score;
        if (ecranGameOver) ecranGameOver.SetActive(true);
        Time.timeScale = 0f;
    }

    void AfficherVictoire()
    {
        if (txtScoreVictoire) txtScoreVictoire.text = "Score final : " + score;
        if (ecranVictoire) ecranVictoire.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Rejouer()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}