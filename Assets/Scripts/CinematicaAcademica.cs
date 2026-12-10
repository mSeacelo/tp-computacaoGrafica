using UnityEngine;

public enum TipoCinematica { Abertura, Ingresso, Formatura }

/// Encena atores visuais e partículas em tempo real, sem instanciar lutadores.
public sealed class CinematicaAcademica
{
    const string Pasta = "Academico/Cinema/";
    const int Quantidade = 36;
    readonly SpriteRenderer[] particulas = new SpriteRenderer[Quantidade];
    readonly SpriteRenderer[] holofotes = new SpriteRenderer[3];
    readonly Sprite[] caminhada, repouso, perfil, beca, motivos;
    readonly SpriteRenderer ator, chefe, palco, capelo, diploma;
    readonly Sprite ponto, feixe;
    readonly Texture2D texturaPonto, texturaFeixe;
    readonly Vector2 posicaoChefe;
    readonly Vector2 posicaoVencedor;
    readonly GameObject raiz;
    readonly Camera camera;
    readonly float larguraChefe, alturaChefe;
    readonly Personagem graduando;
    readonly Color[] confetes =
    {
        new Color(1f, 0.79f, 0.37f), new Color(0.41f, 0.8f, 0.78f),
        new Color(0.92f, 0.47f, 0.65f), new Color(0.63f, 0.62f, 0.97f)
    };

    public TipoCinematica Tipo { get; }
    public int Cena { get; private set; }
    public float Duracao => Tipo == TipoCinematica.Abertura ? 10.6f : Tipo == TipoCinematica.Ingresso ? 19f : 17.3f;
    public float DeslocamentoFundo { get; private set; }

    public CinematicaAcademica(TipoCinematica tipo, Personagem personagem, Camera camera,
        Vector2 posicaoChefe = default, Vector2 posicaoVencedor = default, Sprite formaFinal = null)
    {
        Tipo = tipo;
        graduando = personagem;
        this.camera = camera;
        this.posicaoChefe = posicaoChefe;
        this.posicaoVencedor = posicaoVencedor;
        raiz = new GameObject("Cinemática — " + tipo);
        ponto = CriarPixel(out texturaPonto);
        for (int i = 0; i < particulas.Length; i++) particulas[i] = Render("Partícula " + i, 14);

        if (tipo == TipoCinematica.Abertura)
        {
            feixe = CriarFeixe(out texturaFeixe);
            for (int i = 0; i < holofotes.Length; i++)
            {
                holofotes[i] = Render("Holofote " + i, -31);
                holofotes[i].sprite = feixe;
            }
            return;
        }

        string nome = personagem.ToString();
        caminhada = Lutador.Quadros(nome, "Walk_side_right");
        repouso = Lutador.Quadros(nome, "Idle_front");
        perfil = Lutador.Quadros(nome, "Idle_side_right");
        motivos = new[] { Arte("Vetor"), Arte("Vertice"), Arte("FitaNova"), Arte("Curriculo"), Arte("Livro") };
        ator = Render("Protagonista", 10);
        if (tipo != TipoCinematica.Formatura) return;

        beca = new Sprite[5];
        for (int i = 0; i < beca.Length; i++) beca[i] = Resources.Load<Sprite>(Pasta + "Beca" + nome + "_" + i);
        chefe = Render("TCC dissolvendo", 9);
        chefe.sprite = formaFinal;
        larguraChefe = 2.3f;
        alturaChefe = 3.7f;
        palco = Render("Palco de formatura", 3);
        palco.sprite = Resources.Load<Sprite>(Pasta + "Palco");
        capelo = Render("Capelo", 18);
        capelo.sprite = Resources.Load<Sprite>(Pasta + "Capelo");
        diploma = Render("Diploma", 18);
        diploma.sprite = Resources.Load<Sprite>(Pasta + "Diploma");
    }

    static Sprite Arte(string nome) => ObstaculoCurricular.SpriteDe("Redesign/" + nome);

    SpriteRenderer Render(string nome, int ordem)
    {
        var objeto = new GameObject(nome);
        objeto.transform.SetParent(raiz.transform, false);
        var sprite = objeto.AddComponent<SpriteRenderer>();
        sprite.sortingOrder = ordem;
        return sprite;
    }

    static Sprite CriarPixel(out Texture2D t)
    {
        t = new Texture2D(1, 1) { filterMode = FilterMode.Point };
        t.SetPixel(0, 0, Color.white);
        t.Apply(false, true);
        return Sprite.Create(t, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1);
    }

