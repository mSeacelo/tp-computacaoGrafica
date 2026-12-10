using UnityEngine;

/// Oponente da campanha com padrões de combate e arte próprios de cada disciplina.
public class Boss : Lutador
{
    enum EstadoAutomato { Leitura, Rejeicao, Reinicio }
    enum Golpe { Comum, Pesado, Super }

    const float DuracaoDespertar = 3.6f;
    const int TotalPaginas = 24;
    DadosFase dados;
    float dificuldade = 1f;
    float BonusReacao => (1f - dificuldade) * 1.2f;
    float AvisoAdaptado(float aviso) => aviso + BonusReacao + Mathf.Max(0f, aviso - 0.6f) * (1f - dificuldade) * 0.6f;
    int DanoAdaptado(int dano) => Mathf.Max(1, Mathf.RoundToInt(dano * dificuldade));
    SpriteRenderer[] paginas;
    readonly Sprite[] poses = new Sprite[3];
    static AudioClip campainha;
    float proximoAtaque, despertarAte, inicioPreparo, fimPreparo;
    int padrao, golpesDesdeSuper;
    Golpe golpe;
    EstadoAutomato estadoAutomato, estadoEmExecucao;

    public bool FinalDaCampanha => dados.desafio == Desafio.Tcc;
    public bool Etapa2 { get; private set; }
    public bool Transformando => Time.time < despertarAte;
    public float ProgressoDespertar => Mathf.Clamp01(1f - (despertarAte - Time.time) / DuracaoDespertar);
    public string Aviso { get; private set; }
    public string Instrucao { get; private set; }
    public bool MostrandoAviso => !Morto && golpe == Golpe.Super && Time.time < fimPreparo;
    public float PulsoEspecial => MostrandoAviso ? Mathf.Sin(Mathf.InverseLerp(inicioPreparo, fimPreparo, Time.time) * Mathf.PI) : 0f;
    public string Etapa => Etapa2 ? "TCC II — A Defesa Final" : dados.titulo;
    protected override bool TemFraquezaElemental => false;
    protected override float MultRecuo => Etapa2 ? 0.24f : 0.46f;
    protected override float InvulAposDano => 0.12f;

    public void Iniciar(DadosFase fase, float dificuldade = 1f)
    {
        dados = fase;
        this.dificuldade = Mathf.Clamp(dificuldade, 0.75f, 1f);
        nome = fase.boss;
        time = 1;
        tamanho = fase.porte;
        vidaMax = Mathf.RoundToInt(fase.vida * this.dificuldade);
        velocidade = fase.velocidade;
        Direcao = -1;
        TrocarPoses(fase.sprite);
        Montar(null, Color.white, 9);
        Animar();
        proximoAtaque = Time.time + 3.2f + BonusReacao;
    }

    void TrocarPoses(string nomeSprite)
    {
        for (int i = 0; i < poses.Length; i++)
            poses[i] = ObstaculoCurricular.SpriteDe("Redesign/" + nomeSprite + "_" + i);
    }

