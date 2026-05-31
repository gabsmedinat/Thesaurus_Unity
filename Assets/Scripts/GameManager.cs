using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("HUD")]
    public TextMeshProUGUI txtNiveau;
    public TextMeshProUGUI txtScore;
    public TextMeshProUGUI txtTemps;
    public TextMeshProUGUI txtOuvreurs;

    public int niveauActuel = 1;
    public int score        = 300;
    public int tempsRestant = 60;
    public int nbrOuvreurs  = 4;

    public bool vueAerienneActive = false;

    private float timer = 0f;

    // Config ouvreurs/transporteurs/recepteurs par niveau
    public static int[] ouvreurParNiveau    = { 4, 4, 3, 3, 2, 2, 1, 1, 0, 0 };
    public static int[] transporteurParNiveau = { 0, 1, 1, 2, 2, 3, 3, 4, 4, 5 };
    public static int[] recepteurParNiveau    = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };

    void Awake()
    {
        Instance = this;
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
            Debug.Log("GAME OVER");
            // TODO: afficher écran Game Over
        }
        else
        {
            score -= 200;
            RecommencerNiveau();
        }
    }

    public void RecommencerNiveau()
    {
        tempsRestant = 60;
        timer = 0f;
        nbrOuvreurs = ouvreurParNiveau[niveauActuel - 1];
        MettreAJourHUD();
    }

    public void NiveauSuivant()
    {
        score += 10 * tempsRestant;
        niveauActuel++;

        if (niveauActuel > 10)
        {
            Debug.Log("VICTOIRE ! Score final : " + score);
            return;
        }

        tempsRestant = 60;
        timer = 0f;
        nbrOuvreurs = ouvreurParNiveau[niveauActuel - 1];
        MettreAJourHUD();
    }
}