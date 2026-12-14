using UnityEngine;

/// <summary>
/// Mecánica exclusiva del Nivel 1 (Laboratorio): cada cierto tiempo aparece una cápsula de energía
/// verde en la arena. El luchador que la recoge recupera vida y obtiene puntos extra.
/// </summary>
public class CapsulaEnergia : MonoBehaviour
{
    public RoundManager partida;
    public float intervalo = 12f;
    public float curacion = 15f;
    public int puntosBonus = 200;
    public float rangoX = 4.5f;
    public float alturaY = -2.2f;

    SpriteRenderer sr;
    Collider2D col;
    float temporizador;
    bool activa;
    Vector3 posicionBase;

    void Awake()
    {
        sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = CrearSpriteOrbe();
        sr.color = new Color(0.25f, 1f, 0.55f, 0.95f);
        sr.sortingOrder = 15;

        var circulo = gameObject.AddComponent<CircleCollider2D>();
        circulo.isTrigger = true;
        circulo.radius = 0.55f;
        col = circulo;

        Ocultar();
        temporizador = 8f;
    }

    void Update()
    {
        if (partida == null || !partida.EnPelea)
        {
            if (activa) Ocultar();
            temporizador = 8f;
            return;
        }

        if (!activa)
        {
            temporizador -= Time.deltaTime;
            if (temporizador <= 0f) Aparecer();
            return;
        }

        float flotar = Mathf.Sin(Time.time * 4f) * 0.18f;
        transform.position = posicionBase + new Vector3(0f, flotar, 0f);
        float pulso = 0.92f + Mathf.Sin(Time.time * 6f) * 0.1f;
        transform.localScale = Vector3.one * pulso;
    }

    void Aparecer()
    {
        activa = true;
        posicionBase = new Vector3(Random.Range(-rangoX, rangoX), alturaY, 0f);
        transform.position = posicionBase;
        sr.enabled = true;
        col.enabled = true;
    }

    void Ocultar()
    {
        activa = false;
        sr.enabled = false;
        col.enabled = false;
        temporizador = intervalo;
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (!activa) return;
        var luchador = otro.GetComponentInParent<Fighter>();
        if (luchador == null || luchador.KO) return;

        luchador.Curar(curacion);
        luchador.SumarPuntos(puntosBonus);
        HitSpark.Crear(transform.position, new Color(0.25f, 1f, 0.55f), 1.3f);
        AudioManager.Instancia?.TocarCapsula();
        Ocultar();
    }

    static Sprite CrearSpriteOrbe()
    {
        const int n = 64;
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
        float centro = n / 2f;
        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < n; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(centro, centro)) / centro;
                if (d > 1f) { tex.SetPixel(x, y, Color.clear); continue; }
                float nucleo = Mathf.Clamp01(1f - d * 1.4f);
                float aro = Mathf.Clamp01(1f - Mathf.Abs(d - 0.72f) * 7f);
                float alfa = Mathf.Clamp01(Mathf.Pow(1f - d, 0.7f) + aro * 0.6f);
                Color c = Color.Lerp(new Color(0.15f, 0.95f, 0.45f, alfa), new Color(0.85f, 1f, 0.9f, alfa), nucleo + aro * 0.4f);
                tex.SetPixel(x, y, c);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
    }
}