    protected override void Animar()
    {
        if (sr == null || poses[0] == null) return;
        float t = Time.time;
        float frequencia = dados.desafio == Desafio.Computacao ? 11f : Mathf.Abs(vel.x) > 0.2f ? 8f : 4f;
        bool preparando = t < fimPreparo || Transformando && !Etapa2;
        int quadro = Morto ? 0 : preparando ? 2 : (int)(t * frequencia) % 2;
        if (!Morto && preparando && golpe != Golpe.Super && dados.desafio == Desafio.Computacao)
            quadro = (int)estadoEmExecucao;
        var sprite = poses[quadro];
        sr.sprite = sprite;

        float pulso = Mathf.Sin(t * frequencia);
        float altura = tamanho.y * (1f + (preparando && golpe == Golpe.Pesado ? -0.038f : 0.015f * pulso));
        float voo = dados.desafio == Desafio.Discreta ? 0.08f + pulso * 0.06f : 0f;
        float largura = tamanho.x * 1.08f;
        visual.localScale = new Vector3(largura / sprite.bounds.size.x, altura / sprite.bounds.size.y, 1);
        visual.localPosition = new Vector3(0, Morto ? 0.55f : altura * 0.5f + voo, 0);

        float angulo = dados.desafio == Desafio.Discreta ? pulso * 4f : -vel.x * 1.8f;
        if (Transformando && !Etapa2) angulo += Mathf.Sin(t * 36f) * 5f;
        visual.localRotation = Quaternion.Euler(0, 0, Morto ? 82f * Direcao : angulo);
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
            renderer.sprite = ObstaculoCurricular.SpriteDe("Redesign/" + (i % 5 == 0 ? "Horario" : i % 2 == 0 ? "Livro" : "Artigo"));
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
            TrocarPoses("Auditorio");
            Musica.Tocar("DefesaICEA", 0.8f);
            tamanho = new Vector2(2.15f, 3.7f);
            velocidade = 2.65f;
            padrao = golpesDesdeSuper = 0;
            fimPreparo = 0;
            proximoAtaque = despertarAte + 0.65f;
            float limite = Lutador.LimiteArena - tamanho.x * 0.5f;
            transform.position = new Vector3(Mathf.Clamp(transform.position.x, -limite, limite), 0);
        }
        if (paginas == null) return;
        for (int i = 0; i < paginas.Length; i++)
        {
            var renderer = paginas[i];
            float angulo = i * Mathf.PI * 2f / paginas.Length + progresso * 6f;
            float raio = Mathf.Lerp(4.6f + (i % 3) * 0.5f, 0.18f, Mathf.SmoothStep(0f, 1f, progresso));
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
        float movimento = distancia > 3.3f ? Direcao : distancia < 1.55f ? -Direcao * 0.6f : 0f;
        Mover(MostrandoAviso ? 0f : movimento);
        if (!PodeAtacar || Time.time < proximoAtaque) return;

        float alvo = jogador.transform.position.x;
        if ((!FinalDaCampanha || Etapa2) && golpesDesdeSuper >= (Etapa2 ? 4 : 6))
        {
            Superataque(alvo);
            golpesDesdeSuper = 0;
            proximoAtaque = Time.time + 3.65f / dificuldade;
            return;
        }

        Preparar(Golpe.Comum, 0.67f);
        switch (dados.desafio)
        {
            case Desafio.Algoritmos: Algoritmos(alvo); break;
            case Desafio.Discreta: Discreta(alvo); break;
            case Desafio.Computacao: Automato(alvo); break;
            case Desafio.Estagio: Estagio(alvo); break;
            case Desafio.Tcc: Tcc(alvo); break;
        }
        padrao++;
        golpesDesdeSuper++;
        proximoAtaque = Time.time + (Etapa2 ? 2.32f : dados.intervalo) / dificuldade;
    }

    void Preparar(Golpe tipo, float duracao)
    {
        golpe = tipo;
        inicioPreparo = Time.time;
        fimPreparo = inicioPreparo + duracao + BonusReacao;
    }

    void AnunciarSuper(string nomeGolpe, string instrucao, float preparo = 1.48f)
    {
        Preparar(Golpe.Super, preparo);
        Aviso = nomeGolpe;
        Instrucao = instrucao;
        Mover(0);
        Jogo.Inst.TremerArena(1.35f, 0.055f);
        if (campainha == null)
        {
            const int taxa = 22050;
            const float duracao = 0.36f;
            var onda = new float[(int)(taxa * duracao)];
            for (int i = 0; i < onda.Length; i++)
            {
                float t = i / (float)taxa;
                float frequencia = t < 0.17f ? 330f : 495f;
                float envelope = Mathf.Min(t * 65f, 1f) * Mathf.Pow(1f - t / duracao, 1.7f);
                onda[i] = Mathf.Sin(t * frequencia * Mathf.PI * 2f) * envelope * 0.34f;
            }
            campainha = AudioClip.Create("Sinal de superataque", onda.Length, 1, taxa, false);
            campainha.SetData(onda, 0);
        }
        var camera = Camera.main;
        if (camera != null) AudioSource.PlayClipAtPoint(campainha, camera.transform.position, 0.55f);
    }

