using UnityEngine;

public partial class Jogo
{
    static bool aberturaExecutada;
    CinematicaAcademica cinematica;
    int cenaCinematica = -1;
    GUIStyle estiloCinematica;
    static Texture2D[] letrasAbertura;

    static readonly string[] LegendasIngresso =
    {
        "Em João Monlevade, entre montanhas, computadores e incontáveis linhas de código, dois estudantes iniciaram uma jornada.",
        "Eles acreditavam que ingressar em Sistemas de Informação seria o maior desafio de suas vidas.",
        "Mas logo descobriram que entrar na universidade era apenas o começo.",
        "Algoritmos incompreensíveis, demonstrações impossíveis, máquinas que nunca param e estágios que exigem experiência de quem nunca trabalhou.",
        "Agora, resta apenas um objetivo: sobreviver à graduação e conquistar o tão sonhado diploma."
    };

    static readonly string[] CreditosAcademicos =
    {
        "DAVI & MARCELO",
        "Disciplina de Computação Gráfica",
        "Sistemas de Informação",
        "Universidade Federal de Ouro Preto",
        "Instituto de Ciências Exatas e Aplicadas",
        "Arte: cenários em pixel art a partir das referências do ICEA",
        "Personagens: sprites do projeto e figurinos de formatura",
        "Trilha das cinemáticas: composição e síntese originais da Etapa 4",
        "Referências fotográficas e créditos do mural no README"
    };

    void IniciarCinematica(TipoCinematica tipo)
    {
        if (tipo == TipoCinematica.Formatura && EncerrarSePrazoEsgotado()) return;
        EncerrarCinematica();
        Time.timeScale = 1f;
        Vector2 origemChefe = boss != null ? (Vector2)boss.transform.position : Vector2.zero;
        Vector2 origemHeroi = jogador != null ? (Vector2)jogador.transform.position : Vector2.zero;
        Sprite forma = null;
        if (tipo == TipoCinematica.Formatura && boss != null)
            forma = boss.GetComponentInChildren<SpriteRenderer>()?.sprite;

        LimparFase();
        cinematica = new CinematicaAcademica(tipo, personagem, cam, origemChefe, origemHeroi, forma);
        cenaCinematica = -1;
        Mudar(EstadoJogo.Cinematica);
        Musica.Tocar(tipo == TipoCinematica.Abertura ? "AberturaICEA" :
            tipo == TipoCinematica.Ingresso ? "CaminhadaICEA" : "DiplomaICEA", 0.72f);
        Encenar(0f);
    }

    void EncerrarCinematica()
    {
        cinematica?.Encerrar();
        cinematica = null;
    }

    void Encenar(float tempo)
    {
        var tipo = cinematica.Tipo;
        int cena = cinematica.CenaEm(tempo);
        if (cena != cenaCinematica)
        {
            cenaCinematica = cena;
            if (tipo == TipoCinematica.Abertura)
                MostrarFundo(Ambiente.Entardecer, "Entrada");
            else if (tipo == TipoCinematica.Formatura)
                MostrarFundo(cena == 0 ? Ambiente.Noite : Ambiente.Entardecer,
                    cena == 0 ? "CaminhoBlocos" : "AreaConvivencia");
            else
                MostrarFundo(cena == 0 || cena == 4 ? Ambiente.Manha : Ambiente.Tarde,
                    cena == 0 || cena == 4 ? "Entrada" : cena == 1 ? "FachadaEnvidracada" : "AreaConvivencia");
        }

        cinematica.Atualizar(tempo);
        cenario.DeslocamentoCinematico = cinematica.DeslocamentoFundo;
        if (tipo == TipoCinematica.Abertura)
            cenario.LuzCinematica = Color.Lerp(new Color(0.47f, 0.50f, 0.73f),
                new Color(0.68f, 0.68f, 0.89f), Mathf.SmoothStep(0, 1, tempo / 10.6f));
        else if (tipo == TipoCinematica.Ingresso && cena == 2)
            cenario.LuzCinematica = Color.Lerp(Color.white, new Color(0.63f, 0.64f, 0.81f),
                Mathf.Clamp01(cinematica.TempoNaCena(tempo) * 0.76f));
        else if (tipo == TipoCinematica.Formatura && cena == 0)
            cenario.LuzCinematica = Color.Lerp(new Color(0.60f, 0.62f, 0.82f), Color.white, Mathf.Clamp01(tempo / 2.85f));
        else
            cenario.LuzCinematica = Color.white;
    }

