using UnityEngine;

/// Oponente da campanha com padrões de combate e arte próprios de cada disciplina.
public class Boss : Lutador
{
    enum EstadoAutomato { Leitura, Rejeicao, Reinicio }

    const float DuracaoDespertar = 2.8f;
    const int TotalPaginas = 12;
    DadosFase dados;
    SpriteRenderer[] paginas;
    Sprite figura;
    float proximoAtaque, despertarAte, avisoAte;
    int padrao;
    EstadoAutomato estadoAutomato;

    public bool FinalDaCampanha => dados.desafio == Desafio.Tcc;
    public bool Etapa2 { get; private set; }
    public bool Transformando => Time.time < despertarAte;
    public float ProgressoDespertar => Mathf.Clamp01(1f - (despertarAte - Time.time) / DuracaoDespertar);
    public string Aviso { get; private set; }
    public string Instrucao { get; private set; }
    public bool MostrandoAviso => !Morto && Time.time < avisoAte;
    public string Etapa => FinalDaCampanha ? (Etapa2 ? "TCC II — Defesa" : "TCC I — Projeto de pesquisa") : dados.titulo;
    protected override bool TemFraquezaElemental => false;
    protected override float MultRecuo => Etapa2 ? 0.24f : 0.46f;
    protected override float InvulAposDano => 0.12f;

    public void Iniciar(DadosFase fase)
    {
        dados = fase;
        nome = fase.boss;
        time = 1;
        tamanho = fase.porte;
        vidaMax = fase.vida;
        velocidade = fase.velocidade;
        Direcao = -1;
        figura = ObstaculoCurricular.SpriteDe(fase.sprite);
        Montar(null, Color.white, 9);
        Animar();
        proximoAtaque = Time.time + 3.2f;
    }

    protected override void Animar()
    {
        if (sr == null || figura == null) return;
        sr.sprite = figura;
        float t = Time.time;
        float pulso = Mathf.Sin(t * (Mathf.Abs(vel.x) > 0.2f ? 13f : 4f));
        float esticamento = 1f + pulso * 0.025f;
        float largura = tamanho.x * (dados.desafio == Desafio.Discreta ? 1.35f : 1.22f);
        visual.localScale = new Vector3(largura / figura.bounds.size.x,
            tamanho.y * esticamento / figura.bounds.size.y, 1f);
        visual.localPosition = new Vector3(0f, Morto ? 0.55f : tamanho.y * esticamento * 0.5f, 0f);
        float angulo = Morto ? 82f * Direcao : Mathf.Clamp(-vel.x * 2f + pulso * 1.7f, -9f, 9f);
        visual.localRotation = Quaternion.Euler(0f, 0f, angulo);
    }

    protected override int ModificarDano(int dano) =>
        FinalDaCampanha && !Etapa2 ? Mathf.Min(dano, vida - vidaMax / 2) : dano;

    public override bool ReceberDano(int dano, Elemento elemento, Vector2 forca, Lutador atacante)
    {
        if (Transformando || !base.ReceberDano(dano, elemento, forca, atacante)) return false;
        if (FinalDaCampanha && !Etapa2 && vida <= vidaMax / 2) IniciarEtapa2();
        return true;
    }

    void IniciarEtapa2()
    {
        despertarAte = Time.time + DuracaoDespertar;
        congeladoAte = atordoadoAte = 0f;
        vel = Vector2.zero;
        transform.position = new Vector3(transform.position.x, 0f);
        paginas = new SpriteRenderer[TotalPaginas];
        for (int i = 0; i < paginas.Length; i++)
        {
            var objeto = new GameObject("Material da pesquisa");
            objeto.transform.SetParent(transform, false);
            var renderer = objeto.AddComponent<SpriteRenderer>();
            renderer.sprite = ObstaculoCurricular.SpriteDe(i % 4 == 0 ? "Relogio" : i % 2 == 0 ? "Livros" : "Documento");
            renderer.sortingOrder = 12;
            paginas[i] = renderer;
        }
        Jogo.Inst.IniciarDespertar(DuracaoDespertar);
        AtualizarDespertar();
    }

