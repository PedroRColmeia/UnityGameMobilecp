using UnityEngine;
using UnityEngine.UI;
public class Hud : MonoBehaviour
{
    public static int pontos;
    public Text textoPontos;

    void Start()
    {
        pontos = 0;
    }

    private void Update()
    {
        textoPontos.text = pontos.ToString();

        if (pontos > PlayerPrefs.GetInt("Recorde", 0))
        {
            PlayerPrefs.SetInt("Recorde", pontos);
        }
    }
}