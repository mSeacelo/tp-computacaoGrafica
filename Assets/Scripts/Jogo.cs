using UnityEngine;

public enum EstadoJogo { Menu, Intro, Lutando, Pausado, VitoriaFase, Derrota, Cinematica, ResultadoAcademico, CreditosAcademicos, Despertar, VersusPreparacao, VersusFimDoRound, VersusResultado, GameOverAcademico }

/// Controla o jogo inteiro: menu, as lutas, HUD e telas de vitória/derrota.
/// Se monta sozinho ao dar Play em QUALQUER cena (não precisa montar nada no editor).
public partial class Jogo : MonoBehaviour
{
    public static Jogo Inst { get; private set; }
    public static bool Rodando { get { return Inst != null && Inst.estado == EstadoJogo.Lutando; } }

    public EstadoJogo estado = EstadoJogo.Menu;
    public Personagem personagem = Personagem.Marcelo;
    public int fase;
    public Jogador jogador;
    public Boss boss;
    public float tempoLuta = 99f;

    const float TEMPO_LUTA = 99f;
    Camera cam;
    float tremorAte, intensidadeTremor, aspectoArena;
    public bool EmDespertar => estado == EstadoJogo.Despertar;
    GameObject raiz;
    CenarioAnimado cenario;
    float desde;
    bool venceuPorTempo;
    GUIStyle sTitulo, sRotulo, sNomeCarta, sAcao, sAcaoPrimaria, sTituloPainel, sMensagem, sTempo, sPrazoGraduacao;
    GUIStyle sHudNome, sHudNomeDireita, sHudDetalhe, sHudDetalheDireita;
    static readonly Color Dourado = new Color(1f, 0.85f, 0.45f);
    static readonly Color Borda = new Color(0.42f, 0.32f, 0.31f);
    static readonly Color PainelEscuro = new Color(0.09f, 0.07f, 0.12f, 0.96f);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Auto()
    {
        if (Inst == null) new GameObject("Jogo").AddComponent<Jogo>();
    }

    void Awake()
    {
        if (Inst != null && Inst != this) { Destroy(gameObject); return; }
        Inst = this;
        Time.timeScale = 1f;
        PrepararCamera();
        if (aberturaExecutada) IrParaMenu();
        else
        {
            aberturaExecutada = true;
            IniciarCinematica(TipoCinematica.Abertura);
        }
    }

    void OnDestroy()
    {
        if (Inst != this) return;
        EncerrarCinematica();
        Inst = null;
    }

    void PrepararCamera()
    {
        cam = Camera.main;
        if (cam == null)
        {
            var c = new GameObject("Main Camera");
            c.tag = "MainCamera";
            cam = c.AddComponent<Camera>();
        }
        cam.orthographic = true;
        // sem AudioListener na cena a trilha sonora não toca
        if (Object.FindAnyObjectByType<AudioListener>() == null) cam.gameObject.AddComponent<AudioListener>();
        cam.orthographicSize = Fases.H / (float)Fases.PPU * 0.5f;     // 4.5: mostra o cenário inteiro na altura
        cam.transform.position = new Vector3(0f, 2.5f, -10f);
        cam.transform.rotation = Quaternion.identity;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
    }

    /// Ajusta a câmera e monta o cenário animado.
    void MostrarFundo(Ambiente ambiente, string fundo)
    {
        if (cenario != null) RemoverEfeito(cenario.gameObject);
        cam.orthographicSize = Mathf.Max(4.5f, 4.8f / cam.aspect);
        aspectoArena = cam.aspect;
        cam.transform.position = new Vector3(0, 2.5f, -10f);
        intensidadeTremor = 0;
        tremorAte = 0;
        cenario = CenarioAnimado.Criar(ambiente, cam, fundo);
        cenario.transform.SetParent(transform, true);
        float meiaLargura = cam.orthographicSize * cam.aspect;
        Lutador.LimiteArena = Mathf.Min(7.4f, meiaLargura - 0.3f);
    }

    // ---------------- fluxo ----------------

    void IrParaMenu()
    {
        EncerrarCinematica();
        Progresso?.Interromper();
        LimparFase();
        versus = null;
        Time.timeScale = 1f;
        estado = EstadoJogo.Menu;
        Musica.Abafar(false);
        Musica.Tocar("Menu");
        MostrarFundo(Ambiente.Menu, "Entrada");
    }

