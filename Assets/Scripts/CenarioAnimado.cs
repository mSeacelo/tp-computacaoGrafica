using System.Collections.Generic;
using UnityEngine;

public enum Ambiente { Menu, Manha, Tarde, Entardecer, Chuva, Noite, Grafite }

/// Ilustração do ICEA com camadas naturais, independentes do componente curricular.
public class CenarioAnimado : MonoBehaviour
{
    enum Tipo { Nuvem, Folha, Rajada, Passaro, Papel, Gota, Poco, Luz, Sombra }

    static readonly int[] Bayer2 = { 0, 2, 3, 1 };

    class Particula
    {
        public Tipo tipo;
        public SpriteRenderer renderer;
        public Vector2 origem;
        public float fase, periodo, tamanho;
    }

    readonly List<Particula> particulas = new List<Particula>();
    readonly List<Object> recursosGerados = new List<Object>();
    Camera cam;
    SpriteRenderer fundo;
    public float DeslocamentoCinematico { get; set; }
    public Color LuzCinematica { get; set; } = Color.white;
    Ambiente ambiente;
    float tempo;
    const float CentroY = 2.5f;
    const float Piso = 0.22f;

    public static CenarioAnimado Criar(Ambiente ambiente, Camera camera, string nomeFundo)
    {
        var cena = new GameObject("ICEA — " + ambiente).AddComponent<CenarioAnimado>();
        cena.cam = camera;
        cena.ambiente = ambiente;
        cena.Montar(nomeFundo);
        return cena;
    }

    void Montar(string nomeFundo)
    {
        var arte = Resources.Load<Sprite>("Cenarios/ICEA/" + nomeFundo);
        if (arte == null) Debug.LogWarning("Fundo do ICEA ausente: " + nomeFundo);
        fundo = Render("Ilustração do campus", arte, -100);
        var pixel = Gerar(1, 1, (x, y) => Color.white);
        var nuvem = Gerar(64, 16, (x, y) =>
        {
            float u = (x - 31.5f) / 32f;
            float v = (y - 7.5f) / 8f;
            float densidade = 1f - u * u - v * v + (Mathf.PerlinNoise(x * 0.12f, y * 0.25f) - 0.55f) * 0.8f;
            int bayer = Bayer2[(y & 1) * 2 + (x & 1)];
            float alfa = Mathf.Floor(Mathf.Clamp01(densidade) * 3f + bayer * 0.25f) / 3f;
            return new Color(0.89f, 0.94f, 1f, alfa);
        });
        var folha = Gerar(5, 3, (x, y) =>
            x + y < 2 || x + y > 4 ? Color.clear : x == 2 ? new Color(0.83f, 0.72f, 0.32f) : new Color(0.47f, 0.59f, 0.23f));
        var papel = Gerar(5, 4, (x, y) => x == 4 && y == 3 ? Color.clear :
            y == 1 ? new Color(0.65f, 0.67f, 0.72f) : new Color(0.97f, 0.94f, 0.79f));
        var ave = Gerar(7, 3, (x, y) =>
            y == Mathf.Abs(x - 3) / 2 ? new Color(0.12f, 0.16f, 0.22f) : Color.clear);

        Adicionar(Tipo.Nuvem, nuvem, ambiente == Ambiente.Chuva ? 6 : 4, -92);
        switch (ambiente)
        {
            case Ambiente.Manha:
                Adicionar(Tipo.Rajada, pixel, 18, -65);
                Adicionar(Tipo.Folha, folha, 20, -62);
                Adicionar(Tipo.Papel, papel, 5, -61);
                break;
            case Ambiente.Menu:
            case Ambiente.Tarde:
            case Ambiente.Entardecer:
            case Ambiente.Grafite:
                Adicionar(Tipo.Folha, folha, 9, -63);
                Adicionar(Tipo.Passaro, ave, 4, -70);
                if (ambiente != Ambiente.Grafite) Adicionar(Tipo.Sombra, nuvem, 4, -88);
                break;
            case Ambiente.Chuva:
                Adicionar(Tipo.Gota, pixel, 145, -60);
                Adicionar(Tipo.Gota, pixel, 28, 35);
                Adicionar(Tipo.Poco, pixel, 20, -59);
                break;
            case Ambiente.Noite:
                Adicionar(Tipo.Folha, folha, 6, -63);
                Adicionar(Tipo.Luz, pixel, 5, -64);
                break;
        }
        LateUpdate();
    }

