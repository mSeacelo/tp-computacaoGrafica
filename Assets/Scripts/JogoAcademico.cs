using UnityEngine;

public partial class Jogo
{
    public ProgressoAcademico Progresso { get; private set; }

    static readonly string[] TitulosCurtos = { "AEDS I", "MATEMÁTICA DISCRETA", "FTC", "ESTÁGIO OBRIGATÓRIO", "TCC" };

    static readonly string[] FrasesReprovacao =
    {
        "O código compilou. Você, não.",
        "Sua aprovação ainda precisa ser demonstrada.",
        "Estado final: rejeitado.",
        "Infelizmente, optamos por outro candidato.",
        "O orientador solicitou apenas mais algumas correções."
    };

    int quadroContado = -1;

    bool PodeContinuarCampanha => Progresso != null && !Progresso.PrazoEsgotado && Progresso.PrimeiraPendente >= 0;

    void ContarTempoDeCombate()
    {
        if (quadroContado == Time.frameCount) return;
        quadroContado = Time.frameCount;
        Progresso.ContarTempo(Time.deltaTime);
    }

    bool EncerrarSePrazoEsgotado()
    {
        if (Progresso?.PrazoEsgotado != true) return false;

        Progresso.Interromper();
        EncerrarCinematica();
        LimparFase();
        Time.timeScale = 1f;
        Mudar(EstadoJogo.GameOverAcademico);
        return true;
    }

    void NovaCampanha()
    {
        Progresso = new ProgressoAcademico(personagem, Fases.Lista.Length);
        IniciarCinematica(TipoCinematica.Ingresso);
    }

    void ContinuarCampanha()
    {
        if (!PodeContinuarCampanha) return;
        personagem = Progresso.Graduando;
        IniciarFase(Progresso.PrimeiraPendente);
    }

    void EncerrarTentativa(bool aprovado)
    {
        if (EncerrarSePrazoEsgotado()) return;
        Progresso.Concluir(aprovado);
        LimparEfeitosDeCombate();
        if (aprovado && boss.FinalDaCampanha && boss.Etapa2 && boss.Morto && Progresso.GraduacaoConcluida)
        {
            IniciarCinematica(TipoCinematica.Formatura);
            return;
        }
        Mudar(aprovado ? EstadoJogo.VitoriaFase : EstadoJogo.Derrota);
    }

    void TelaGameOverAcademico(float largura, float altura)
    {
        var acoes = PainelMensagem(largura, altura, "GAME OVER",
            "O estudante não conseguiu se formar dentro do prazo.",
            "PRAZO DA GRADUAÇÃO ESGOTADO", "", true);
        if (BotaoInterface(ColunaVersus(acoes, 0, 2), "Nova campanha")) NovaCampanha();
        else if (BotaoInterface(ColunaVersus(acoes, 1, 2), "Voltar ao menu", false)) IrParaMenu();
    }

    void TelaReprovacao(float largura, float altura)
    {
        var disciplina = Progresso[fase];
        string motivo = venceuPorTempo ? "O tempo da batalha acabou.\n" : "";
        var acoes = PainelMensagem(largura, altura, "REPROVADO EM " + TitulosCurtos[fase],
            motivo + "Tentativas realizadas: " + disciplina.Tentativas + "\n\n" + FrasesReprovacao[fase],
            "RESULTADO DA DISCIPLINA", "", true);
        if (BotaoInterface(ColunaVersus(acoes, 0, 2), "Tentar novamente")) IniciarFase(fase);
        else if (BotaoInterface(ColunaVersus(acoes, 1, 2), "Voltar ao menu", false)) IrParaMenu();
    }
}