    void LimparFase()
    {
        if (raiz != null)
        {
            raiz.SetActive(false);
            Destroy(raiz);
        }
        LimparEfeitosDeCombate();
        jogador = null; jogador2 = null; boss = null;
    }

    void LimparEfeitosDeCombate()
    {
        foreach (var p in Projetil.Ativos.ToArray()) if (p) RemoverEfeito(p.gameObject);
        foreach (var a in AtaqueArea.Ativas.ToArray()) if (a) RemoverEfeito(a.gameObject);
        foreach (var o in ObstaculoCurricular.Ativos.ToArray()) if (o) o.Remover();
    }

    void RemoverEfeito(GameObject objeto)
    {
        objeto.SetActive(false);
        Destroy(objeto);
    }

    void IniciarFase(int i)
    {
        if (EncerrarSePrazoEsgotado()) return;
        LimparFase();
        Time.timeScale = 1f;
        fase = i;
        Progresso ??= new ProgressoAcademico(personagem, Fases.Lista.Length);
        Progresso.Iniciar(i);
        var dados = Fases.Lista[i];
        MostrarFundo(dados.ambiente, dados.fundo);
        TocarMusicaDaFase(dados);
        raiz = new GameObject("Fase" + (i + 1));

        var gj = new GameObject("Jogador");
        gj.transform.SetParent(raiz.transform, false);
        gj.transform.position = new Vector3(-4f, 0f, 0f);
        jogador = gj.AddComponent<Jogador>();
        jogador.Iniciar(personagem);

        var gb = new GameObject(dados.boss);
        gb.transform.SetParent(raiz.transform, false);
        gb.transform.position = new Vector3(4f, 0f, 0f);
        boss = gb.AddComponent<Boss>();
        boss.Iniciar(dados, Progresso[i].Dificuldade);

        tempoLuta = TEMPO_LUTA;
        venceuPorTempo = false;
        Mudar(EstadoJogo.Intro);
    }

    void Mudar(EstadoJogo e)
    {
        estado = e;
        desde = Time.unscaledTime;
        Musica.Abafar(e == EstadoJogo.Pausado);

    }

    static void TocarMusicaDaFase(DadosFase fase) => Musica.Tocar(fase.musica);

    float NoEstado => Time.unscaledTime - desde;

    public void IniciarDespertar(float duracao)
    {
        // O golpe que dispara o despertar ainda pertence ao combate.
        ContarTempoDeCombate();
        jogador.CancelarAtaque();
        jogador.vel = Vector2.zero;
        LimparEfeitosDeCombate();
        Mudar(EstadoJogo.Despertar);
        TremerArena(duracao, 0.09f);
    }

    public void TremerArena(float duracao, float intensidade)
    {
        tremorAte = Mathf.Max(tremorAte, Time.time + duracao);
        intensidadeTremor = Mathf.Max(intensidadeTremor, intensidade);
    }

    void LateUpdate()
    {
        if (cam == null) return;
        if (cinematica != null)
        {
            Encenar(estado == EstadoJogo.Cinematica ? Mathf.Min(NoEstado, cinematica.Duracao) : cinematica.Duracao);
            return;
        }
        if (boss != null && Mathf.Abs(cam.aspect - aspectoArena) > 0.01f)
        {
            aspectoArena = cam.aspect;
            cam.orthographicSize = Mathf.Max(4.5f, (Lutador.LimiteArena + 0.45f) / aspectoArena);
        }
        Vector2 centroCamera = new Vector2(0f, 2.5f);
        if (jogador2 != null)
        {
            if (estado == EstadoJogo.Lutando) AtualizarRoundVersus();
            centroCamera = AtualizarCameraVersus();
        }
        if (Time.time >= tremorAte) intensidadeTremor = 0f;
        float forca = intensidadeTremor * Mathf.Clamp01((tremorAte - Time.time) * 6f);
        float t = Time.time;
        cam.transform.position = new Vector3(centroCamera.x + Mathf.Sin(t * 66f) * forca, centroCamera.y + Mathf.Sin(t * 81f) * forca * 0.7f, -10f);
    }