    static Sprite CriarFeixe(out Texture2D t)
    {
        const int largura = 48, altura = 96;
        t = new Texture2D(largura, altura) { filterMode = FilterMode.Point };
        for (int y = 0; y < altura; y++)
            for (int x = 0; x < largura; x++)
            {
                float h = y / (altura - 1f);
                float abertura = Mathf.Lerp(0.075f, 0.48f, h);
                float borda = Mathf.Clamp01((abertura - Mathf.Abs(x / (largura - 1f) - 0.5f)) * 23f);
                float luz = borda * (1f - h * 0.68f);
                float dither = ((x + y) & 1) * 0.14f;
                float alfa = Mathf.Clamp01(Mathf.Floor(luz * 8f + dither) / 8f);
                t.SetPixel(x, y, new Color(0.68f, 0.82f, 1f, alfa));
            }
        t.Apply(false, true);
        return Sprite.Create(t, new Rect(0, 0, largura, altura), new Vector2(0.5f, 0), 12);
    }

    public int CenaEm(float t)
    {
        if (Tipo == TipoCinematica.Abertura) return 0;
        if (Tipo == TipoCinematica.Formatura) return t < 3.6f ? 0 : t < 8.7f ? 1 : 2;
        return Mathf.Clamp((int)(t / (Duracao / 5f)), 0, 4);
    }

    public float TempoNaCena(float t)
    {
        if (Tipo == TipoCinematica.Formatura)
            return t - (Cena == 0 ? 0 : Cena == 1 ? 3.6f : 8.7f);
        if (Tipo == TipoCinematica.Ingresso) return t - Cena * Duracao / 5f;
        return t;
    }

    public void Atualizar(float t)
    {
        Cena = CenaEm(t);
        float local = TempoNaCena(t);
        if (Tipo == TipoCinematica.Abertura) Abertura(t);
        else if (Tipo == TipoCinematica.Ingresso) Ingresso(t, local);
        else Formatura(t, local);
    }

    void CameraEm(float x, float tamanho)
    {
        DeslocamentoFundo = -x * 0.34f;
        camera.orthographicSize = Mathf.Max(tamanho, 4.9f / camera.aspect);
        camera.transform.position = new Vector3(x, 2.5f, -10);
    }

