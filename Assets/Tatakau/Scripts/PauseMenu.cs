using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Pausa con Esc o P: congela el tiempo y muestra Continuar / Reiniciar / Menú.</summary>
public class PauseMenu : MonoBehaviour
{
    public GameObject panel;
    public RoundManager partida;
    public Text textoSonido;

    bool pausado;

    void Start()
    {
        if (panel) panel.SetActive(false);
        ActualizarTextoSonido();
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape) && !Input.GetKeyDown(KeyCode.P)) return;
        if (!pausado && partida != null && !partida.EnPelea) return; // solo durante la pelea
        Alternar();
    }

    public void Alternar()
    {
        pausado = !pausado;
        AudioManager.Instancia?.TocarBoton();
        if (panel)
        {
            panel.SetActive(pausado);
            ActualizarTextoSonido();
            var boton = panel.GetComponentInChildren<Button>();
            if (pausado && boton) boton.Select();
        }
        Time.timeScale = pausado ? 0f : 1f;
    }

    public void AlternarSonido()
    {
        AudioManager.Instancia?.AlternarSilencio();
        AudioManager.Instancia?.TocarBoton();
        ActualizarTextoSonido();
    }

    void ActualizarTextoSonido()
    {
        if (textoSonido == null) return;
        bool silenciado = AudioManager.Instancia != null && AudioManager.Instancia.Silenciado;
        textoSonido.text = silenciado ? "SONIDO: OFF" : "SONIDO: ON";
    }

    public void Continuar()
    {
        if (pausado) Alternar();
    }

    public void Reiniciar()
    {
        AudioManager.Instancia?.TocarBoton();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void IrAlMenu()
    {
        AudioManager.Instancia?.TocarBoton();
        Time.timeScale = 1f;
        SceneManager.LoadScene(GameSettings.EscenaMenu);
    }
}