    public void AtualizarDespertar()
    {
        float progresso = ProgressoDespertar;
        if (!Etapa2 && progresso >= 0.56f)
        {
            Etapa2 = true;
            figura = ObstaculoCurricular.SpriteDe("Banca");
            tamanho = new Vector2(2.15f, 3.7f);
            velocidade = 2.65f;
            padrao = 0;
            proximoAtaque = despertarAte + 0.65f;
            float limite = Lutador.LimiteArena - tamanho.x * 0.5f;
            transform.position = new Vector3(Mathf.Clamp(transform.position.x, -limite, limite), 0);
        }
        if (paginas == null) return;
        for (int i = 0; i < paginas.Length; i++)
        {
            var renderer = paginas[i];
            float angulo = i * Mathf.PI * 2f / paginas.Length + progresso * 6f;
            float raio = Mathf.Lerp(4.6f, 0.18f, Mathf.SmoothStep(0f, 1f, progresso));
            renderer.transform.localPosition = new Vector3(Mathf.Cos(angulo) * raio, 1.8f + Mathf.Sin(angulo) * raio * 0.58f);
            renderer.transform.localRotation = Quaternion.Euler(0, 0, angulo * Mathf.Rad2Deg);
            renderer.transform.localScale = Vector3.one * Mathf.Lerp(0.64f, 0.23f, progresso);
            renderer.color = new Color(1, 1, 1, Mathf.Sin(progresso * Mathf.PI));
            if (progresso >= 1f) Destroy(renderer.gameObject);
        }
        if (progresso >= 1f) paginas = null;
    }

    protected override void Update()
    {
        base.Update();
        var jogador = Jogo.Inst != null ? Jogo.Inst.jogador : null;
        if (!Jogo.Rodando || Morto || jogador == null || jogador.Morto || Transformando)
        {
            Mover(0);
            return;
        }

        float dx = jogador.transform.position.x - transform.position.x;
        Olhar(dx >= 0 ? 1 : -1);
        float distancia = Mathf.Abs(dx);
        Mover(MostrandoAviso ? 0f : distancia > 3.3f ? Direcao : distancia < 1.55f ? -Direcao * 0.6f : 0f);
        if (!PodeAtacar || Time.time < proximoAtaque) return;

        float alvo = jogador.transform.position.x;
        switch (dados.desafio)
        {
            case Desafio.Algoritmos: Algoritmos(alvo); break;
            case Desafio.Discreta: Discreta(alvo); break;
            case Desafio.Computacao: Automato(alvo); break;
            case Desafio.Estagio: Estagio(alvo); break;
            case Desafio.Tcc: Tcc(alvo); break;
        }
        padrao++;
        proximoAtaque = Time.time + (Etapa2 ? 2.32f : dados.intervalo);
    }

    void Anunciar(string nomeGolpe, string instrucao, float duracao = 1.65f)
    {
        Aviso = nomeGolpe;
        Instrucao = instrucao;
        avisoAte = Time.time + duracao;
        Mover(0);
    }

    float Fixar(float x, float largura) => Mathf.Clamp(x, -LimiteArena + largura * 0.5f, LimiteArena - largura * 0.5f);

    void Bloco(string sprite, float x, float largura, float altura, float aviso, float duracao,
        int dano, int resistencia = 0, bool barreira = false)
    {
        ObstaculoCurricular.Criar(this, sprite, new Vector2(Fixar(x, largura), altura * 0.5f),
            new Vector2(largura, altura), Vector2.zero, aviso, duracao, dano, resistencia, barreira);
    }

