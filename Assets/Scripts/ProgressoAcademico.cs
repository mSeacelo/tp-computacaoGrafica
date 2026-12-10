using System;
using System.Linq;
using UnityEngine;

/// Estado de uma campanha. O tempo acumulado é de combate ativo e atravessa as rematrículas.
public sealed class ProgressoAcademico
{
    public sealed class Disciplina
    {
        public int Tentativas { get; internal set; }
        public int Reprovacoes { get; internal set; }
        public bool Aprovada { get; internal set; }
        public float Dificuldade => 1f - 0.05f * Mathf.Min(5, Reprovacoes);
    }

    readonly Disciplina[] disciplinas;
    int tentativaAberta = -1;

    public Personagem Graduando { get; }
    public double SegundosDeCombate { get; private set; }
    public int Aprovacoes => disciplinas.Count(d => d.Aprovada);
    public int Reprovacoes => disciplinas.Sum(d => d.Reprovacoes);
    public int Tentativas => disciplinas.Sum(d => d.Tentativas);
    public int PrimeiraPendente => Array.FindIndex(disciplinas, d => !d.Aprovada);
    public Disciplina this[int indice] => disciplinas[indice];

    public ProgressoAcademico(Personagem personagem, int total)
    {
        Graduando = personagem;
        disciplinas = Enumerable.Range(0, total).Select(_ => new Disciplina()).ToArray();
    }

    public void Iniciar(int indice)
    {
        if (disciplinas[indice].Aprovada) return;
        tentativaAberta = indice;
        disciplinas[indice].Tentativas++;
    }

    public void ContarTempo(float segundos)
    {
        if (tentativaAberta >= 0 && segundos > 0f) SegundosDeCombate += segundos;
    }

    public void Concluir(bool aprovado)
    {
        if (tentativaAberta < 0) return;
        var disciplina = disciplinas[tentativaAberta];
        tentativaAberta = -1;
        if (aprovado) disciplina.Aprovada = true;
        else disciplina.Reprovacoes++;
    }

    public void Interromper() => tentativaAberta = -1;
}