    void Update()
    {
        if (versus != null) { AtualizarVersus(); return; }
        switch (estado)
        {
            case EstadoJogo.Menu:
                if (Teclado.Apertou(Tecla.Um) || Teclado.Apertou(Tecla.Esquerda) || Teclado.Apertou(Tecla.A)) personagem = Personagem.Marcelo;
                if (Teclado.Apertou(Tecla.Dois) || Teclado.Apertou(Tecla.Direita) || Teclado.Apertou(Tecla.D)) personagem = Personagem.Davi;
                if (Teclado.Apertou(Tecla.Enter) || Teclado.Apertou(Tecla.Espaco)) NovaCampanha();
                break;

            case EstadoJogo.Intro:
                if (NoEstado > 2f) Mudar(EstadoJogo.Lutando);
                break;

            case EstadoJogo.Lutando:
                ContarTempoDeCombate();
                if (EncerrarSePrazoEsgotado()) break;
                if (Teclado.Apertou(Tecla.Esc)) { Time.timeScale = 0f; Mudar(EstadoJogo.Pausado); break; }
                tempoLuta -= Time.deltaTime;
                if (boss.Morto) { EncerrarTentativa(!boss.FinalDaCampanha || boss.Etapa2); break; }
                if (jogador.Morto) { EncerrarTentativa(false); break; }
                if (tempoLuta <= 0f)
                {
                    // tempo esgotado: vence quem tiver mais vida (em %)
                    tempoLuta = 0f;
                    venceuPorTempo = true;
                    bool ganhou = !boss.FinalDaCampanha &&
                        jogador.vida / (float)jogador.vidaMax > boss.vida / (float)boss.vidaMax;
                    EncerrarTentativa(ganhou);
                }
                Separar(jogador, boss);
                break;

            case EstadoJogo.Despertar:
                if (EncerrarSePrazoEsgotado()) break;
                boss.AtualizarDespertar();
                if (!boss.Transformando) Mudar(EstadoJogo.Lutando);
                break;

            case EstadoJogo.Pausado:
                if (Teclado.Apertou(Tecla.Esc)) { Time.timeScale = 1f; Mudar(EstadoJogo.Lutando); }
                if (Teclado.Apertou(Tecla.M)) IrParaMenu();
                break;

            case EstadoJogo.VitoriaFase:
                if (NoEstado > 1f && (Teclado.Apertou(Tecla.Enter) || Teclado.Apertou(Tecla.Espaco)))
                {
                    if (PodeContinuarCampanha) ContinuarCampanha();
                }
                break;

            case EstadoJogo.Derrota:
                if (NoEstado > 1f && (Teclado.Apertou(Tecla.Enter) || Teclado.Apertou(Tecla.Espaco))) IniciarFase(fase);
                if (NoEstado > 1f && (Teclado.Apertou(Tecla.Esc) || Teclado.Apertou(Tecla.M))) IrParaMenu();
                break;

            case EstadoJogo.GameOverAcademico:
                if (Teclado.Apertou(Tecla.Enter) || Teclado.Apertou(Tecla.Espaco)) NovaCampanha();
                else if (Teclado.Apertou(Tecla.Esc) || Teclado.Apertou(Tecla.M)) IrParaMenu();
                break;

            case EstadoJogo.Cinematica:
                AtualizarCinematica(Teclado.Apertou(Tecla.Enter) || Teclado.Apertou(Tecla.Esc));
                break;

            case EstadoJogo.ResultadoAcademico:
                if (Teclado.Apertou(Tecla.Enter)) Mudar(EstadoJogo.CreditosAcademicos);
                else if (Teclado.Apertou(Tecla.Esc)) IrParaMenu();
                break;

            case EstadoJogo.CreditosAcademicos:
                if (Teclado.Apertou(Tecla.Esc)) IrParaMenu();
                break;
        }
    }

