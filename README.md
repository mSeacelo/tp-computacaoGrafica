# 4Elements: Jornada no ICEA

<div align="center">
  <a href="https://mseacelo.github.io/tp-computacaoGrafica/" target="_blank">
    <img src="play-button.svg" alt="4Elements: Jornada no ICEA" width="460" />
  </a>
</div>

Trabalho da disciplina de Computação Gráfica do curso de Sistemas de Informação da UFOP, no Instituto de Ciências Exatas e Aplicadas (ICEA), em João Monlevade. Davi e Marcelo enfrentam a graduação em um jogo de luta 2D em pixel art. Cada disciplina é um chefe, e a campanha termina na formatura. O projeto parte do 4Elements, jogo de luta elemental feito anteriormente pela dupla, e troca as nações por cinco etapas do curso, ambientadas no campus do ICEA.

## Como jogar

Abra o projeto no Unity 6000.6.12f1 e dê Play em qualquer cena. O jogo se monta sozinho. No menu, escolha **História** para a campanha ou **Versus Local** para dois jogadores no mesmo teclado.

| Ação | História | Versus · Jogador 1 | Versus · Jogador 2 |
| --- | --- | --- | --- |
| Mover | A / D ou ← → | A / D | ← → |
| Pular | W, Espaço ou ↑ | W | ↑ |
| Golpe leve | L | Q | J |
| Golpe pesado | P | E | K |
| Trocar elemento | E | R | L |
| Estado Avatar (barra cheia) | G | F | Ç / ; ou Shift direito |
| Pausa | Esc | Esc | Esc |

No menu, 1 / 2 ou ← → escolhem o protagonista. Na preparação do Versus, 1 / 2 trocam os lutadores, ← → escolhem a arena e Enter começa a partida.

## Cenários do ICEA

A primeira etapa da adaptação acadêmica usa seis ilustrações em pixel art do campus do ICEA/UFOP em João Monlevade. Os PNGs em `Assets/Resources/Cenarios/ICEA/` são carregados pela campanha e pelo Versus Local. As fotografias de `referencias/icea/` são insumos locais de referência artística.