    void AtualizarCinematica(bool pular)
    {
        if (NoEstado < cinematica.Duracao && !pular) return;
        switch (cinematica.Tipo)
        {
            case TipoCinematica.Abertura:
                IrParaMenu();
                break;
            case TipoCinematica.Ingresso:
                EncerrarCinematica();
                IniciarFase(0);
                break;
            case TipoCinematica.Formatura:
                if (EncerrarSePrazoEsgotado()) break;
                Encenar(cinematica.Duracao);
                Mudar(EstadoJogo.ResultadoAcademico);
                break;
        }
    }

    void DesenharCinematica(float largura, float altura)
    {
        if (estiloCinematica == null)
            estiloCinematica = new GUIStyle(sTitulo) { fontSize = 40, clipping = TextClipping.Clip };

        float tempo = NoEstado;
        float local = cinematica.TempoNaCena(tempo);
        int cena = cinematica.Cena;
        float faixa = Mathf.Clamp(altura * 0.085f, 32f, 80f);
        var preta = new Color(0.027f, 0.037f, 0.063f, 0.97f);
        Preencher(new Rect(0, 0, largura, faixa), preta);
        Preencher(new Rect(0, altura - faixa, largura, faixa), preta);
        GUI.Label(new Rect(largura - 220f, altura - faixa + 5f, 210f, faixa - 10f), "Enter / Esc · Pular", sHudDetalheDireita);

        if (cinematica.Tipo == TipoCinematica.Abertura)
        {
            float alfa = Mathf.Clamp01((tempo - 0.4f) * 1.4f) * (1f - Mathf.InverseLerp(3.5f, 4.25f, tempo));
            TextoComAlfa(new Rect(48f, altura * 0.29f, largura - 96f, 64f), "DAVI & MARCELO APRESENTAM", estiloCinematica, alfa);
            TextoComAlfa(new Rect(40f, altura * 0.40f, largura - 80f, 44f), "Uma produção de Computação Gráfica", sNomeCarta, alfa);
            Letreiro(largura, altura, tempo);
            return;
        }

        float desvanecer = Mathf.Clamp01(local * 4f);
        if (local < 0.25f)
            Preencher(new Rect(0, faixa, largura, altura - 2 * faixa), new Color(0.025f, 0.034f, 0.06f, (1f - desvanecer) * 0.78f));

        if (cinematica.Tipo == TipoCinematica.Ingresso)
        {
            if (cena == 3)
                TextoComAlfa(new Rect(20, altura * 0.19f, largura - 40, 72),
                    "AEDS I  ·  Matemática Discreta  ·  FTC\nEstágio Obrigatório  ·  TCC I", sNomeCarta, desvanecer);
            if (cena == 4)
                TextoComAlfa(new Rect(24, altura * 0.24f, largura - 48, 70), "QUE COMECE A JORNADA", estiloCinematica,
                    Mathf.InverseLerp(0.55f, 1.65f, local));
            Legenda(largura, altura, faixa, LegendasIngresso[cena], desvanecer);
        }
        else
        {
            if (cena == 0)
            {
                TextoComAlfa(new Rect(20, altura * 0.19f, largura - 40, 70), "TCC APROVADO", estiloCinematica, desvanecer);
                Legenda(largura, altura, faixa, "Sem mais correções. Finalmente.", desvanecer);
            }
            else if (cena == 1)
            {
                Legenda(largura, altura, faixa, local < 2.55f ?
                    "Foram inúmeras linhas de código, provas, trabalhos, noites mal dormidas e tentativas." :
                    "Mas, apesar de todas as dificuldades, a jornada finalmente chegou ao fim.", desvanecer);
            }
            else if (local >= 4.1f)
                TextoComAlfa(new Rect(25, altura * 0.20f, largura - 50f, 90f), "PARABÉNS, VOCÊ SE FORMOU!",
                    estiloCinematica, Mathf.Clamp01((local - 4.1f) * 2f));
        }
    }