    static void Separar(Lutador primeiro, Lutador segundo, bool ajustarCantos = false)
    {
        if (primeiro == null || segundo == null || primeiro.Morto || segundo.Morto) return;
        Vector3 a = primeiro.transform.position, b = segundo.transform.position;
        float min = (primeiro.tamanho.x + segundo.tamanho.x) * 0.5f;
        float dx = b.x - a.x;
        if (Mathf.Abs(dx) >= min || Mathf.Abs(b.y - a.y) > 1.2f) return;
        float s = dx >= 0f ? 1f : -1f;
        if (dx == 0f) s = primeiro.Direcao;
        float empurra = (min - Mathf.Abs(dx)) * 0.5f;
        float margem1 = ajustarCantos ? primeiro.tamanho.x : min;
        float margem2 = ajustarCantos ? segundo.tamanho.x : min;
        float lim1 = Lutador.LimiteArena - margem1 * 0.5f;
        float lim2 = Lutador.LimiteArena - margem2 * 0.5f;
        float x1 = Mathf.Clamp(a.x - s * empurra, -lim1, lim1);
        float x2 = Mathf.Clamp(b.x + s * empurra, -lim2, lim2);
        if (ajustarCantos)
        {
            x2 = Mathf.Clamp(x2 + s * Mathf.Max(0f, min - s * (x2 - x1)), -lim2, lim2);
            x1 = Mathf.Clamp(x1 - s * Mathf.Max(0f, min - s * (x2 - x1)), -lim1, lim1);
        }
        primeiro.transform.position = new Vector3(x1, a.y, a.z);
        segundo.transform.position = new Vector3(x2, b.y, b.z);
    }

    // ---------------- interface IMGUI ----------------

    void Estilos()
    {
        if (sTitulo != null) return;
        sRotulo = new GUIStyle(GUI.skin.label)
        {
            fontSize = 17,
            alignment = TextAnchor.MiddleCenter,
            wordWrap = true,
            padding = new RectOffset()
        };
        sRotulo.normal.textColor = new Color(0.94f, 0.91f, 0.94f);
        sTitulo = new GUIStyle(sRotulo) { fontSize = 54, fontStyle = FontStyle.Bold };
        sTitulo.normal.textColor = Dourado;
        sTituloPainel = new GUIStyle(sTitulo) { fontSize = 38 };
        sNomeCarta = new GUIStyle(sRotulo) { fontSize = 28, fontStyle = FontStyle.Bold };
        sAcao = new GUIStyle(sNomeCarta) { fontSize = 21 };
        sAcaoPrimaria = new GUIStyle(sAcao);
        sAcaoPrimaria.normal.textColor = new Color(0.15f, 0.10f, 0.15f);
        sMensagem = new GUIStyle(sRotulo) { fontSize = 22 };
        sHudNome = new GUIStyle(sAcao) { alignment = TextAnchor.MiddleLeft };
        sHudNomeDireita = new GUIStyle(sHudNome) { alignment = TextAnchor.MiddleRight };
        sHudDetalhe = new GUIStyle(sRotulo) { alignment = TextAnchor.MiddleLeft };
        sHudDetalheDireita = new GUIStyle(sHudDetalhe) { alignment = TextAnchor.MiddleRight };
        sTempo = new GUIStyle(sTitulo) { fontSize = 36, padding = new RectOffset() };
        sPrazoGraduacao = new GUIStyle(sTempo) { fontSize = 26 };
        sPrazoGraduacao.normal.textColor = new Color(0.55f, 0.88f, 1f);
    }

    void OnGUI()
    {
        Estilos();
        Matrix4x4 matriz = GUI.matrix;
        try
        {
            float escala = Mathf.Min(Screen.width / 560f, Screen.height / 700f);
            GUI.matrix = matriz * Matrix4x4.Scale(new Vector3(escala, escala, 1f));
            float largura = Screen.width / escala;
            float altura = Screen.height / escala;
            if (estado == EstadoJogo.Menu)
            {
                Menu(largura, altura);
                return;
            }

            if (versus != null)
            {
                DesenharVersus(largura, altura);
                return;
            }
            if (estado == EstadoJogo.Cinematica) { DesenharCinematica(largura, altura); return; }
            if (estado == EstadoJogo.ResultadoAcademico) { DesenharResultadoAcademico(largura, altura); return; }
            if (estado == EstadoJogo.CreditosAcademicos) { DesenharCreditosAcademicos(largura, altura); return; }

            if (estado == EstadoJogo.GameOverAcademico) { TelaGameOverAcademico(largura, altura); return; }

            HUD(largura);
            DesenharTelasDaLuta(largura, altura);
        }
        finally
        {
            GUI.matrix = matriz;
        }
    }

