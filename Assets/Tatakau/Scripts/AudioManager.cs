using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Administrador central de música y efectos de sonido.
/// Se mantiene entre escenas y cambia automáticamente entre música de menú y de combate.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instancia { get; private set; }

    [Header("Música")]
    public AudioClip musicaMenu;
    public AudioClip musicaCombate;
    [Range(0f, 1f)] public float volumenMusica = 0.45f;

    [Header("Efectos de sonido")]
    public AudioClip golpe;
    public AudioClip patada;
    public AudioClip impacto;
    public AudioClip impactoFuerte;
    public AudioClip bloqueo;
    public AudioClip salto;
    public AudioClip ronda;
    public AudioClip pelea;
    public AudioClip ko;
    public AudioClip victoria;
    public AudioClip capsula;
    public AudioClip boton;
    [Range(0f, 1f)] public float volumenEfectos = 0.85f;

    public bool Silenciado { get; private set; }

    AudioSource fuenteMusica;
    AudioSource fuenteEfectos;

    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);

        fuenteMusica = gameObject.AddComponent<AudioSource>();
        fuenteMusica.loop = true;
        fuenteMusica.playOnAwake = false;
        fuenteMusica.volume = volumenMusica;

        fuenteEfectos = gameObject.AddComponent<AudioSource>();
        fuenteEfectos.loop = false;
        fuenteEfectos.playOnAwake = false;
        fuenteEfectos.volume = volumenEfectos;

        SceneManager.sceneLoaded += AlCargarEscena;
    }

    void Start()
    {
        ActualizarMusica(SceneManager.GetActiveScene().name);
    }

    void OnDestroy()
    {
        if (Instancia == this)
        {
            SceneManager.sceneLoaded -= AlCargarEscena;
            Instancia = null;
        }
    }

    void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        ActualizarMusica(escena.name);
    }

    void ActualizarMusica(string nombreEscena)
    {
        AudioClip objetivo = nombreEscena == GameSettings.EscenaMenu ? musicaMenu : musicaCombate;
        if (objetivo == null) return;
        if (fuenteMusica.clip == objetivo && fuenteMusica.isPlaying) return;

        fuenteMusica.clip = objetivo;
        fuenteMusica.volume = volumenMusica;
        fuenteMusica.Play();
    }

    public void AlternarSilencio()
    {
        Silenciado = !Silenciado;
        if (fuenteMusica != null) fuenteMusica.mute = Silenciado;
        if (fuenteEfectos != null) fuenteEfectos.mute = Silenciado;
    }

    void Tocar(AudioClip clip, float escala = 1f)
    {
        if (Silenciado || clip == null || fuenteEfectos == null) return;
        fuenteEfectos.PlayOneShot(clip, volumenEfectos * escala);
    }

    public void TocarGolpe() => Tocar(golpe, 0.9f);
    public void TocarPatada() => Tocar(patada, 0.95f);
    public void TocarImpacto(bool fuerte) => Tocar(fuerte ? impactoFuerte : impacto, 1f);
    public void TocarBloqueo() => Tocar(bloqueo, 0.95f);
    public void TocarSalto() => Tocar(salto, 0.75f);
    public void TocarRonda() => Tocar(ronda, 0.9f);
    public void TocarPelea() => Tocar(pelea, 1f);
    public void TocarKO() => Tocar(ko, 1f);
    public void TocarVictoria() => Tocar(victoria, 0.95f);
    public void TocarCapsula() => Tocar(capsula, 0.9f);
    public void TocarBoton() => Tocar(boton, 0.8f);
}