    float Fixar(float x, float largura) => Mathf.Clamp(x, -LimiteArena + largura * 0.5f, LimiteArena - largura * 0.5f);

    void Bloco(string sprite, float x, float largura, float altura, float aviso, float duracao,
        int dano, int resistencia = 0, bool barreira = false, float fracaoLargura = 1f, string trocaPorProximidade = null)
    {
        ObstaculoCurricular.Criar(this, "Redesign/" + sprite, new Vector2(Fixar(x, largura), altura * 0.5f),
            new Vector2(largura, altura), Vector2.zero, AvisoAdaptado(aviso), duracao, DanoAdaptado(dano), resistencia, barreira, fracaoLargura, trocaPorProximidade);
    }

    void Disparo(string sprite, float x, float altura, float largura, float velocidadeX, float aviso, int dano,
        int resistencia = 0)
    {
        ObstaculoCurricular.Criar(this, "Redesign/" + sprite, new Vector2(Fixar(x, largura), altura),
            new Vector2(largura, 0.62f), new Vector2(velocidadeX, 0), AvisoAdaptado(aviso), (LimiteArena * 2f + 0.8f) / Mathf.Abs(velocidadeX),
            DanoAdaptado(dano), resistencia);
    }

    void Queda(string sprite, float x, float aviso, int dano)
    {
        ObstaculoCurricular.Criar(this, "Redesign/" + sprite, new Vector2(Fixar(x, 0.86f), 4.65f),
            new Vector2(0.86f, 0.88f), Vector2.down * 8f, AvisoAdaptado(aviso), 0.92f, DanoAdaptado(dano));
    }

    void Algoritmos(float alvo)
    {
        switch (padrao % 3)
        {
            case 0: // Vetor desordenado.
                Disparo("Vetor", transform.position.x, 0.54f, 0.88f, Direcao * 5.2f, 0.72f, 8, 12);
                break;
            case 1: // Dois bugs executam o mesmo percurso.
                for (int i = 0; i < 2; i++)
                    Disparo("Bug", -Direcao * LimiteArena, 0.35f, 0.72f,
                        Direcao * 6.4f, 0.68f + i * 0.65f, 8, 12);
                break;
            default: // Segmentation Fault.
                Preparar(Golpe.Pesado, 0.83f);
                Bloco("Falha", (alvo + transform.position.x) * 0.5f, 0.95f, 0.86f, 0.83f, 2f, 7, 14, true);
                break;
        }
    }

    void Discreta(float alvo)
    {
        float centro = Mathf.Clamp(alvo, -LimiteArena + 2.1f, LimiteArena - 2.1f);
        switch (padrao % 3)
        {
            case 0:
                Preparar(Golpe.Pesado, 0.95f);
                // A região preenchida no sprite é a área de interseção.
                Bloco("Intersecao", centro, 2.75f, 1.27f, 0.95f, 0.62f, 10, fracaoLargura: 0.40f);
                break;
            case 1:
                Bloco("Negacao", centro - 1.25f, 1.2f, 1.15f, 0.65f, 0.55f, 10);
                Bloco("Negacao", centro + 1.25f, 1.2f, 1.15f, 1.32f, 0.62f, 10);
                break;
            default:
                Preparar(Golpe.Pesado, 0.85f);
                for (int i = -1; i <= 1; i += 2)
                    Bloco("Vertice", centro + i * 1.5f, 0.95f, 0.95f, 0.85f, 2.1f, 8, 13, true);
                break;
        }
    }

