using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Pantalla de inicio: 1 jugador (vs IA), 2 jugadores, controles y salir.</summary>
public class MenuController : MonoBehaviour
{
    public GameObject panelPrincipal;
    public GameObject panelControles;
    public Button primerBoton;
    public Button botonVolver;
    public Text textoEscenario;
    public Text textoSonido;

    void Start()
    {
        Time.timeScale = 1f;
        MostrarControles(false);
        ActualizarTextos();
    }

    public void UnJugador()
    {
        AudioManager.Instancia?.TocarBoton();
        GameSettings.DosJugadores = false;
        SceneManager.LoadScene(GameSettings.EscenaSeleccionada);
    }

    public void DosJugadores()
    {
        AudioManager.Instancia?.TocarBoton();
        GameSettings.DosJugadores = true;
        SceneManager.LoadScene(GameSettings.EscenaSeleccionada);
    }

    public void CambiarEscenario()
    {
        AudioManager.Instancia?.TocarBoton();
        GameSettings.EscenaSeleccionada = GameSettings.EscenaSeleccionada == GameSettings.EscenaLaboratorio
            ? GameSettings.EscenaFavela
            : GameSettings.EscenaLaboratorio;
        ActualizarTextos();
    }

    public void AlternarSonido()
    {
        AudioManager.Instancia?.AlternarSilencio();
        AudioManager.Instancia?.TocarBoton();
        ActualizarTextos();
    }

    public void AbrirControles()
    {
        AudioManager.Instancia?.TocarBoton();
        MostrarControles(true);
    }

    public void CerrarControles()
    {
        AudioManager.Instancia?.TocarBoton();
        MostrarControles(false);
    }

    void ActualizarTextos()
    {
        if (textoEscenario)
        {
            string nombre = GameSettings.EscenaSeleccionada == GameSettings.EscenaFavela
                ? "NIVEL 2: FAVELA"
                : "NIVEL 1: LABORATORIO";
            textoEscenario.text = "ESCENARIO: " + nombre;
        }
        if (textoSonido)
        {
            bool silenciado = AudioManager.Instancia != null && AudioManager.Instancia.Silenciado;
            textoSonido.text = silenciado ? "SONIDO: OFF" : "SONIDO: ON";
        }
    }

    void MostrarControles(bool mostrar)
    {
        if (panelControles) panelControles.SetActive(mostrar);
        if (panelPrincipal) panelPrincipal.SetActive(!mostrar);
        Button seleccionar = mostrar ? botonVolver : primerBoton;
        if (seleccionar) seleccionar.Select();
    }

    public void Salir()
    {
        AudioManager.Instancia?.TocarBoton();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