    Sprite Gerar(int largura, int altura, System.Func<int, int, Color> cor)
    {
        var textura = new Texture2D(largura, altura, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
        };
        for (int y = 0; y < altura; y++)
            for (int x = 0; x < largura; x++)
                textura.SetPixel(x, y, cor(x, y));
        textura.Apply(false, true);
        var sprite = Sprite.Create(textura, new Rect(0, 0, largura, altura), new Vector2(0.5f, 0.5f), 20f);
        recursosGerados.Add(sprite);
        recursosGerados.Add(textura);
        return sprite;
    }

    SpriteRenderer Render(string nome, Sprite sprite, int ordem)
    {
        var objeto = new GameObject(nome);
        objeto.transform.SetParent(transform, false);
        var renderer = objeto.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = ordem;
        return renderer;
    }

    void Adicionar(Tipo tipo, Sprite sprite, int total, int ordem)
    {
        for (int i = 0; i < total; i++)
        {
            particulas.Add(new Particula
            {
                tipo = tipo,
                renderer = Render(tipo.ToString(), sprite, ordem),
                origem = new Vector2((i + 0.5f) / total, Random.value),
                fase = Random.value,
                periodo = Random.Range(0.75f, 1.25f),
                tamanho = Random.Range(0.7f, 1.3f)
            });
        }
    }

    void LateUpdate()
    {
        if (cam == null) return;
        tempo += Time.deltaTime;
        transform.position = new Vector3(cam.transform.position.x, 0, 1);
        float meiaAltura = cam.orthographicSize;
        float meiaLargura = meiaAltura * cam.aspect;
        float alturaArte = Mathf.Max((meiaAltura + 0.25f - CentroY) / Piso,
            (meiaAltura + 0.25f + CentroY) / (1f - Piso));
        float larguraArte = Mathf.Max(alturaArte * 16f / 9f, meiaLargura * 2f + 0.5f + 2f * Mathf.Abs(DeslocamentoCinematico));
        if (fundo.sprite != null)
        {
            Vector2 tamanho = fundo.sprite.bounds.size;
            fundo.transform.localScale = new Vector3(larguraArte / tamanho.x, alturaArte / tamanho.y, 1);
            fundo.transform.localPosition = new Vector3(DeslocamentoCinematico, alturaArte * (0.5f - Piso), 0);
            Color tinta = ambiente == Ambiente.Menu ? new Color(0.84f, 0.91f, 0.98f) : Color.white;
            float luz = Mathf.Lerp(0.91f, 1f, Mathf.PerlinNoise(tempo * 0.09f, 3f));
            fundo.color = new Color(tinta.r * luz, tinta.g * luz, tinta.b * luz) * LuzCinematica;
        }

        foreach (var p in particulas) Animar(p, meiaLargura, meiaAltura, larguraArte, alturaArte);
    }