    void DesenharTelasDaLuta(float largura, float altura)
    {
        switch (estado)
        {
            case EstadoJogo.Lutando:
                DesenharAviso(largura, altura);
                break;

            case EstadoJogo.Intro:
                var dados = Fases.Lista[fase];
                PainelMensagem(largura, altura, dados.titulo,
                    dados.boss + "\n" + dados.dica,
                    "Fase " + (fase + 1) + " de " + Fases.Lista.Length, NoEstado > 1.2f ? "LUTE!" : "");
                break;

            case EstadoJogo.Despertar:
                float progresso = boss.ProgressoDespertar;
                Preencher(new Rect(0, 0, largura, altura), new Color(0.06f, 0.08f, 0.16f,
                    Mathf.Sin(progresso * Mathf.PI) * 0.42f));
                if (boss.Etapa2)
                    AvisoCombate(largura, "ACHOU QUE TINHA ACABADO?", "TCC II — A DEFESA FINAL", altura);
                break;

            case EstadoJogo.Pausado:
                var pausa = PainelMensagem(largura, altura, "Pausa", "Esc continua  ·  M volta ao menu", "", "", true);
                if (BotaoInterface(new Rect(pausa.x, pausa.y, (pausa.width - 12) * 0.5f, pausa.height), "Continuar"))
                {
                    Time.timeScale = 1f;
                    Mudar(EstadoJogo.Lutando);
                }
                if (BotaoInterface(new Rect(pausa.center.x + 6, pausa.y, (pausa.width - 12) * 0.5f, pausa.height),
                    "Menu", false))
                    IrParaMenu();
                break;

            case EstadoJogo.VitoriaFase:
                bool contratado = Fases.Lista[fase].desafio == Desafio.Estagio;
                string tituloVitoria = contratado ? "PARABÉNS, VOCÊ FOI CONTRATADO!" :
                    venceuPorTempo ? "Vitória por tempo" : "Vitória!";
                string historiaVitoria = contratado ?
                    "Depois de inúmeras entrevistas, testes técnicos e currículos enviados, finalmente apareceu uma oportunidade." :
                    venceuPorTempo ? "Você terminou com uma proporção maior de vida." :
                    "Fase concluída  ·  " + Fases.Lista[fase].boss;
                var vitoria = PainelMensagem(largura, altura, tituloVitoria, historiaVitoria,
                    Fases.Lista[fase].titulo, "", true);
                if (BotaoInterface(vitoria, "Próxima fase  ·  Enter") && PodeContinuarCampanha)
                    ContinuarCampanha();
                break;

            case EstadoJogo.Derrota:
                TelaReprovacao(largura, altura);
                break;

        }
    }

    void DesenharAviso(float largura, float altura)
    {
        if (boss == null || !boss.MostrandoAviso) return;
        Preencher(new Rect(0, 0, largura, altura), new Color(0.025f, 0.033f, 0.065f, boss.PulsoEspecial * 0.14f));
        AvisoCombate(largura, boss.Aviso, boss.Instrucao);
    }

    void AvisoCombate(float largura, string titulo, string mensagem, float? alturaTela = null)
    {
        float larguraPainel = Mathf.Min(largura - 32, 520);
        float larguraTexto = larguraPainel - 32;
        float alturaTitulo = AlturaTexto(titulo, sNomeCarta, larguraTexto);
        float alturaMensagem = AlturaTexto(mensagem, sMensagem, larguraTexto);
        float alturaPainel = 30 + alturaTitulo + alturaMensagem;
        float topo = alturaTela.HasValue ? alturaTela.Value - alturaPainel - 24f : 160f;
        var r = new Rect((largura - larguraPainel) * 0.5f, topo, larguraPainel, alturaPainel);
        Moldura(r, Borda);
        GUI.Label(new Rect(r.x + 16, r.y + 10, larguraTexto, alturaTitulo), titulo, sNomeCarta);
        GUI.Label(new Rect(r.x + 16, r.y + 16 + alturaTitulo, larguraTexto, alturaMensagem), mensagem, sMensagem);
    }