    void Disparo(string sprite, float x, float altura, float largura, float velocidadeX, float aviso, int dano,
        int resistencia = 0)
    {
        ObstaculoCurricular.Criar(this, sprite, new Vector2(Fixar(x, largura), altura),
            new Vector2(largura, 0.62f), new Vector2(velocidadeX, 0), aviso, (LimiteArena * 2f + 0.8f) / Mathf.Abs(velocidadeX),
            dano, resistencia);
    }

    void Queda(string sprite, float x, float aviso, int dano)
    {
        ObstaculoCurricular.Criar(this, sprite, new Vector2(Fixar(x, 0.86f), 4.65f),
            new Vector2(0.86f, 0.88f), Vector2.down * 8f, aviso, 0.92f, dano);
    }

    void Algoritmos(float alvo)
    {
        switch (padrao % 3)
        {
            case 0:
                Anunciar("Erro de Compilação", "Pule o bloco de código ou intercepte com um ataque.");
                Disparo("Codigo", transform.position.x, 0.48f, 0.78f, Direcao * 5.2f, 0.72f, 8, 12);
                break;
            case 1:
                Anunciar("Loop Infinito", "Dois blocos atravessam a arena no mesmo ritmo.");
                for (int i = 0; i < 2; i++)
                    Disparo("Codigo", -Direcao * LimiteArena, 0.55f, 0.72f, Direcao * 6.4f, 0.68f + i * 0.65f, 8, 12);
                break;
            default:
                Anunciar("Estouro de Memória", "Destrua a pilha ou pule por cima.");
                Bloco("Codigo", (alvo + transform.position.x) * 0.5f, 0.95f, 0.86f, 0.8f, 2f, 7, 14, true);
                break;
        }
    }

    void Discreta(float alvo)
    {
        float centro = Mathf.Clamp(alvo, -LimiteArena + 2.1f, LimiteArena - 2.1f);
        switch (padrao % 3)
        {
            case 0:
                Anunciar("Interseção de Conjuntos", "Afaste-se dos dois domínios marcados.");
                for (int i = -1; i <= 1; i += 2)
                    Bloco("Grafo", centro + i * 0.68f, 1.7f, 1.35f, 0.95f, 0.62f, 9);
                break;
            case 1:
                Anunciar("Negação Lógica", "As colunas mudam de posição após o primeiro aviso.");
                Bloco("Grafo", centro - 1.25f, 1.2f, 1.15f, 0.65f, 0.55f, 10);
                Bloco("Grafo", centro + 1.25f, 1.2f, 1.15f, 1.32f, 0.62f, 10);
                break;
            default:
                Anunciar("Grafo Conectado", "Pule as barreiras ou quebre os vértices.");
                for (int i = -1; i <= 1; i += 2)
                    Bloco("Grafo", centro + i * 1.5f, 0.95f, 0.95f, 0.85f, 2.1f, 8, 13, true);
                break;
        }
    }

    // Cada saída é determinada pelo estado atual, com retorno explícito ao estado inicial.
    void Automato(float alvo)
    {
        switch (estadoAutomato)
        {
            case EstadoAutomato.Leitura:
                Anunciar("Leitura — Fita de Turing", "Atravesse a fita horizontal com um pulo.");
                Disparo("Fita", -Direcao * LimiteArena, 0.48f, 1.24f, Direcao * 7.2f, 0.7f, 11);
                estadoAutomato = EstadoAutomato.Rejeicao;
                break;
            case EstadoAutomato.Rejeicao:
                Anunciar("Estado de Rejeição", "Saia da região marcada antes que a fita caia.");
                Queda("Fita", alvo, 0.72f, 13);
                Queda("Fita", alvo + Direcao * 1.3f, 0.94f, 10);
                estadoAutomato = EstadoAutomato.Reinicio;
                break;
            case EstadoAutomato.Reinicio:
                Anunciar("Reinício — Expressão Regular", "A sequência repete um bloco baixo e um alto.");
                Disparo("Fita", transform.position.x, 0.49f, 0.85f, Direcao * 7f, 0.72f, 10);
                Disparo("Fita", transform.position.x, 2.35f, 0.85f, Direcao * 7f, 1.16f, 12);
                estadoAutomato = EstadoAutomato.Leitura;
                break;
        }
    }

