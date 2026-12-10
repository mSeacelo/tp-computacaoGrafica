using UnityEngine;

public enum Desafio { Algoritmos, Discreta, Computacao, Estagio, Tcc }

public class DadosFase
{
    public string titulo, tituloArena, boss, sprite, dica, fundo, musica;
    public Ambiente ambiente;
    public Desafio desafio;
    public int vida;
    public Vector2 porte;
    public float velocidade, intervalo;
}

public static class Fases
{
    public static readonly DadosFase[] Lista =
    {
        new DadosFase
        {
            titulo = "AEDS I — Algoritmos e Estruturas de Dados I", tituloArena = "Chegada ao ICEA",
            boss = "Guardião dos Algoritmos", sprite = "Terminal", desafio = Desafio.Algoritmos,
            dica = "Pule os blocos de código ou desfaça os blocos com seus ataques.",
            fundo = "Entrada", ambiente = Ambiente.Manha, musica = "Nacao_Ar",
            vida = 115, porte = new Vector2(1.25f, 2.15f), velocidade = 2.3f, intervalo = 3f
        },
        new DadosFase
        {
            titulo = "Matemática Discreta", tituloArena = "Primeiros Períodos",
            boss = "Mestre da Lógica", sprite = "Poliedro", desafio = Desafio.Discreta,
            dica = "Observe as regiões marcadas e atravesse os vãos entre os grafos.",
            fundo = "FachadaEnvidracada", ambiente = Ambiente.Tarde, musica = "Agni_Kai",
            vida = 145, porte = new Vector2(1.35f, 2.3f), velocidade = 2.5f, intervalo = 2.7f
        },
        new DadosFase
        {
            titulo = "FTC — Fundamentos Teóricos da Computação", tituloArena = "Sobrevivendo às Disciplinas",
            boss = "O Autômato", sprite = "Transdutor", desafio = Desafio.Computacao,
            dica = "Observe a fita e o painel de estados do autômato.",
            fundo = "AreaConvivencia", ambiente = Ambiente.Entardecer, musica = "Nacao_Terra",
            vida = 170, porte = new Vector2(1.5f, 2.4f), velocidade = 2.3f, intervalo = 2.5f
        },
        new DadosFase
        {
            titulo = "Estágio Obrigatório", tituloArena = "Reta Final do Curso",
            boss = "O Recrutador Impossível", sprite = "Recrutador", desafio = Desafio.Estagio,
            dica = "Cinco anos de experiência para a primeira vaga? Desvie das rejeições e atravesse a seleção.",
            fundo = "Fachada", ambiente = Ambiente.Chuva, musica = "Nacao_Agua",
            vida = 195, porte = new Vector2(1.45f, 2.4f), velocidade = 2.9f, intervalo = 2.6f
        },
        new DadosFase
        {
            titulo = "Trabalho de Conclusão de Curso", tituloArena = "Caminho para a Formatura",
            boss = "O Desafio Final da Graduação", sprite = "Projeto", desafio = Desafio.Tcc,
            dica = "Supere o último desafio da graduação. Cuidado com as correções e as margens da ABNT.",
            fundo = "CaminhoBlocos", ambiente = Ambiente.Noite, musica = "Nacao_Fogo",
            vida = 240, porte = new Vector2(1.45f, 2.5f), velocidade = 2.35f, intervalo = 2.85f
        }
    };

    static readonly DadosFase Grafite = new DadosFase
    {
        tituloArena = "Grafite do ICEA", fundo = "Grafite", ambiente = Ambiente.Grafite, musica = "Menu"
    };

    public static int TotalArenasVersus => Lista.Length + 1;
    public static DadosFase ArenaVersus(int indice) => indice == Lista.Length ? Grafite : Lista[indice];
    public const int H = 180, PPU = 20;
}
