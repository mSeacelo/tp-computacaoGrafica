# 4Elements — cenários do ICEA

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
| Estágio Obrigatório | Senhor dos Prazos | Papelada de quatro braços, pastas, e-mails, relatórios e relógios |
| Trabalho de Conclusão de Curso | O Desafio Final da Graduação | Criatura de livros e artigos, réguas da ABNT e correções em vermelho |

Observe a pose do chefe, a trajetória dos objetos e as marcações no piso. Marcas douradas identificam obstáculos destrutíveis. Pilhas e blocos baixos bloqueiam a passagem no chão, mas permitem saltos. Golpes em área e projéteis dos protagonistas podem destruir esses obstáculos. As ondas mais raras têm aviso próprio e um sinal sonoro de preparação.

Os sprites em `Assets/Resources/Academico/Redesign/` foram desenhados diretamente em pixels. Os quadros dos chefes alternam expressões e partes mecânicas. As artes dos ataques foram recortadas até seus limites visuais para alinhar tamanho e colisão no jogo.