    // Coordenadas normalizadas mantêm os efeitos distribuídos mesmo com o zoom do Versus.
    void Animar(Particula p, float meiaLargura, float meiaAltura, float larguraArte, float alturaArte)
    {
        float x = p.origem.x, y = p.origem.y;
        float t = tempo * p.periodo;
        float nt = Mathf.Repeat(p.fase + t * 0.16f, 1f);
        float alfa = 1f, rotacao = 0f;
        Vector2 escala = Vector2.one * p.tamanho;
        Color cor = Color.white;
        switch (p.tipo)
        {
            case Tipo.Nuvem:
                x = Mathf.Repeat(x - t * (ambiente == Ambiente.Manha ? 0.065f : 0.024f), 1.2f) - 0.10f;
                y = 0.74f + y * 0.32f;
                alfa = ambiente == Ambiente.Noite ? 0.12f : 0.23f;
                break;
            case Tipo.Folha:
            case Tipo.Papel:
                x = Mathf.Repeat(x - t * (ambiente == Ambiente.Manha ? 0.37f : 0.07f), 1.08f) - 0.04f;
                y = 0.19f + Mathf.Repeat(y - t * 0.075f, 1f) * 0.64f + 0.035f * Mathf.Sin(t * 3f + p.fase * 6f);
                rotacao = t * 135f + p.fase * 360f;
                alfa = ambiente == Ambiente.Menu ? 0.65f : 0.88f;
                break;
            case Tipo.Rajada:
                x = Mathf.Repeat(x - t * 0.52f, 1.15f) - 0.075f;
                escala = new Vector2(13f * p.tamanho, 1f);
                alfa = Mathf.Sin(nt * Mathf.PI) * 0.26f;
                break;
            case Tipo.Passaro:
                x = Mathf.Repeat(tempo * 0.043f + 0.026f * x, 1.08f) - 0.04f;
                y = 0.82f + p.origem.x * 0.055f + 0.015f * Mathf.Sin(t * 2f + y * 5f);
                escala.y *= Mathf.Sin(t * 15f) >= 0 ? 1 : -1;
                alfa = 0.7f;
                break;
            case Tipo.Gota:
                nt = Mathf.Repeat(p.fase + t * 1.52f, 1f);
                x -= nt * 0.11f;
                y = 1.05f - nt * (1.12f - 0.32f * y);
                escala = new Vector2(0.8f, 7f * p.tamanho);
                rotacao = -14;
                cor = new Color(0.69f, 0.82f, 1f);
                alfa = p.renderer.sortingOrder > 0 ? 0.31f : 0.55f;
                break;
            case Tipo.Poco:
                y *= 0.19f;
                escala = new Vector2(3f + nt * 16f * p.tamanho, 0.72f);
                cor = new Color(0.69f, 0.83f, 1f);
                alfa = Mathf.Sin(nt * Mathf.PI) * 0.29f;
                break;
            case Tipo.Sombra:
                x = Mathf.Lerp(0.08f, 0.92f, x) + 0.019f * Mathf.Sin(t * 1.3f + p.fase * 6.28f);
                y = 0.12f + y * 0.11f;
                escala = new Vector2(0.98f * p.tamanho, 0.32f);
                rotacao = 4f * Mathf.Sin(t * 1.6f + p.fase * 6.28f);
                cor = new Color(0.20f, 0.27f, 0.26f);
                alfa = 0.16f;
                break;
            case Tipo.Luz:
                float janelaX = 0.43f + x * 0.23f;
                float janelaY = 0.69f;
                p.renderer.transform.localPosition = new Vector3((janelaX - 0.5f) * larguraArte, (janelaY - Piso) * alturaArte);
                p.renderer.transform.localScale = new Vector3(2.9f, 2.3f);
                p.renderer.color = new Color(1f, 0.73f, 0.42f, Mathf.Lerp(0.12f, 0.55f, Mathf.PerlinNoise(t * 0.12f, x * 100)));
                return;
        }
        var tr = p.renderer.transform;
        tr.localPosition = new Vector3((x * 2f - 1f) * meiaLargura, CentroY + (y * 2f - 1f) * meiaAltura);
        tr.localScale = new Vector3(escala.x, escala.y, 1);
        tr.localRotation = Quaternion.Euler(0, 0, rotacao);
        cor.a = alfa;
        p.renderer.color = cor;
    }

    void OnDestroy()
    {
        foreach (var recurso in recursosGerados) Destroy(recurso);
    }
}
