using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Luchador: movimiento, salto, golpe, patada, cubrirse, salud, daño, aturdimiento y K.O.
/// Las órdenes vienen de un FighterInput (teclado o IA).
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class Fighter : MonoBehaviour
{
    [Header("Identidad")]
    public string nombre = "Erland";
    [Tooltip("true si el dibujo original mira hacia la derecha")]
    public bool spriteMiraDerecha = true;

    [Header("Movimiento")]
    public float velocidad = 4.5f;
    public float fuerzaSalto = 13f;

    [Header("Salud")]
    public float vidaMax = 100f;
    [Tooltip("Fracción del daño que se recibe al estar cubierto")]
    [Range(0f, 1f)] public float danoCubierto = 0.2f;

    [Header("Ataques")]
    public float danoGolpe = 6f;
    public float danoPatada = 10f;
    public float alcanceGolpe = 1.7f;
    public float alcancePatada = 2.1f;
    public float duracionGolpe = 0.32f;
    public float duracionPatada = 0.46f;
    public float empuje = 4f;

    [Header("Referencias")]
    public SpriteRenderer sprite;
    public SpriteAnimator animador;
    public FighterInput entrada;
    public Fighter rival;
    public Transform pies;
    public LayerMask capaSuelo;

    public float Vida { get; private set; }
    public int Puntaje { get; private set; }
    public bool KO => Vida <= 0f;
    public bool EnSuelo { get; private set; }
    public bool EstaAtacando { get; private set; }
    public bool EstaCubierto { get; private set; }
    public int Mirada { get; private set; } = 1;
    public bool PuedeActuar => controlActivo && !KO && aturdido <= 0f;
    /// <summary>Distancia (entre centros) a la que conviene atacar. La usa la IA.</summary>
    public float RangoAtaque => alcanceGolpe + 0.6f;

    /// <summary>Se dispara cada vez que cambia la vida (lo usa el HUD).</summary>
    public event Action<Fighter> VidaCambio;

    Rigidbody2D rb;
    Color colorBase;
    Vector3 spriteBase;
    Coroutine ataque;
    bool controlActivo;
    float aturdido;
    float empujeRestante;
    float destello;
    float pulsoEscudo;
    Color colorDestello;
    SpriteRenderer escudoVisual;

    static readonly Color ColorCubierto = new Color(0.6f, 0.85f, 1f);
    static Sprite spriteEscudo;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (sprite == null) sprite = GetComponentInChildren<SpriteRenderer>();
        if (animador == null) animador = GetComponentInChildren<SpriteAnimator>();
        if (entrada == null) entrada = GetComponent<FighterInput>();
        colorBase = sprite.color;
        spriteBase = sprite.transform.localPosition;
        Vida = vidaMax;
        CrearEscudoVisual();
    }

    void CrearEscudoVisual()
    {
        if (spriteEscudo == null) spriteEscudo = CrearSpriteEscudo();
        var go = new GameObject("EscudoGuardia");
        go.transform.SetParent(transform, false);
        escudoVisual = go.AddComponent<SpriteRenderer>();
        escudoVisual.sprite = spriteEscudo;
        escudoVisual.sortingOrder = sprite.sortingOrder + 2;
        escudoVisual.enabled = false;
    }

    public void SumarPuntos(int puntos)
    {
        Puntaje = Mathf.Max(0, Puntaje + puntos);
    }

    public void ReiniciarPuntaje()
    {
        Puntaje = 0;
    }

    public void Curar(float cantidad)
    {
        if (KO) return;
        Vida = Mathf.Min(vidaMax, Vida + cantidad);
        destello = 0.16f;
        colorDestello = new Color(0.45f, 1f, 0.6f);
        VidaCambio?.Invoke(this);
    }

    public void ActivarControl(bool activo)
    {
        controlActivo = activo;
        if (!activo) EstaCubierto = false;
    }

    /// <summary>Deja al luchador listo para una ronda nueva.</summary>
    public void Reiniciar(Vector3 posicion)
    {
        StopAllCoroutines();
        ataque = null;
        transform.position = posicion;
        rb.velocity = Vector2.zero;
        Vida = vidaMax;
        EstaAtacando = EstaCubierto = false;
        aturdido = empujeRestante = destello = pulsoEscudo = 0f;
        if (escudoVisual) escudoVisual.enabled = false;
        ResetearSprite();
        VidaCambio?.Invoke(this);
    }

    void Update()
    {
        if (Time.timeScale == 0f) return; // en pausa

        EnSuelo = pies != null && Physics2D.OverlapBox(pies.position, new Vector2(0.7f, 0.12f), 0f, capaSuelo) != null;

        if (rival != null && !KO) Mirada = rival.transform.position.x >= transform.position.x ? 1 : -1;
        sprite.flipX = spriteMiraDerecha ? Mirada < 0 : Mirada > 0;

        if (aturdido > 0f) aturdido -= Time.deltaTime;
        if (empujeRestante > 0f) empujeRestante -= Time.deltaTime;

        if (entrada != null) entrada.Leer(this, rival);

        if (!PuedeActuar || entrada == null)
        {
            EstaCubierto = false;
            Animar(0f);
            return;
        }

        EstaCubierto = entrada.Cubrirse && EnSuelo && !EstaAtacando;

        if (!EstaAtacando && !EstaCubierto)
        {
            if (entrada.Golpe) ataque = StartCoroutine(Atacar(false));
            else if (entrada.Patada) ataque = StartCoroutine(Atacar(true));
            else if (entrada.Saltar && EnSuelo)
            {
                rb.velocity = new Vector2(rb.velocity.x, fuerzaSalto);
                AudioManager.Instancia?.TocarSalto();
            }
        }

        Animar(entrada.Horizontal);
    }

    void FixedUpdate()
    {
        // Durante el retroceso o el K.O. el cuerpo se desliza y frena solo
        if (KO || aturdido > 0f || empujeRestante > 0f)
        {
            rb.velocity = new Vector2(Mathf.MoveTowards(rb.velocity.x, 0f, 12f * Time.fixedDeltaTime), rb.velocity.y);
            return;
        }

        bool puedeMoverse = PuedeActuar && entrada != null && !EstaCubierto && !(EstaAtacando && EnSuelo);
        float h = puedeMoverse ? entrada.Horizontal : 0f;
        float vel = h * velocidad;
        if (h != 0f && Mathf.Sign(h) != Mirada) vel *= 0.75f; // retroceder es más lento
        rb.velocity = new Vector2(vel, rb.velocity.y);
    }

    void LateUpdate()
    {
        if (pulsoEscudo > 0f) pulsoEscudo = Mathf.MoveTowards(pulsoEscudo, 0f, Time.deltaTime * 4f);

        if (destello > 0f)
        {
            destello -= Time.deltaTime;
            sprite.color = colorDestello;
        }
        else if (EstaCubierto)
        {
            float tinte = animador != null && animador.cubrirse != null ? 0.35f : 0.7f;
            sprite.color = Color.Lerp(colorBase, ColorCubierto, tinte);
        }
        else
        {
            sprite.color = colorBase;
        }

        if (escudoVisual != null)
        {
            bool mostrar = EstaCubierto && !KO;
            escudoVisual.enabled = mostrar;
            if (mostrar)
            {
                escudoVisual.transform.localPosition = new Vector3(Mirada * 0.85f, 1.65f, 0f);
                escudoVisual.flipX = Mirada < 0;
                float escala = 1f + pulsoEscudo * 0.28f;
                escudoVisual.transform.localScale = new Vector3(1.1f * escala, 2.3f * escala, 1f);
                float alfa = 0.42f + Mathf.Sin(Time.time * 8f) * 0.1f + pulsoEscudo * 0.45f;
                escudoVisual.color = new Color(0.45f, 0.88f, 1f, Mathf.Clamp01(alfa));
            }
        }

        if (!EstaAtacando && !KO)
        {
            float retrocesoGuardia = EstaCubierto ? -Mirada * (0.08f + pulsoEscudo * 0.18f) : 0f;
            sprite.transform.localPosition = spriteBase + new Vector3(retrocesoGuardia, 0f, 0f);
        }
    }

    void Animar(float h)
    {
        if (animador == null) return;
        if (!EnSuelo) animador.Reproducir(SpriteAnimator.Estado.Salto);
        else if (EstaCubierto && PuedeActuar) animador.Reproducir(SpriteAnimator.Estado.Cubrirse);
        else if (Mathf.Abs(h) > 0.1f && PuedeActuar && !EstaAtacando) animador.Reproducir(SpriteAnimator.Estado.Caminar);
        else animador.Reproducir(SpriteAnimator.Estado.Quieto);
    }

    IEnumerator Atacar(bool esPatada)
    {
        EstaAtacando = true;
        if (esPatada) AudioManager.Instancia?.TocarPatada();
        else AudioManager.Instancia?.TocarGolpe();
        float duracion = esPatada ? duracionPatada : duracionGolpe;
        float alcance = esPatada ? alcancePatada : alcanceGolpe;
        float dano = esPatada ? danoPatada : danoGolpe;
        Sprite pose = animador != null ? (esPatada ? animador.patada : animador.golpe) : null;
        Transform t = sprite.transform;
        bool conecto = false;
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float p = tiempo / duracion;

            if (pose != null)
            {
                // Con pose dibujada: se muestra la pose y se da un pequeño paso adelante
                if (animador) animador.forzado = p >= 0.2f && p <= 0.85f ? pose : null;
                float paso = p < 0.2f ? 0f : p < 0.4f ? Mathf.Lerp(0f, 0.25f, (p - 0.2f) / 0.2f) : Mathf.Lerp(0.25f, 0f, (p - 0.4f) / 0.6f);
                t.localPosition = spriteBase + new Vector3(paso * Mirada, 0f, 0f);
            }
            else
            {
                // Sin pose: anticipación (hacia atrás) -> estocada (hacia adelante) -> recuperación
                float avance = p < 0.35f ? -0.12f * (p / 0.35f)
                             : p < 0.6f ? Mathf.Lerp(-0.12f, 0.5f, (p - 0.35f) / 0.25f)
                             : Mathf.Lerp(0.5f, 0f, (p - 0.6f) / 0.4f);
                float extension = Mathf.Max(0f, avance) / 0.5f;
                t.localPosition = spriteBase + new Vector3(avance * Mirada, esPatada ? extension * 0.15f : 0f, 0f);
                t.localRotation = Quaternion.Euler(0f, 0f, esPatada ? 10f * extension * Mirada : -4f * extension * Mirada);
            }

            if (!conecto && p >= 0.3f && p <= 0.65f) conecto = IntentarGolpe(alcance, dano, esPatada);
            yield return null;
        }

        ResetearSprite();
        EstaAtacando = false;
        ataque = null;
    }

    bool IntentarGolpe(float alcance, float dano, bool esPatada)
    {
        if (rival == null || rival.KO) return false;
        Vector2 centro = (Vector2)transform.position + new Vector2(Mirada * alcance * 0.5f, esPatada ? 1.2f : 2.2f);
        Vector2 tamano = new Vector2(alcance, esPatada ? 1.4f : 1.0f);
        foreach (var col in Physics2D.OverlapBoxAll(centro, tamano, 0f))
        {
            if (col.GetComponentInParent<Fighter>() == rival)
            {
                bool rivalBloqueo = rival.EstaCubierto;
                Vector3 punto = new Vector3(rival.transform.position.x - Mirada * 0.5f, centro.y, 0f);
                rival.RecibirDano(dano, Mirada, esPatada, punto);
                SumarPuntos(rivalBloqueo ? 25 : (esPatada ? 150 : 100));
                return true;
            }
        }
        return false;
    }

    /// <param name="direccion">Hacia dónde empuja el golpe (+1 derecha, -1 izquierda).</param>
    public void RecibirDano(float dano, int direccion, bool fuerte, Vector3 puntoImpacto)
    {
        if (KO) return;

        bool bloqueado = EstaCubierto;
        Vida = Mathf.Max(0f, Vida - (bloqueado ? dano * danoCubierto : dano));

        // Un golpe interrumpe el ataque propio
        if (ataque != null) { StopCoroutine(ataque); ataque = null; }
        EstaAtacando = false;
        ResetearSprite();

        destello = 0.12f;
        colorDestello = bloqueado ? new Color(0.5f, 0.85f, 1f) : new Color(1f, 0.35f, 0.35f);

        if (bloqueado)
        {
            empujeRestante = 0.12f;
            pulsoEscudo = 1f;
            SumarPuntos(50);
            rb.velocity = new Vector2(direccion * empuje * 0.5f, rb.velocity.y);
            HitSpark.Crear(puntoImpacto, new Color(0.5f, 0.85f, 1f), 0.95f);
            CameraShake.Sacudir(0.04f);
            AudioManager.Instancia?.TocarBloqueo();
        }
        else
        {
            aturdido = fuerte ? 0.4f : 0.28f;
            rb.velocity = new Vector2(direccion * empuje * (fuerte ? 1.4f : 1f), fuerte ? 3f : 1.5f);
            HitSpark.Crear(puntoImpacto, new Color(1f, 0.85f, 0.4f), fuerte ? 1.5f : 1.1f);
            CameraShake.Sacudir(fuerte ? 0.18f : 0.1f);
            AudioManager.Instancia?.TocarImpacto(fuerte);
        }

        if (KO)
        {
            rb.velocity = new Vector2(direccion * 6f, 6f);
            AudioManager.Instancia?.TocarKO();
            StartCoroutine(CaerKO(direccion));
        }

        VidaCambio?.Invoke(this);
    }

    IEnumerator CaerKO(int direccion)
    {
        Transform t = sprite.transform;
        float tiempo = 0f;
        while (tiempo < 0.45f)
        {
            tiempo += Time.deltaTime;
            t.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(0f, -80f * direccion, tiempo / 0.45f));
            yield return null;
        }
    }

    void ResetearSprite()
    {
        if (animador) animador.forzado = null;
        sprite.transform.localPosition = spriteBase;
        sprite.transform.localRotation = Quaternion.identity;
    }

    static Sprite CrearSpriteEscudo()
    {
        const int ancho = 48;
        const int alto = 96;
        var tex = new Texture2D(ancho, alto, TextureFormat.RGBA32, false);
        for (int y = 0; y < alto; y++)
        {
            float ny = (y + 0.5f) / alto * 2f - 1f;
            for (int x = 0; x < ancho; x++)
            {
                float nx = (x + 0.5f) / ancho; // 0 = atrás, 1 = borde frontal del arco
                float arco = 0.85f - ny * ny * 0.55f;
                float dist = Mathf.Abs(nx - arco);
                float borde = Mathf.Clamp01(1f - dist / 0.18f);
                float brillo = nx < arco ? Mathf.Clamp01(1f - (arco - nx) / 0.55f) * 0.35f : 0f;
                float recorteY = Mathf.Clamp01(1f - Mathf.Pow(Mathf.Abs(ny), 4f));
                float a = Mathf.Clamp01((borde + brillo) * recorteY);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, ancho, alto), new Vector2(0.5f, 0.5f), alto);
    }

    void OnDrawGizmosSelected()
    {
        // Zonas de golpe para depurar en la vista Scene
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position + new Vector3(Mirada * alcanceGolpe * 0.5f, 2.2f), new Vector3(alcanceGolpe, 1f));
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position + new Vector3(Mirada * alcancePatada * 0.5f, 1.2f), new Vector3(alcancePatada, 1.4f));
    }
}