    Rect PainelMensagem(float largura, float altura, string titulo, string mensagem,
        string rotulo, string rodape, bool comAcoes = false)
    {
        const float margem = 24;
        float larguraPainel = Mathf.Min(largura - 32, 680);
        float larguraTexto = larguraPainel - 2 * margem;
        float alturaTitulo = AlturaTexto(titulo, sTituloPainel, larguraTexto);
        float alturaMensagem = AlturaTexto(mensagem, sMensagem, larguraTexto);
        float alturaRotulo = string.IsNullOrEmpty(rotulo) ? 0 : 28;
        float alturaRodape = comAcoes ? 72 : string.IsNullOrEmpty(rodape) ? 0 : 48;
        float alturaPainel = 2 * margem + alturaRotulo + alturaTitulo + 12 + alturaMensagem + alturaRodape;
        var r = new Rect((largura - larguraPainel) * 0.5f, (altura - alturaPainel) * 0.5f, larguraPainel, alturaPainel);
        if (comAcoes)
            Preencher(new Rect(0, 0, largura, altura), new Color(0.03f, 0.02f, 0.06f, 0.58f));
        Moldura(r, Borda);
        Preencher(new Rect(r.center.x - 36, r.y, 72, 3), Dourado);

        float x = r.x + margem;
        float y = r.y + margem;
        if (alturaRotulo > 0)
            GUI.Label(new Rect(x, y, larguraTexto, alturaRotulo), rotulo, sRotulo);
        y += alturaRotulo;
        GUI.Label(new Rect(x, y, larguraTexto, alturaTitulo), titulo, sTituloPainel);
        y += alturaTitulo + 12;
        GUI.Label(new Rect(x, y, larguraTexto, alturaMensagem), mensagem, sMensagem);
        y += alturaMensagem;
        if (!string.IsNullOrEmpty(rodape))
            GUI.Label(new Rect(x, y + 12, larguraTexto, 36), rodape, sNomeCarta);

        float larguraAcoes = Mathf.Min(larguraTexto, 440);
        return new Rect(r.center.x - larguraAcoes * 0.5f, y + 20, larguraAcoes, 52);
    }

    static float AlturaTexto(string texto, GUIStyle estilo, float largura)
    {
        return Mathf.Ceil(estilo.CalcHeight(new GUIContent(texto), largura)) + 4;
    }

    void Menu(float largura, float altura)
    {
        Preencher(new Rect(0, 0, largura, altura), new Color(0.035f, 0.055f, 0.09f, 0.49f));
        float centro = largura * 0.5f;
        float topo = (altura - 660f) * 0.5f;
        float larguraConteudo = Mathf.Min(largura - 40f, 710f);
        float esquerda = centro - larguraConteudo * 0.5f;

        GUI.Label(new Rect(esquerda, topo, larguraConteudo, 68), "4ELEMENTS", sTitulo);
        GUI.Label(new Rect(esquerda, topo + 68, larguraConteudo, 34), "Jornada no ICEA · Sistemas de Informação", sNomeCarta);
        GUI.Label(new Rect(esquerda, topo + 116, larguraConteudo, 26), "Escolha seu protagonista  ·  1 / 2 ou ← →", sRotulo);

        const float espacoCartas = 16f;
        float larguraCarta = (larguraConteudo - espacoCartas) * 0.5f;
        Carta(new Rect(esquerda, topo + 156, larguraCarta, 312), Personagem.Marcelo, "Marcelo",
              "100 de vida", "Forte e mais lento", "Marcelo", "1");
        Carta(new Rect(centro + espacoCartas * 0.5f, topo + 156, larguraCarta, 312), Personagem.Davi, "Davi",
              "90 de vida", "Baixo e ágil",
              Lutador.Quadros("Davi", "Idle_front").Length > 0 ? "Davi" : "Base", "2");

        float larguraBotoes = Mathf.Min(larguraConteudo, 660f);
        var botoes = new Rect(centro - larguraBotoes * 0.5f, topo + 484, larguraBotoes, 52);
        bool continuar = PodeContinuarCampanha;
        int totalBotoes = continuar ? 3 : 2;
        if (BotaoInterface(ColunaVersus(botoes, 0, totalBotoes), continuar ? "Nova campanha" : "História · Enter"))
            NovaCampanha();
        else if (continuar && BotaoInterface(ColunaVersus(botoes, 1, totalBotoes), "Continuar campanha"))
            ContinuarCampanha();
        else if (BotaoInterface(ColunaVersus(botoes, totalBotoes - 1, totalBotoes), "Versus Local", false))
            AbrirVersus();

        Moldura(new Rect(esquerda, topo + 556, larguraConteudo, 96), Borda);
        GUI.Label(new Rect(esquerda + 12, topo + 562, larguraConteudo - 24, 26),
            "A/D ou ← →  Mover    ·    W/Espaço  Pular", sRotulo);
        GUI.Label(new Rect(esquerda + 12, topo + 590, larguraConteudo - 24, 26),
            "L  Leve    ·    P  Pesado    ·    E  Elemento    ·    Esc  Pausa", sRotulo);
        GUI.Label(new Rect(esquerda + 12, topo + 618, larguraConteudo - 24, 26),
            "G  Estado Avatar com a barra cheia", sRotulo);
    }