    // Cada ciclo sai de Leitura, passa por Rejeição e Reinício e retorna a Leitura.
    void Automato(float alvo)
    {
        estadoEmExecucao = estadoAutomato;
        switch (estadoEmExecucao)
        {
            case EstadoAutomato.Leitura:
                Disparo("FitaNova", -Direcao * LimiteArena, 0.48f, 1.24f, Direcao * 7.2f, 0.7f, 11);
                estadoAutomato = EstadoAutomato.Rejeicao;
                break;
            case EstadoAutomato.Rejeicao:
                Preparar(Golpe.Pesado, 0.88f);
                Queda("Rejeicao", alvo, 0.72f, 13);
                Queda("Rejeicao", alvo + Direcao * 1.3f, 0.94f, 10);
                estadoAutomato = EstadoAutomato.Reinicio;
                break;
            case EstadoAutomato.Reinicio:
                Disparo("Binario", transform.position.x, 0.49f, 0.85f, Direcao * 7f, 0.72f, 10);
                Disparo("Binario", transform.position.x, 2.35f, 0.85f, Direcao * 7f, 1.16f, 12);
                estadoAutomato = EstadoAutomato.Leitura;
                break;
        }
    }

    void Estagio(float alvo)
    {
        float centro = Mathf.Clamp(alvo, -LimiteArena + 2.3f, LimiteArena - 2.3f);
        switch (padrao % 5)
        {
            case 0: // Experiência obrigatória e devolutiva automática.
                Disparo("Curriculo", transform.position.x, 0.58f, 0.92f, Direcao * 6.5f, 0.7f, 11);
                Disparo("CartaNegada", transform.position.x, 2.35f, 0.88f, Direcao * 7.1f, 1.12f, 10);
                break;
            case 1: // O anúncio vira uma porta fechada quando o candidato se aproxima.
                Preparar(Golpe.Pesado, 0.91f);
                Bloco("AnuncioVaga", (alvo + transform.position.x) * 0.5f, 0.86f, 1.12f, 1.7f, 1.55f,
                    10, 15, true, trocaPorProximidade: "Redesign/PortaVaga");
                break;
            case 2: // Triagem, teste, RH, técnica e gestor alternam à esquerda e à direita.
                Preparar(Golpe.Pesado, 0.88f);
                for (int i = 0; i < 5; i++)
                    Bloco(i == 1 ? "TesteTecnico" : i == 4 ? "PortaVaga" : "Curriculo",
                        centro + (i % 2 == 0 ? -1 : 1) * (0.9f + 0.15f * i), 0.87f, 0.84f,
                        0.72f + i * 0.23f, 0.44f, 8);
                break;
            case 3: // Nenhum retorno positivo.
                for (int i = -1; i <= 1; i++)
                    Queda("CartaNegada", centro + 1.36f * i, 0.64f + (i + 1) * 0.22f, 11);
                break;
            default: // Cinco anos comprovados para a primeira oportunidade.
                Preparar(Golpe.Pesado, 0.85f);
                Bloco("Curriculo", (alvo + transform.position.x) * 0.5f, 1.10f, 1.08f, 0.85f, 1.65f, 10, 16, true);
                Disparo("TesteTecnico", transform.position.x, 0.6f, 0.94f, Direcao * 7.8f, 1.14f, 10);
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
                Disparo("Livro", transform.position.x, 0.55f, 1.05f, Direcao * 6f, 0.75f, 11, 13);
                Disparo("Artigo", transform.position.x, 2.4f, 0.82f, Direcao * 6.6f, 1.24f, 12);
                break;
            case 1: // Normas da ABNT.
                Preparar(Golpe.Pesado, 0.85f);
                Bloco("Regua", alvo - 1.05f, 1.15f, 0.88f, 0.85f, 1.95f, 10, 16, true);
                Bloco("Regua", alvo + 1.05f, 1.15f, 0.88f, 0.85f, 1.95f, 10, 16, true);
                break;
            default:
                Queda("Revisao", alvo, 0.75f, 11);
                Queda("Revisao", alvo + Direcao * 1.5f, 1.08f, 11);
                break;
        }
    }