    void Estagio(float alvo)
    {
        switch (padrao % 3)
        {
            case 0:
                Anunciar("Acúmulo de Tarefas", "Desloque-se pelas lacunas entre os documentos.");
                float centro = Mathf.Clamp(alvo, -LimiteArena + 1.9f, LimiteArena - 1.9f);
                for (int i = -1; i <= 1; i++)
                    Queda("Documento", centro + 1.42f * i, 0.64f + (i + 1) * 0.22f, 12);
                break;
            case 1:
                Anunciar("Reunião Inesperada", "A pilha de relatórios bloqueia a passagem no chão.");
                Bloco("Documento", (alvo + transform.position.x) * 0.5f, 1.12f, 1.05f, 0.72f, 2.1f, 10, 16, true);
                Queda("Relogio", alvo, 0.95f, 11);
                break;
            default:
                Anunciar("Prazo Apertado", "Salte o relógio e freie antes da próxima marcação.");
                Disparo("Relogio", transform.position.x, 0.6f, 0.85f, Direcao * 8.8f, 0.6f, 13);
                Queda("Documento", alvo + Direcao * 1.55f, 1.1f, 11);
                break;
        }
    }

    void Tcc(float alvo)
    {
        if (Etapa2)
        {
            Defesa(alvo);
            return;
        }
        switch (padrao % 3)
        {
            case 0:
                Anunciar("Revisão Bibliográfica", "Livros se aproximam pelo chão e pelo alto.");
                Disparo("Livros", transform.position.x, 0.55f, 1.05f, Direcao * 6f, 0.75f, 11, 13);
                Disparo("Documento", transform.position.x, 2.4f, 0.82f, Direcao * 6.6f, 1.24f, 12);
                break;
            case 1:
                Anunciar("Referencial Teórico", "Quebre as pilhas de livros ou pule por cima.");
                Bloco("Livros", alvo - 1.05f, 0.95f, 0.96f, 0.85f, 1.95f, 10, 16, true);
                Bloco("Livros", alvo + 1.05f, 0.95f, 0.96f, 0.85f, 1.95f, 10, 16, true);
                break;
            default:
                Anunciar("Correções do Orientador", "Afaste-se das marcações dos artigos.");
                Queda("Documento", alvo, 0.75f, 11);
                Queda("Documento", alvo + Direcao * 1.5f, 1.08f, 11);
                break;
        }
    }

    void Defesa(float alvo)
    {
        switch (padrao % 4)
        {
            case 0:
                Anunciar("Correções da Banca", "Mantenha-se em movimento enquanto as páginas caem.");
                for (int i = 0; i < 3; i++)
                    Queda("Documento", alvo + Mathf.Sign(transform.position.x - alvo) * i * 1.35f,
                        0.64f + i * 0.24f, 13);
                break;
            case 1:
                Anunciar("Prazo Final", "Os relógios avançam em ondas a partir da borda.");
                for (int i = 0; i < 3; i++)
                    Disparo("Relogio", -Direcao * LimiteArena, 0.53f, 0.85f, Direcao * 8.6f, 0.66f + i * 0.42f, 13);
                break;
            case 2:
                Anunciar("Defesa Final", "Saia da faixa larga antes da apresentação.", 2.2f);
                Bloco("Livros", alvo, 3.2f, 2.0f, 1.42f, 0.56f, 21);
                break;
            default:
                Anunciar("Última Revisão", "Destrua a pilha ou pule e desvie das páginas.");
                Bloco("Livros", (alvo + transform.position.x) * 0.5f, 1.05f, 1f, 0.68f, 1.82f, 10, 15, true);
                Queda("Documento", alvo, 0.92f, 13);
                Disparo("Livros", transform.position.x, 2.37f, 1.14f, Direcao * 7.7f, 1.20f, 13);
                break;
        }
    }
}
