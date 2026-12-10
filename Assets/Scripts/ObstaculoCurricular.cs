using System.Collections.Generic;
using UnityEngine;

/// Perigo físico da campanha. A caixa anunciada é a mesma usada para colisão e dano.
public sealed class ObstaculoCurricular : MonoBehaviour
{
    public static readonly List<ObstaculoCurricular> Ativos = new List<ObstaculoCurricular>();
    static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
    Boss dono;
    SpriteRenderer visual, marca;
    Sprite arteArmada;
    Vector2 origem, velocidade, tamanho;
    float tempo, aviso, duracao, brilhoAte, larguraCaixa;
    int dano, resistencia;
    bool atingiuJogador, barreira;

    public Bounds Caixa => new Bounds(transform.position, new Vector2(larguraCaixa, tamanho.y));
    bool Armado => tempo >= aviso;

    public static Sprite SpriteDe(string nome)
    {
        if (!sprites.TryGetValue(nome, out var sprite))
            sprites[nome] = sprite = Resources.Load<Sprite>("Academico/" + nome);
        return sprite;
    }

    public static ObstaculoCurricular Criar(Boss dono, string sprite, Vector2 origem, Vector2 tamanho,
        Vector2 velocidade, float aviso, float duracao, int dano, int resistencia = 0, bool barreira = false, float fracaoLargura = 1f, string trocaPorProximidade = null)
    {
        var objeto = new GameObject(sprite);
        objeto.transform.SetParent(dono.transform.parent, false);
        objeto.transform.position = origem;
        var obstaculo = objeto.AddComponent<ObstaculoCurricular>();
        obstaculo.dono = dono;
        obstaculo.origem = origem;
        obstaculo.tamanho = tamanho;
        obstaculo.larguraCaixa = tamanho.x * fracaoLargura;
        obstaculo.velocidade = velocidade;
        obstaculo.aviso = aviso;
        obstaculo.duracao = duracao;
        obstaculo.dano = dano;
        obstaculo.resistencia = resistencia;
        obstaculo.barreira = barreira;
        if (trocaPorProximidade != null) obstaculo.arteArmada = SpriteDe(trocaPorProximidade);
        obstaculo.visual = obstaculo.Render("Obstáculo", SpriteDe(sprite), tamanho, 15);
        obstaculo.visual.color = new Color(1f, 0.89f, 0.63f, 0.40f);
        obstaculo.marca = PosesDeCombate.MarcarChao(origem.x, obstaculo.larguraCaixa,
            resistencia > 0 ? new Color(1f, 0.81f, 0.39f) : new Color(1f, 0.39f, 0.24f));
        obstaculo.marca.transform.SetParent(objeto.transform, true);
        return obstaculo;
    }

    SpriteRenderer Render(string nome, Sprite sprite, Vector2 dimensoes, int ordem)
    {
        var objeto = new GameObject(nome);
        objeto.transform.SetParent(transform, false);
        var renderer = objeto.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite != null ? sprite : Elementos.Circulo();
        Vector2 natural = renderer.sprite.bounds.size;
        objeto.transform.localScale = new Vector3(dimensoes.x / natural.x, dimensoes.y / natural.y, 1);
        renderer.sortingOrder = ordem;
        return renderer;
    }

    void OnEnable() => Ativos.Add(this);
    void OnDisable() => Ativos.Remove(this);

    void Update()
    {
        if (!Jogo.Rodando) return;
        if (dono == null || dono.Morto) { Remover(); return; }
        tempo += Time.deltaTime;
        if (tempo >= aviso + duracao) { Remover(); return; }

        if (arteArmada != null && !Armado && Jogo.Inst.jogador != null &&
            Mathf.Abs(Jogo.Inst.jogador.transform.position.x - origem.x) <= 1.38f)
            tempo = Mathf.Max(tempo, aviso - 0.36f);

        marca.enabled = !Armado;
        if (!Armado)
        {
            float pulso = 0.34f + 0.22f * Mathf.Abs(Mathf.Sin(tempo * 13f));
            visual.color = new Color(1f, 0.89f, 0.63f, pulso);
            return;
        }

        if (arteArmada != null)
        {
            visual.sprite = arteArmada;
            Vector2 natural = arteArmada.bounds.size;
            visual.transform.localScale = new Vector3(tamanho.x / natural.x, tamanho.y / natural.y, 1);
            arteArmada = null;
        }

        Vector3 anterior = transform.position;
        Vector2 destino = origem + velocidade * (tempo - aviso);
        if (velocidade.y < 0f) destino.y = Mathf.Max(tamanho.y * 0.5f, destino.y);
        transform.position = destino;
        if (Mathf.Abs(destino.x) > Lutador.LimiteArena + tamanho.x * 0.5f)
        {
            Remover();
            return;
        }
        float final = Mathf.InverseLerp(aviso + duracao - 0.2f, aviso + duracao, tempo);
        visual.color = tempo < brilhoAte ? new Color(1f, 0.66f, 0.45f) : new Color(1, 1, 1, 1f - final * 0.26f);
        var jogador = Jogo.Inst.jogador;
        if (jogador == null || jogador.Morto || atingiuJogador || dano <= 0) return;
        var percurso = Caixa;
        percurso.Encapsulate(new Bounds(anterior, new Vector2(larguraCaixa, tamanho.y)));
        if (!percurso.Intersects(jogador.Caixa)) return;
        int sentido = jogador.transform.position.x < transform.position.x ? -1 : 1;
        atingiuJogador = jogador.ReceberDano(dano, Elemento.Terra, new Vector2(sentido * 2.1f, 1.4f), dono);
        if (atingiuJogador) brilhoAte = tempo + 0.12f;
    }

    public static float LimitarPassagem(Jogador jogador, Vector3 anterior, Vector3 destino)
    {
        float x = destino.x;
        if (Mathf.Approximately(anterior.x, x) || !Jogo.Rodando) return x;
        float raio = jogador.tamanho.x * 0.5f;
        foreach (var obstaculo in Ativos)
        {
            if (!obstaculo.Armado || !obstaculo.barreira) continue;
            Bounds caixa = obstaculo.Caixa;
            if (destino.y >= caixa.max.y || destino.y + jogador.tamanho.y <= caixa.min.y) continue;
            if (anterior.x + raio <= caixa.min.x && x + raio > caixa.min.x)
                x = caixa.min.x - raio;
            else if (anterior.x - raio >= caixa.max.x && x - raio < caixa.max.x)
                x = caixa.max.x + raio;
        }
        return x;
    }

    public static bool Golpear(Bounds golpe, int dano, Lutador atacante, bool pararNoPrimeiro,
        HashSet<ObstaculoCurricular> atingidos)
    {
        if (!(atacante is Jogador) || Ativos.Count == 0) return false;
        bool acertou = false;
        for (int i = Ativos.Count - 1; i >= 0; i--)
        {
            var obstaculo = Ativos[i];
            if (!obstaculo.Armado || obstaculo.resistencia <= 0 || !golpe.Intersects(obstaculo.Caixa) ||
                !atingidos.Add(obstaculo)) continue;
            obstaculo.resistencia -= dano;
            obstaculo.brilhoAte = obstaculo.tempo + 0.12f;
            if (obstaculo.resistencia <= 0) obstaculo.Remover();
            acertou = true;
            if (pararNoPrimeiro) break;
        }
        return acertou;
    }

    public void Remover()
    {
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
