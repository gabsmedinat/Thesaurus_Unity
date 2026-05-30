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

    public int niveauActuel  = 1;
    public int score         = 300;
    public int tempsRestant  = 60;
    public int nbrOuvreurs   = 4;

    private float timer = 0f;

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
            // écran game over à l'étape 7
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
        MettreAJourHUD();
    }

    public void NiveauSuivant()
    {
        niveauActuel++;
        tempsRestant = 60;
        timer = 0f;
        score += 10 * tempsRestant;
        MettreAJourHUD();
        Debug.Log("Niveau " + niveauActuel);
    }
}