    void Carta(Rect r, Personagem p, string nome, string vida, string desc, string skin, string atalho)
    {
        bool selecionado = personagem == p;
        bool sobre = r.Contains(Event.current.mousePosition);
        Color corBorda = selecionado ? Dourado : sobre ? Color.white : Borda;
        Moldura(r, corBorda);
        Preencher(new Rect(r.x + 12, r.y + 12, r.width - 24, 174), new Color(0.15f, 0.10f, 0.17f));
        GUI.Label(new Rect(r.x + 16, r.y + 16, 30, 26), atalho, sRotulo);

        var quadros = Lutador.Quadros(skin, "Idle_front");
        if (quadros.Length > 0)
        {
            var sprite = quadros[(int)(Time.unscaledTime * 7f) % quadros.Length];
            // Recorte de 128 × 192 px com o mesmo enquadramento para os dois portes.
            GUI.DrawTextureWithTexCoords(new Rect(r.center.x - 56, r.y + 15, 112, 168),
                sprite.texture, new Rect(0.25f, 0.25f, 0.5f, 0.75f));
        }

        GUI.Label(new Rect(r.x + 10, r.y + 192, r.width - 20, 35), nome, sNomeCarta);
        GUI.Label(new Rect(r.x + 10, r.y + 230, r.width - 20, 24), vida, sRotulo);
        GUI.Label(new Rect(r.x + 8, r.y + 256, r.width - 16, 23), desc, sRotulo);
        if (selecionado)
            GUI.Label(new Rect(r.x + 10, r.y + 280, r.width - 20, 24), "Selecionado", sRotulo);
        if (GUI.Button(r, GUIContent.none, GUIStyle.none)) personagem = p;
    }

    bool BotaoInterface(Rect r, string texto, bool primario = true)
    {
        bool sobre = r.Contains(Event.current.mousePosition);
        Color fundo = primario ? Dourado : PainelEscuro;
        if (sobre) fundo = Color.Lerp(fundo, Color.white, 0.25f);
        Preencher(r, primario ? Dourado : Borda);
        Preencher(new Rect(r.x + 2, r.y + 2, r.width - 4, r.height - 4), fundo);
        GUI.Label(r, texto, primario ? sAcaoPrimaria : sAcao);
        return GUI.Button(r, GUIContent.none, GUIStyle.none);
    }

    static void Moldura(Rect r, Color borda)
    {
        Preencher(r, borda);
        Preencher(new Rect(r.x + 2, r.y + 2, r.width - 4, r.height - 4), PainelEscuro);
    }

    static void Preencher(Rect r, Color cor)
    {
        Color anterior = GUI.color;
        GUI.color = cor;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = anterior;
    }

