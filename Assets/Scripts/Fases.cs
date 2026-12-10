using UnityEngine;

public class DadosFase
{
    public string titulo, boss;
    public string fundo;
    public Elemento elemento;
    public int vida;
    public Vector2 porte = new Vector2(0.8f, 2.15f);
    public bool espiritual;
    public Ambiente ambiente;

    // Trilha sonora: nome do arquivo em Assets/Resources/Musicas/ (sem a extensão).
    public string musica;
    public string musicaDespertar;   // troca para esta música quando o boss desperta (Hallison -> Vaatu)
    public float velocidade, intervalo, chanceEspecial, multiplicadorDano;

    // Fase dupla: a parceira entra na luta quando a boss principal chega à metade da vida.
    public string parceira;
    public int vidaParceira;
    public float intervaloParceira;

    public string Guardioes { get { return string.IsNullOrEmpty(parceira) ? boss : boss + " e " + parceira; } }
}

/// As fases, na ordem em que são jogadas. Troque aqui a ordem ou o elemento de cada boss.
/// O fundo do ICEA é combinado com os efeitos do elemento do chefe.
public static class Fases
{
    public static readonly DadosFase[] Lista =
    {
        new DadosFase { titulo = "Chegada ao ICEA", fundo = "Entrada", ambiente = Ambiente.Manha, boss = "Yuri", elemento = Elemento.Ar, musica = "Nacao_Ar",
            vida = 140, velocidade = 3.4f, intervalo = 1.9f, chanceEspecial = 0.25f, multiplicadorDano = 1f },

        // Gêmeas do Fogo: a Duda só aparece quando a Clara fica com metade da vida.
        new DadosFase { titulo = "Primeiros Períodos", fundo = "FachadaEnvidracada", ambiente = Ambiente.Tarde, boss = "Clara", elemento = Elemento.Fogo, musica = "Agni_Kai",
            vida = 150, porte = new Vector2(0.8f, 2.10f), velocidade = 3.5f, intervalo = 1.8f, chanceEspecial = 0.28f, multiplicadorDano = 1.05f,
            parceira = "Duda", vidaParceira = 110, intervaloParceira = 2.3f },

        new DadosFase { titulo = "Sobrevivendo às Disciplinas", fundo = "AreaConvivencia", ambiente = Ambiente.Entardecer, boss = "Everton", elemento = Elemento.Terra, musica = "Nacao_Terra",
            vida = 180, porte = new Vector2(1.16f, 2.55f), velocidade = 3.0f, intervalo = 1.7f, chanceEspecial = 0.30f, multiplicadorDano = 1.1f },

        new DadosFase { titulo = "Reta Final do Curso", fundo = "Fachada", ambiente = Ambiente.Chuva, boss = "Emerson", elemento = Elemento.Agua, musica = "Nacao_Agua",
            vida = 210, porte = new Vector2(0.78f, 2.55f), velocidade = 5.2f, intervalo = 1.5f, chanceEspecial = 0.35f, multiplicadorDano = 1.15f },

        new DadosFase { titulo = "Caminho para a Formatura", fundo = "CaminhoBlocos", ambiente = Ambiente.Noite, boss = "Hallison", elemento = Elemento.Fogo,
            musica = "Nacao_Fogo", musicaDespertar = "Vaatu",
            vida = 240, espiritual = true, porte = new Vector2(0.83f, 2.62f), velocidade = 3.6f, intervalo = 1.3f, chanceEspecial = 0.40f, multiplicadorDano = 1.2f },
    };

    static readonly DadosFase Grafite = new DadosFase
    {
        titulo = "Grafite do ICEA", fundo = "Grafite", ambiente = Ambiente.Grafite, elemento = Elemento.Ar, musica = "Menu"
    };

    public static int TotalArenasVersus => Lista.Length + 1;

    public static DadosFase ArenaVersus(int indice) => indice == Lista.Length ? Grafite : Lista[indice];

    // A tela mostra 180 px de arte a 20 PPU (9 unidades de altura). O chão fica em y = 0.
    public const int H = 180, PPU = 20;

    /// Dados da parceira (mesmo elemento, ataca com menos frequência).
    public static DadosFase Parceira(DadosFase f)
    {
        return new DadosFase
        {
            titulo = f.titulo, boss = f.parceira, elemento = f.elemento,
            vida = f.vidaParceira, porte = f.porte, velocidade = f.velocidade * 1.05f, intervalo = f.intervaloParceira,
            chanceEspecial = f.chanceEspecial, multiplicadorDano = f.multiplicadorDano
        };
    }
}