    void Legenda(float largura, float altura, float faixa, string texto, float alfa)
    {
        float li = Mathf.Min(810, largura - 40);
        var r = new Rect((largura - li) * 0.5f, altura - faixa - 100f, li, 89f);
        Preencher(r, new Color(0.036f, 0.045f, 0.075f, 0.86f * alfa));
        TextoComAlfa(new Rect(r.x + 16, r.y + 8, r.width - 32, r.height - 16), texto, sMensagem, alfa);
    }

    static void TextoComAlfa(Rect r, string texto, GUIStyle estilo, float alfa)
    {
        Color original = GUI.color;
        GUI.color = new Color(original.r, original.g, original.b, original.a * alfa);
        GUI.Label(r, texto, estilo);
        GUI.color = original;
    }

    static Texture2D Letra(string desenho)
    {
        var textura = new Texture2D(5, 7) { filterMode = FilterMode.Point };
        for (int i = 0; i < desenho.Length; i++)
            textura.SetPixel(i % 5, 6 - i / 5, desenho[i] == '1' ? Color.white : Color.clear);
        textura.Apply(false, true);
        return textura;
    }

        // Título pixelado da abertura. Cada letra tem 5 × 7 pixels: 35 caracteres "0"/"1",
        // lidos linha a linha, de cima para baixo. Espaços não precisam de desenho.
        const string TituloAbertura = "4ELEMENTS: Jornada no ICEA";

        static readonly System.Collections.Generic.Dictionary<char, string> DesenhoDasLetras =
            new System.Collections.Generic.Dictionary<char, string>
        {
            ['4'] = "10010100101001011111000100001000010",
            ['E'] = "11111100001000011110100001000011111",
            ['L'] = "10000100001000010000100001000011111",
            ['M'] = "10001110111010110101100011000110001",
            ['N'] = "10001110011010110011100011000110001",
            ['T'] = "11111001000010000100001000010000100",
            ['S'] = "01111100001000001110000010000111110",
            [':'] = "00000011000110000000011000110000000",
            ['J'] = "00111000100001000010000101001001100",
            ['o'] = "00000000000111010001100011000101110",
            ['r'] = "00000000001011011001100001000010000",
            ['n'] = "00000000001011011001100011000110001",
            ['a'] = "00000000000111000001011111000101111",
            ['d'] = "00001000010110110011100011000101111",
            ['I'] = "01110001000010000100001000010001110",
            ['C'] = "01110100011000010000100001000101110",
            ['A'] = "01110100011000111111100011000110001",
        };