    void HUD(float largura)
    {
        if (jogador == null || boss == null) return;

        const float margem = 16f;
        const float larguraTempo = 116f;
        float centro = largura * 0.5f;
        float larguraPainel = Mathf.Min(380f, (largura - larguraTempo) * 0.5f - 2 * margem);
        float recuo = Mathf.Max(margem, (largura - 1440f) * 0.5f);
        var painelJogador = new Rect(recuo, margem, larguraPainel, 128);
        float alturaNomeBoss = Mathf.Max(23f, AlturaTexto(boss.nome, sHudNomeDireita, larguraPainel - 20f));
        float alturaEtapa = Mathf.Max(21f, AlturaTexto(boss.Etapa, sHudDetalheDireita, larguraPainel - 20f));
        var painelBoss = new Rect(largura - recuo - larguraPainel, margem, larguraPainel,
            alturaNomeBoss + alturaEtapa + 30f);
        var painelTempo = new Rect(centro - larguraTempo * 0.5f, margem, larguraTempo, 76);
        var painelPrazo = new Rect(painelTempo.x, painelTempo.yMax + 4, larguraTempo, 58);
        Moldura(painelPrazo, sPrazoGraduacao.normal.textColor);
        Moldura(painelJogador, Borda);
        Moldura(painelBoss, Borda);
        Moldura(painelTempo, Borda);

        DesenharHudJogador(painelJogador);
        DesenharHudBoss(boss, new Rect(painelBoss.x + 10, painelBoss.y + 6, painelBoss.width - 20, 60),
            alturaNomeBoss, alturaEtapa);

        GUI.Label(new Rect(painelTempo.x, painelTempo.y + 3, larguraTempo, 44),
            Mathf.CeilToInt(Mathf.Max(0f, tempoLuta)).ToString(), sTempo);
        GUI.Label(new Rect(painelTempo.x, painelTempo.y + 47, larguraTempo, 22),
            "Batalha · " + (fase + 1) + "/" + Fases.Lista.Length, sRotulo);

        int restantes = (int)System.Math.Ceiling(Progresso.SegundosRestantes);
        GUI.Label(new Rect(painelPrazo.x, painelPrazo.y + 3, larguraTempo, 30),
            $"{restantes / 60:00}:{restantes % 60:00}", sPrazoGraduacao);
        GUI.Label(new Rect(painelPrazo.x, painelPrazo.y + 32, larguraTempo, 22), "Graduação", sRotulo);
    }

    void DesenharHudJogador(Rect r)
    {
        float x = r.x + 10;
        float largura = r.width - 20;
        bool energiaCheia = jogador.barraEspiritual >= jogador.barraMax;
        GUI.Label(new Rect(x, r.y + 6, largura, 24), jogador.nome, sHudNome);
        Barra(new Rect(x, r.y + 33, largura, 12), jogador.vida / (float)jogador.vidaMax, new Color(0.93f, 0.27f, 0.3f));
        GUI.Label(new Rect(x, r.y + 50, largura, 22), "Energia espiritual", sHudDetalhe);
        Barra(new Rect(x, r.y + 73, largura, 8), jogador.barraEspiritual / jogador.barraMax,
            energiaCheia ? Color.cyan : new Color(0.4f, 0.8f, 1f));
        Preencher(new Rect(x, r.y + 89, 12, 12), Elementos.Cor(jogador.elemento));
        GUI.Label(new Rect(x + 19, r.y + 84, largura - 19, 22),
            Elementos.Nome(jogador.elemento) + "  ·  E troca", sHudDetalhe);
        if (jogador.AvatarAtivo || energiaCheia)
            GUI.Label(new Rect(x, r.y + 104, largura, 21),
                jogador.AvatarAtivo ? "Estado Avatar ativo" : "G  Ativar Avatar", sHudDetalhe);
    }

    void DesenharHudBoss(Boss inimigo, Rect r, float alturaNome, float alturaEtapa)
    {
        GUI.Label(new Rect(r.x, r.y, r.width, alturaNome), inimigo.nome, sHudNomeDireita);
        GUI.Label(new Rect(r.x, r.y + alturaNome, r.width, alturaEtapa), inimigo.Etapa, sHudDetalheDireita);

        var barra = new Rect(r.x, r.y + alturaNome + alturaEtapa + 4f, r.width, 12);
        Barra(barra, inimigo.vida / (float)inimigo.vidaMax, inimigo.Etapa2 ?
            new Color(0.94f, 0.43f, 0.32f) : new Color(0.95f, 0.68f, 0.36f));
    }

    static void Barra(Rect r, float valor, Color cor)
    {
        Preencher(r, new Color(0.26f, 0.23f, 0.29f));
        float largura = r.width * Mathf.Clamp01(valor);
        if (largura > 0f)
            Preencher(new Rect(r.x, r.y, largura, r.height), cor);
    }
}