    void Defesa(float alvo)
    {
        switch (padrao % 4)
        {
            case 0:
                for (int i = 0; i < 3; i++)
                    Queda("Revisao", alvo + Mathf.Sign(transform.position.x - alvo) * i * 1.35f,
                        0.68f + i * 0.24f, 13);
                break;
            case 1:
                for (int i = 0; i < 3; i++)
                    Disparo("Horario", -Direcao * LimiteArena, 0.53f, 0.7f, Direcao * 8.6f, 0.66f + i * 0.42f, 12);
                break;
            case 2:
                Preparar(Golpe.Pesado, 1.18f);
                Bloco("Slide", alvo, 2.7f, 1.6f, 1.18f, 0.56f, 16);
                break;
            default:
                Preparar(Golpe.Pesado, 0.76f);
                Bloco("Regua", (alvo + transform.position.x) * 0.5f, 1.12f, 0.9f, 0.76f, 1.7f, 10, 15, true);
                Queda("Artigo", alvo, 1.04f, 12);
                break;
        }
    }

    void Superataque(float alvo)
    {
        float centro = Mathf.Clamp(alvo, -LimiteArena + 2.2f, LimiteArena - 2.2f);
        switch (dados.desafio)
        {
            case Desafio.Algoritmos:
                AnunciarSuper("STACK OVERFLOW", "Pule as baterias que transbordam ou destrua a pilha.");
                Bloco("PilhaEletronica", centro, 1.22f, 1.05f, 1.38f, 1.38f, 10, 15, true);
                for (int lado = -1; lado <= 1; lado += 2)
                    Disparo("Bateria", centro, 0.58f, 0.58f, lado * 5.5f, 1.79f, 9);
                break;
            case Desafio.Discreta:
                AnunciarSuper("DEMONSTRE POR INDUÇÃO", "O próximo vértice aparece ao lado do anterior.");
                for (int i = 0; i < 4; i++)
                    Bloco("Vertice", centro + (i - 1.5f) * Direcao * 1.35f, 1f, 0.72f + 0.15f * i,
                        1.32f + i * 0.33f, 0.68f, 10);
                break;
            case Desafio.Computacao:
                AnunciarSuper("PROBLEMA DA PARADA", "Três ondas alternam fita baixa e símbolo alto.");
                for (int i = 0; i < 3; i++)
                    Disparo(i == 1 ? "Binario" : "FitaNova", -Direcao * LimiteArena, i == 1 ? 2.35f : 0.51f,
                        i == 1 ? 0.9f : 1.18f, Direcao * 7.3f, 1.38f + i * 0.53f, 11);
                break;
            case Desafio.Estagio:
                AnunciarSuper("A VAGA DE ESTÁGIO JÚNIOR SÊNIOR",
                    "5 anos de experiência · 15 linguagens · inglês fluente\nDisponibilidade integral · estágio prévio\nRemuneração a combinar",
                    2.12f);
                Bloco("AnuncioVaga", centro, 2.25f, 1.47f, 2.05f, 0.75f, 15);
                Queda("Curriculo", centro + 1.62f * Direcao, 2.31f, 11);
                Queda("CartaNegada", centro - 1.55f * Direcao, 2.53f, 11);
                Disparo("Horario", -Direcao * LimiteArena, 0.6f, 0.75f, Direcao * 7.2f, 2.75f, 11);
                break;
            case Desafio.Tcc:
                AnunciarSuper("A BANCA EXAMINADORA", "Saia da projeção e desvie das correções marcadas.");
                Bloco("Slide", centro, 2.8f, 1.82f, 1.45f, 0.62f, 18);
                Queda("Revisao", centro - 1.8f, 1.64f, 11);
                Queda("Revisao", centro + 1.8f, 2.02f, 11);
                break;
        }
    }
}
