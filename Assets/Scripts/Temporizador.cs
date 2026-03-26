using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Temporizador : MonoBehaviour
{
    public float iniciodoTemporizador = 10f;
    private float tempoContando;

    public Text timerText;
    public string teladeGameOver = "GameOver";

    private int pontoFinal = 0;
    private bool acabou = false;

    void Start()
    {
        tempoContando = iniciodoTemporizador;
    }

    void Update()
    {
        if (acabou) return;

        tempoContando -= Time.deltaTime;

        if (tempoContando <= 0)
        {
            tempoContando = 0;
            GameOver();
        }

       
        int seconds = Mathf.FloorToInt(tempoContando);
        timerText.text = seconds.ToString("00");

        if (Hud.pontos > pontoFinal)
        {
            int pontosGanhos = Hud.pontos - pontoFinal;
            tempoContando += 10f * pontosGanhos;
            pontoFinal = Hud.pontos;
        }
    }

    void GameOver()
    {
        acabou = true;
        SceneManager.LoadScene(teladeGameOver);
    }
}