        void Letreiro(float largura, float altura, float t)
        {
            if (t < 3f || Event.current.type != EventType.Repaint) return;
            if (letrasAbertura == null)
            {
                letrasAbertura = new Texture2D[TituloAbertura.Length];
                for (int i = 0; i < TituloAbertura.Length; i++)
                    if (TituloAbertura[i] != ' ') letrasAbertura[i] = Letra(DesenhoDasLetras[TituloAbertura[i]]);
            }

            int total = letrasAbertura.Length;
            float colunas = total * 6f - 1f;                 // 5 pixels por letra + 1 de espaço entre elas
            float pixel = Mathf.Floor(Mathf.Min(15f, (largura - 68f) / (colunas + 3f)));
            float x0 = (largura - pixel * colunas) * 0.5f;
            float entrada = 2.16f / total;                   // todas as letras entram em ~2,2 s, como antes
            float onda = 0.72f / total;                      // brilho que percorre o título
            Color anterior = GUI.color;
            for (int i = 0; i < total; i++)
            {
                if (letrasAbertura[i] == null) continue;     // espaço
                float faseLetra = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(3f + i * entrada, 3.68f + i * entrada, t));
                if (faseLetra <= 0f) continue;
                float x = x0 + i * pixel * 6f;
                float y = altura * 0.25f - (1f - faseLetra) * 42f;
                float brilho = Mathf.Exp(-Mathf.Pow((t - 6.1f - i * onda) * 3.4f, 2));
                GUI.color = new Color(0.14f, 0.11f, 0.25f, faseLetra * 0.9f);
                GUI.DrawTexture(new Rect(x + 5, y + 13, pixel * 5, pixel * 7), letrasAbertura[i]);
                GUI.color = new Color(0.56f, 0.29f, 0.26f, faseLetra);
                GUI.DrawTexture(new Rect(x + 2, y + 8, pixel * 5, pixel * 7), letrasAbertura[i]);
                GUI.color = new Color(1f, 0.77f + 0.2f * brilho, 0.43f + 0.47f * brilho, faseLetra);
                GUI.DrawTexture(new Rect(x, y, pixel * 5, pixel * 7), letrasAbertura[i]);
            }
            GUI.color = anterior;
        }

    void DesenharResultadoAcademico(float largura, float altura)
    {
        Preencher(new Rect(0, 0, largura, altura), new Color(0.038f, 0.046f, 0.086f, 0.82f));
        float w = Mathf.Min(largura - 40, 700);
        var r = new Rect((largura - w) * 0.5f, (altura - 553f) * 0.5f, w, 553);
        Moldura(r, Dourado);
        GUI.Label(new Rect(r.x + 20, r.y + 12, w - 40, 72), "PARABÉNS, VOCÊ SE FORMOU!", sTituloPainel);
        GUI.Label(new Rect(r.x + 20, r.y + 86, w - 40, 69),
            Progresso.Graduando + " · Sistemas de Informação\nUFOP — Instituto de Ciências Exatas e Aplicadas", sMensagem);
        var tempo = System.TimeSpan.FromSeconds(System.Math.Floor(Progresso.SegundosDeCombate));
        string duracao = string.Format("{0:00}:{1:00}:{2:00}", (int)tempo.TotalHours, tempo.Minutes, tempo.Seconds);
        GUI.Label(new Rect(r.x + 20, r.y + 165, w - 40, 69),
            Progresso.Aprovacoes + "/" + Fases.Lista.Length + " aprovadas   ·   " + Progresso.Reprovacoes + " reprovações   ·   " +
            Progresso.Tentativas + " tentativas\nTempo de combate da campanha  " + duracao, sMensagem);

        for (int i = 0; i < Fases.Lista.Length; i++)
        {
            var disciplina = Progresso[i];
            string tentativas = disciplina.Tentativas + (disciplina.Tentativas == 1 ? " tentativa" : " tentativas");
            var linha = new Rect(r.x + 25, r.y + 249f + i * 39f, w - 50f, 36);
            if (i % 2 == 0) Preencher(linha, new Color(0.14f, 0.16f, 0.23f, 0.84f));
            GUI.Label(new Rect(linha.x + 8, linha.y, linha.width * 0.66f, linha.height), TitulosCurtos[i], sHudDetalhe);
            GUI.Label(new Rect(linha.x + linha.width * 0.62f, linha.y, linha.width * 0.38f - 8f, linha.height),
                tentativas, sHudDetalheDireita);
        }

        if (BotaoInterface(new Rect(r.center.x - 120, r.yMax - 65, 240, 46), "Ver créditos · Enter"))
            Mudar(EstadoJogo.CreditosAcademicos);
    }

    void DesenharCreditosAcademicos(float largura, float altura)
    {
        Preencher(new Rect(0, 0, largura, altura), new Color(0.035f, 0.045f, 0.075f, 0.84f));
        GUI.Label(new Rect(30, 35, largura - 60, 70), "CRÉDITOS", sTituloPainel);
        float w = Mathf.Min(largura - 80, 800);
        var area = new Rect((largura - w) * 0.5f, 119f, w, altura - 230f);
        GUI.BeginGroup(area);
        float deslize = Mathf.Lerp(74f, 4f, Mathf.Clamp01(NoEstado / 3.2f));
        float passo = Mathf.Min(54f, (area.height - 6f) / CreditosAcademicos.Length);
        for (int i = 0; i < CreditosAcademicos.Length; i++)
            GUI.Label(new Rect(0, deslize + i * passo, area.width, passo), CreditosAcademicos[i], i == 0 ? sNomeCarta : sRotulo);
        GUI.EndGroup();

        var botoes = new Rect((largura - 480) * 0.5f, altura - 82f, 480f, 49f);
        if (BotaoInterface(ColunaVersus(botoes, 0, 2), "Voltar ao menu", false)) IrParaMenu();
        else if (BotaoInterface(ColunaVersus(botoes, 1, 2), "Jogar novamente")) NovaCampanha();
    }
}