    void Abertura(float t)
    {
        float chegada = Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / Duracao));
        CameraEm(Mathf.Lerp(-0.95f, 0.83f, chegada), Mathf.Lerp(5.5f, 4.36f, chegada));
        float abertura = Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / 1.65f));
        for (int i = 0; i < holofotes.Length; i++)
        {
            var luz = holofotes[i];
            luz.transform.position = new Vector3((i - 1) * 4.2f, -0.45f, 0);
            luz.transform.rotation = Quaternion.Euler(0, 0, (i - 1) * 14f + Mathf.Sin(t * 0.67f + i * 2.2f) * 35f);
            luz.transform.localScale = new Vector3(0.92f, 1.25f, 1);
            luz.color = new Color(0.81f, 0.89f, 1f, abertura * (0.31f + 0.12f * i));
        }
        for (int i = 0; i < particulas.Length; i++)
        {
            float x = Semente(i, 1) * 15f - 7.5f + Mathf.Sin(t * 0.6f + i) * 0.38f;
            float y = Mathf.Repeat(Semente(i, 2) * 6f + t * 0.21f, 6f) + 1.7f;
            float alfa = abertura * (0.22f + 0.53f * Mathf.Abs(Mathf.Sin(t * 1.2f + i)));
            Aplicar(particulas[i], ponto, new Vector2(x, y), 0.04f + Semente(i, 3) * 0.05f,
                i * 31, new Color(1f, 0.8f, 0.45f, alfa));
        }
    }

    void Ingresso(float t, float local)
    {
        float x = Mathf.Lerp(-4.35f, 1.55f, Mathf.Clamp01(t / 8.2f));
        float y = 0.98f;
        bool andando = Cena < 2;
        CameraEm(Mathf.Lerp(-0.85f, 0.74f, Mathf.Clamp01(t / 15.2f)), Cena == 4 ? 4.26f : 4.55f);
        QuadroAtor(andando ? caminhada : Cena == 4 ? perfil : repouso, t, new Vector2(x, y));
        for (int i = 0; i < particulas.Length; i++)
        {
            var item = particulas[i];
            item.enabled = Cena == 2 && i < 16 || Cena == 3 && i < motivos.Length;
            if (!item.enabled) continue;
            if (Cena == 2)
            {
                float progresso = Mathf.SmoothStep(0, 1, Mathf.Clamp01((local - i * 0.055f) / 1.35f));
                float angulo = local * 1.1f + i * 1.94f;
                var p = new Vector2(x + Mathf.Cos(angulo) * (1 + i % 4 * 0.48f) * progresso,
                    y + 1.3f + Mathf.Sin(angulo) * (0.8f + i % 3 * 0.27f));
                Aplicar(item, motivos[i % motivos.Length], p, 0.5f * progresso, Mathf.Sin(angulo) * 24f,
                    new Color(0.93f, 0.91f, 1f, progresso * 0.83f));
            }
            else
            {
                float entrada = Mathf.SmoothStep(0, 1, Mathf.Clamp01((local - i * 0.28f) / 0.65f));
                float espaco = Mathf.Min(1.64f, camera.orthographicSize * camera.aspect * 0.31f);
                var p = new Vector2(camera.transform.position.x + (i - 2) * espaco,
                    3.66f + Mathf.Sin(local * 2.8f + i) * 0.13f);
                Aplicar(item, motivos[i], p, entrada * 0.78f, 0, new Color(1, 1, 1, entrada));
            }
        }
    }

    void Formatura(float t, float local)
    {
        chefe.enabled = Cena == 0 && chefe.sprite != null;
        palco.enabled = Cena == 2 && palco.sprite != null;
        capelo.enabled = false;
        diploma.enabled = false;
        if (Cena == 0)
        {
            float dissolucao = Mathf.SmoothStep(0, 1, Mathf.Clamp01(local / 2.45f));
            CameraEm(Mathf.Lerp(0, posicaoChefe.x * 0.17f, dissolucao), Mathf.Lerp(4.65f, 4.37f, dissolucao));
            var heroi = new Vector2(posicaoVencedor.x, posicaoVencedor.y + 0.98f);
            QuadroAtor(repouso, local * 0.43f, heroi);
            if (chefe.enabled)
            {
                chefe.transform.position = posicaoChefe + Vector2.up * alturaChefe * 0.5f;
                Vector2 tamanho = chefe.sprite.bounds.size;
                chefe.transform.localScale = new Vector3(larguraChefe / tamanho.x, alturaChefe / tamanho.y, 1f);
                chefe.color = new Color(1f, Mathf.Lerp(1f, 0.85f, dissolucao), 0.92f, 1 - dissolucao);
            }
            for (int i = 0; i < particulas.Length; i++)
            {
                float atraso = Semente(i, 3) * 0.82f;
                float idade = Mathf.Max(0, local - atraso) * 0.55f;
                float angulo = Semente(i, 1) * Mathf.PI * 2f;
                var p = posicaoChefe + new Vector2(Mathf.Cos(angulo) * idade * (1.4f + Semente(i, 4)),
                    0.5f + Semente(i, 5) * 3f + Mathf.Sin(angulo) * idade - idade * idade * 0.47f);
                float alfa = Mathf.Clamp01(idade * 7f) * (1 - Mathf.InverseLerp(0.75f, 1.85f, idade));
                Aplicar(particulas[i], i % 3 == 0 ? motivos[4] : Arte("Artigo"), p,
                    0.27f + Semente(i, 2) * 0.39f, angulo * Mathf.Rad2Deg + idade * 100f, new Color(1, 1, 1, alfa));
            }
        }
        else if (Cena == 1)
        {
            float andamento = Mathf.Clamp01(local / 5.1f);
            float x = Mathf.Lerp(-4.25f, 3.18f, andamento);
            CameraEm(Mathf.Lerp(-0.92f, 1.12f, andamento), 4.55f);
            QuadroAtor(caminhada, local, new Vector2(x, 0.98f));
            for (int i = 0; i < particulas.Length; i++)
            {
                particulas[i].enabled = i < motivos.Length;
                if (i >= motivos.Length) continue;
                float ponto = (i - 2f) * 1.72f;
                float alfa = 1 - Mathf.Clamp01(Mathf.Abs(x - ponto) / 3.2f);
                Aplicar(particulas[i], motivos[i], new Vector2(ponto, 2.85f + Mathf.Sin(local * 2f + i) * 0.14f),
                    0.56f, 0, new Color(1, 1, 1, alfa));
            }
        }
        else Cerimonia(local);
    }

    void Cerimonia(float t)
    {
        CameraEm(0, Mathf.Lerp(4.72f, 4.15f, Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / 4.6f))));
        palco.transform.position = new Vector3(0, 0.72f);
        palco.transform.localScale = Vector3.one * Mathf.Min(1.27f, camera.orthographicSize * camera.aspect * 0.212f);
        float x = Mathf.Lerp(-4.05f, 0, Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / 2.75f)));
        float salto = t > 6.0f ? Mathf.Max(0f, Mathf.Sin(Mathf.Clamp01((t - 6.0f) / 0.65f) * Mathf.PI)) * 0.32f : 0f;
        var posicao = new Vector2(x, 1.24f + salto);
        int pose = t < 2.75f ? (int)(t * 7f) % 2 : t < 4.05f ? 2 : t < 5.55f ? 3 : 4;
        ator.sprite = beca[pose];
        ator.transform.position = posicao;
        ator.transform.localScale = Vector3.one * 0.625f;

        diploma.enabled = t >= 3f && t < 4.05f;
        if (diploma.enabled)
        {
            float entrega = Mathf.SmoothStep(0, 1, Mathf.Clamp01((t - 3f) / 1.05f));
            diploma.transform.position = new Vector3(Mathf.Lerp(2.65f, 0.57f, entrega),
                Mathf.Lerp(2.65f, graduando == Personagem.Davi ? 1.08f : 1.45f, entrega) + Mathf.Sin(entrega * Mathf.PI) * 0.22f);
            diploma.transform.localScale = Vector3.one * 0.52f;
            diploma.transform.rotation = Quaternion.Euler(0, 0, Mathf.Lerp(30, 0, entrega));
        }

        capelo.enabled = t >= 5.55f;
        if (capelo.enabled)
        {
            float voo = t - 5.55f;
            float altura = (graduando == Personagem.Davi ? 2.66f : 3.06f) + 4.65f * voo - 2.1f * voo * voo;
            capelo.enabled = altura > 0.34f;
            capelo.transform.position = new Vector3(voo * 0.96f, altura);
            capelo.transform.localScale = Vector3.one * 0.64f;
            capelo.transform.rotation = Quaternion.Euler(0, 0, 165f * voo);
        }

        for (int i = 0; i < particulas.Length; i++)
        {
            float idade = t - 3.9f - Semente(i, 1) * 1.15f;
            particulas[i].enabled = idade >= 0f;
            if (idade < 0) continue;
            float y = 6.4f - Mathf.Repeat(idade * (0.78f + Semente(i, 2)), 6.3f);
            float dispersao = Mathf.Min(7.2f, camera.orthographicSize * camera.aspect - 0.4f);
            float px = (Semente(i, 3) * 2f - 1f) * dispersao + Mathf.Sin(idade * 2f + i) * 0.27f;
            Aplicar(particulas[i], ponto, new Vector2(px, y), 0.08f + 0.06f * Semente(i, 4), idade * 160f + i * 17f,
                confetes[i % confetes.Length]);
        }
    }

    void QuadroAtor(Sprite[] quadros, float t, Vector2 pos)
    {
        ator.sprite = quadros.Length == 0 ? null : quadros[(int)(t * 8f) % quadros.Length];
        ator.transform.position = pos;
        ator.transform.localScale = Vector3.one * 2.5f;
    }

    static float Semente(int i, int a) => Mathf.Repeat(Mathf.Sin(i * 17.13f + a * 7.39f) * 231.721f, 1);

    static void Aplicar(SpriteRenderer sr, Sprite sprite, Vector2 pos, float escala, float rotacao, Color cor)
    {
        sr.enabled = escala > 0 && sprite != null && cor.a > 0;
        if (!sr.enabled) return;
        sr.sprite = sprite;
        sr.color = cor;
        var tr = sr.transform;
        tr.position = pos;
        tr.localScale = Vector3.one * escala;
        tr.rotation = Quaternion.Euler(0, 0, rotacao);
    }

    public void Encerrar()
    {
        raiz.SetActive(false);
        Object.Destroy(raiz);
        Object.Destroy(ponto);
        Object.Destroy(texturaPonto);
        if (feixe != null) Object.Destroy(feixe);
        if (texturaFeixe != null) Object.Destroy(texturaFeixe);
    }
}