| Fase ou arena | Referência local | Fundo no Unity | Publicação correspondente pela comparação visual |
| --- | --- | --- | --- |
| Chegada ao ICEA | `02-entrada.jpg` | `Entrada.png` | [Programa de Pós-Graduação em Engenharia de Produção](https://ppgep.ufop.br/) |
| Primeiros Períodos | `03-fachada-envidracada.png` | `FachadaEnvidracada.png` | [UFOP — ICEA recebe depoimentos de ex-alunos](https://ufop.br/noticias/institucional/instituto-de-ciencias-exatas-e-aplicadas-icea-recebe-depoimentos-de-ex-alunos) |
| Sobrevivendo às Disciplinas | `04-area-convivencia.jpg` | `AreaConvivencia.png` | [UFOP — Programa de Pós-Graduação em Engenharia Elétrica](https://ufop.br/noticias/pos-graduacao/programa-de-pos-graduacao-em-engenharia-eletrica-tem-novo-curso-de-mestrado) |
| Reta Final do Curso | `01-fachada.jpg` | `Fachada.png` | [Acervo de imagens da UFOP](https://ufop.br/file/iceajpg-4) |
| Caminho para a Formatura | `06-caminho-blocos.jpg` | `CaminhoBlocos.png` | [UFOP — 55 anos de história](https://ufop.br/noticias/institucional/ufop-comemora-55-anos-de-historia) |
| Grafite do ICEA | `07-grafite.jpg` | `Grafite.png` | [UFOP — ICEA ganha cores em novo grafite](https://ufop.br/noticias/campi/icea-ganha-cores-em-novo-grafite) |

A correspondência com as publicações é visual. A identidade exata dos arquivos locais e a autoria individual das fotografias exigem confirmação. A matéria sobre o grafite atribui o mural a John Papa e Cristian Vasconcelos e credita a fotografia com três pessoas a Anliy Sargeant / Reprodução Facebook. As páginas consultadas não apresentaram licença ou autorização de uso derivado aplicável a estes fundos. A permissão para distribuição pública das ilustrações, inclusive da releitura do mural, segue pendente de confirmação com os titulares.

## Direção das ilustrações

A ferramenta integrada ImageGen usou uma referência local por fundo. O pedido comum foi redesenhar a arquitetura em pixel art panorâmica com perspectiva lateral, pavimento discreto no quarto inferior, cores controladas e contraste contido atrás dos lutadores. As composições excluem transeuntes, veículos e elementos de interface.

- **Entrada** — manhã, entrada de paralelepípedos, canteiro baixo, palmeiras, bloco central de concreto e alas com vigas vermelhas e janelas contínuas.
- **Fachada envidraçada** — tarde quente, reflexos âmbar, átrio azul com caixilhos em grade, travamentos diagonais de aço, piso de tijolos e gramado.
- **Convivência** — entardecer, árvores à direita, corrimão vermelho e plantas tropicais à esquerda, passarelas envidraçadas e janelas basculantes.
- **Fachada** — tempo fechado, torre cilíndrica bege com janelas estreitas, passarela com aço vermelho e vidros azuis, piso molhado.
- **Caminho** — noite azul-escura, duas passarelas envidraçadas, aço vermelho, palmeira, arbustos e iluminação violeta.
- **Grafite** — mural visto de frente, nuvens douradas e vermelhas, faixa de flores tropicais, discos celestes e personagem pintada no próprio mural.

A primeira etapa combinava estas ilustrações com os efeitos do Unity disponíveis à época.

## Campanha de Sistemas de Informação

O menu usa a ilustração da entrada do ICEA. Os fundos mantêm as composições da primeira etapa. As camadas procedurais agora representam nuvens, folhas, vento, papéis, pássaros, sombras, chuva e iluminação natural. Na última arena da campanha, as janelas recebem luzes suaves durante a noite. Os efeitos ambientais são independentes dos ataques elementais dos protagonistas.

| Disciplina | Chefe | Padrões e obstáculos |
| --- | --- | --- |
| AEDS I | Guardião dos Algoritmos | Terminal ambulante, vetores fora de ordem, bugs eletrônicos e blocos que podem ser destruídos |
| Matemática Discreta | Mestre da Lógica | Poliedro articulado, interseções, negações alternadas e vértices que formam barreiras |
| FTC | O Autômato | Esteira com símbolos binários e um ciclo de leitura, rejeição e reinício |
| Estágio Obrigatório | O Recrutador Impossível | Currículos, testes técnicos, cartas de rejeição e vagas que viram portas fechadas |
| Trabalho de Conclusão de Curso | O Desafio Final da Graduação | Criatura de livros e artigos, réguas da ABNT e correções em vermelho |

Observe a pose do chefe, a trajetória dos objetos e as marcações no piso. Marcas douradas identificam obstáculos destrutíveis. Pilhas e blocos baixos bloqueiam a passagem no chão, mas permitem saltos. Golpes em área e projéteis dos protagonistas podem destruir esses obstáculos. As ondas mais raras têm aviso próprio e um sinal sonoro de preparação.

Os sprites em `Assets/Resources/Academico/Redesign/` foram desenhados diretamente em pixels. Os quadros dos chefes alternam expressões e partes mecânicas. As artes dos ataques foram recortadas até seus limites visuais para alinhar tamanho e colisão no jogo.


## Progressão acadêmica e cenas

- **História** inicia uma campanha com o protagonista selecionado. A abertura de 10,6 segundos ocorre uma vez ao iniciar o jogo. A sequência de ingresso tem cinco cenas e antecede a primeira batalha. Enter ou Esc pula as sequências.
- **Reprovação.** Cada derrota registra uma reprovação na disciplina atual. Uma nova tentativa preserva as aprovações e reduz a vida, o dano e a frequência do chefe em 5 pontos percentuais por reprovação, com piso de 75%. Os avisos dos obstáculos duram um pouco mais a cada reprovação. A opção **Continuar campanha** retoma a primeira disciplina pendente durante a mesma sessão do jogo.
- **Formatura.** A cerimônia exige a vitória definitiva no último combate. O histórico final registra aprovações, reprovações e tentativas. O tempo exibido soma apenas os períodos de combate ativo de todas as tentativas. Pausa, menu e cenas ficam fora dessa soma. Além do limite de cada batalha, a graduação tem um prazo de 10 minutos de combate. Quando ele acaba, a campanha termina em Game Over.

Davi e Marcelo aparecem com os sprites originais nas cenas de chegada e caminhada. Os figurinos de formatura, o palco e os acessórios estão em `Assets/Resources/Academico/Cinema/`. As cenas usam movimentos de câmera, enquadramento, luz, partículas e animação de sprites em tempo real.

As faixas `AberturaICEA`, `CaminhadaICEA`, `DiplomaICEA` e `DefesaICEA` foram compostas e sintetizadas para esta etapa, sem amostras sonoras externas. As demais trilhas do projeto são preexistentes. As referências das ilustrações do campus e do mural continuam registradas no início deste documento.
