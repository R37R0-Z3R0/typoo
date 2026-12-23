# Virelith — Design dos Bosses

Documento de design dos 30 bosses. Ainda não é código. Tudo pode mudar.

## Regras gerais

- A vida da tabela é a do modo Clássico. Expert e Master escalam como no vanilla (Expert ~2x, Master ~3x).
- A ordem dentro de cada fase é sugerida, não obrigatória. Fase define a faixa: pré-Hardmode, Hardmode, pós-Moon Lord.
- Ordem não dita: dentro de cada fase, a lista está em ordem crescente de vida. O jogador descobre quem é mais forte pela vida, pelo dano e pelos ataques.
- Todo boss tem 2 fases. A fase 2 começa em 50% da vida, salvo quando a luta pede outro gatilho.
- Todo ataque forte tem aviso: sombra no chão, brilho, som ou pose.
- Nada de dano impossível de desviar.
- Todo boss solta 1 Eco. O Eco vira 3 coisas: 1 arma (qualquer uma das 4 classes), 1 acessório e 1 habilidade passiva (ligar e desligar).
- Cada runa tem 1 selo. O selo quebra quando todos os bosses da runa morrem.
- O Grovewarden já existe no jogo. A vida dele no código é 1250.

## Conta dos 30 bosses

- Pré-Hardmode: 6 (Grovewarden + 5 Wardens).
- Hardmode: 14 (6 guardiões finais + 8 divindades).
- Pós-Moon Lord: 10 (8 divindades + Orrun + The Hollow Before).
- 6 + 14 + 10 = 30.

## Pré-Hardmode (6)

| Ordem | Boss | Runa | Local | Vida | Fase 2 |
|---|---|---|---|---:|---|
| 1 | Grovewarden | Dumetum (Mata) | Floresta | 1.250 | 625 |
| 2 | Dunewarden | Sanblo (Areia) | Deserto | 1.800 | 900 |
| 3 | Tidewarden | Seave (Oceano) | Praia | 2.200 | 1.100 |
| 4 | Thornwarden | Thyra (Selva) | Selva | 2.700 | 1.350 |
| 5 | Frostwarden | Nix (Geada) | Gelo | 3.200 | 1.600 |
| 6 | Stonewarden | Saxum (Rocha) | Caverna | 3.800 | 1.900 |

## Identidade dos Wardens

Cada Warden tem uma forma própria de lutar. Não é só o mesmo ataque com outra cor.

| Guardião | Identidade visual | Identidade de combate |
| --- | --- | --- |
| Mata | Árvore ambulante | Raízes e controle de área |
| Pedra | Massa geológica | Impactos e terreno |
| Selva | Inseto vegetal construído | Combate corpo a corpo |
| Geada | Cervo congelado | Investidas e força física |
| Deserto | Pirâmide animada | Geometria e alinhamento |
| Oceano | Ostra colossal | Defesa, exposição e bolhas |

Os Wardens são importantes e perigosos, mas menores que as Runas. A evolução visual maior fica para as entidades originais.

### 1. Grovewarden

- **Runa:** Dumetum (Mata). **Local:** floresta de superfície.
- **Vida:** 1.250. **Fase 2:** 625.
- **Habilidades:**
  - Raiz que sobe do chão, com sombra antes.
  - Vinha que puxa devagar e trava o jogador.
  - Pulo que amassa o chão.
  - Teleporte lento entre árvores.
- **Fase 2:** pula mais, teleporta mais rápido, 2 vinhas juntas.
- **Eco:**
  - Arma: **Casca Viva** (melee).
  - Acessório: **Broto Teimoso** (cura pequena ao ser puxado).
  - Passiva: **Raiz Presa** (acertos seguram o inimigo por 1s, a cada 5s).

### 2. Dunewarden

- **Runa:** Sanblo (Areia). **Local:** deserto.
- **Vida:** 1.800. **Fase 2:** 900 (no código ainda é fase única).
- **Identidade visual:** pirâmide viva. Corpo em pirâmide truncada, abertura geométrica no centro, blocos pequenos flutuando em volta, base de fragmentos soltos, marcas antigas gravadas. Sem rosto, sem braços, sem pernas. Flutua.
- **Identidade de combate:** geometria, alinhamento e reorganização espacial.
- **Habilidades:**
  - **Geometria Instável:** três pontos de energia (dois no chão, um no ar) formam um triângulo; depois do aviso, a descarga atravessa as linhas.
  - **Distorção:** inclina o corpo e cria uma corrente de areia que empurra o jogador para o lado.
  - **Câmara Interna:** abre o centro e dispara uma descarga reta; o jogador sai da linha do aviso.
  - **Reorganização:** as placas giram em volta do núcleo. O núcleo fica exposto, mas as placas bloqueiam a aproximação.
- **Eco:**
  - Arma: **Bola de Areia** (ranged, arremesso que quica).
  - Acessório: **Casco de Escaravelho** (reduz dano de pancada).
  - Passiva: **Areia nos Olhos** (acertos deixam o inimigo lento e com visão curta).

### 3. Tidewarden

- **Runa:** Seave (Oceano). **Local:** praia.
- **Vida:** 2.200. **Fase 2:** 1.100 (no código ainda é fase única).
- **Identidade visual:** ostra colossal. Concha grande e assimétrica, camadas grossas azuladas e acinzentadas, núcleo mineral luminoso no interior (não é uma pérola redonda), apêndices aquáticos na base. Anda por pequenos impulsos de água.
- **Identidade de combate:** defesa, exposição e bolhas. Concha fechada = toma pouco dano; concha aberta = hora de atacar.
- **Habilidades:**
  - **Bolhas Errantes:** várias bolhas pequenas que perseguem o jogador e passam por blocos.
  - **Bolha de Pressão:** bolha grande e lenta que acompanha o jogador; quando estoura, solta bolhas menores.
  - **Maré Violenta:** fecha a concha, junta água e solta uma onda horizontal que empurra o jogador.
  - **Abertura Abissal:** abre a concha e dispara um jato de água reto; o núcleo fica exposto antes e depois do ataque.
- **Eco:**
  - Arma: **Pinça Coralina** (melee, agarra e puxa).
  - Acessório: **Concha Espelho** (reflete 1 projétil a cada 10s).
  - Passiva: **Maré** (andar na água não deixa lento).

### 4. Thornwarden

- **Runa:** Thyra (Selva). **Local:** selva.
- **Vida:** 2.700. **Fase 2:** 1.350 (no código ainda é fase única).
- **Identidade visual:** inseto vegetal construído. Corpo segmentado com placas de folha, dois braços compridos terminados em lâminas rígidas, cabeça pequena com coroa de folhas, pernas traseiras fortes, núcleo verde protegido no tórax. Parece projetado, não mutado.
- **Identidade de combate:** corpo a corpo agressivo. Ele próprio é a arma; não domina a arena com espinhos e vinhas.
- **Habilidades:**
  - **Corte Duplo:** cruza os braços e dá dois golpes rápidos em sequência, em alturas diferentes.
  - **Salto Predatório:** salta para perto do jogador; o ponto de pouso é marcado antes.
  - **Lâminas Dispersas:** leque de folhas em trajetórias fixas, com vãos seguros.
  - **Postura de Caça:** abaixa, encadeia golpes rápidos e termina com um golpe pesado que deixa uma abertura para contra-atacar.
- **Eco:**
  - Arma: **Foice de Espinho** (melee).
  - Acessório: **Esporo Grudento** (quem te encosta toma veneno).
  - Passiva: **Broto** (parado por 2s, planta uma flor que atira).

### 5. Frostwarden

- **Runa:** Nix (Geada). **Local:** gelo.
- **Vida:** 3.200. **Fase 2:** 1.600 (no código ainda é fase única).
- **Identidade visual:** cervo congelado, robusto e pesado. Corpo musculoso coberto de gelo, chifres irregulares de cristal, rachaduras congeladas nas pernas e no peito, formação azul-clara no tórax. Antigo e difícil de deter, não elegante.
- **Identidade de combate:** animal de impacto. Sem armadilhas e sem estruturas: o perigo está no peso e nas investidas.
- **Habilidades:**
  - **Investida dos Chifres:** aviso longo; avança rápido. Se erra e bate na parede, fica tonto e aberto para punição.
  - **Pisoteio Congelante:** patas dianteiras no chão; uma onda de gelo corre pela superfície.
  - **Sopro Invernal:** cone frontal de ar gelado, com alcance grande e preparo visível.
  - **Ruptura dos Chifres:** os chifres brilham e soltam fragmentos em volta; depois ele fica com a cabeça baixa e vulnerável.
- **Eco:**
  - Arma: **Chifre de Gelo** (ranged, lança estacas).
  - Acessório: **Casaco de Neve** (não escorrega no gelo).
  - Passiva: **Pegada Gelada** (acertos deixam o inimigo lento).

### 6. Stonewarden

- **Runa:** Saxum (Rocha). **Local:** caverna.
- **Vida:** 3.800. **Fase 2:** 1.900 (no código ainda é fase única).
- **Identidade visual:** massa geológica. Tronco muito largo feito de camadas de rocha, cabeça pequena encaixada entre os ombros, braços enormes com antebraços maiores, pernas curtas e resistentes, placas de pedra flutuando perto do corpo, abertura no peito com uma formação mineral diferente. Parece construído de formações geológicas, sem simetria perfeita.
- **Identidade de combate:** modifica a arena, usa o próprio peso e arremessa rochedos para cima, para atingir quem tenta ficar no alto.
- **Habilidades:**
  - **Impacto Profundo:** golpeia o chão; ondas de impacto correm pela superfície e o jogador precisa saltar.
  - **Arremesso de Rochas:** pega pedras soltas e arremessa para cima; elas sobem, caem em cima do jogador (no chão ou no ar) e quebram ao bater no bloco.
  - **Ruptura:** parte do chão se eleva e cria pilares temporários que alteram a movimentação.
  - **Compressão:** recolhe as placas, fica protegido por alguns segundos e solta uma explosão de energia mineral ao redor.
- **Eco:**
  - Arma: **Punho de Pedra** (melee).
  - Acessório: **Estalactite** (ao pular, cai uma pedra).
  - Passiva: **Casca de Rocha** (+5 de defesa por 5s ao matar).

## Hardmode (14)

### Guardiões finais (6) — os primeiros do Hardmode

| Ordem | Boss | Runa | Local | Vida | Fase 2 |
|---|---|---|---|---:|---|
| 7 | Echo Slime | Vidad (O Início) | Superfície / floresta | 14.000 | 7.000 |
| 8 | Duskfang | Myrkrot (O Caos) | Corrupção | 16.000 | 8.000 |
| 9 | Fleshmaw | Morveth (A Carne) | Carmesim | 18.000 | 9.000 |
| 10 | Dunelord | Sanblo (Areia) | Deserto | 20.000 | 10.000 |
| 11 | Deepmaw | Saxum (Rocha) | Cavernas | 22.000 | 11.000 |
| 12 | Frost Titan | Nix (Geada) | Gelo | 25.000 | 12.500 |

### 7. Echo Slime

- **Runa:** Vidad (O Início). **Local:** superfície / floresta.
- **Vida:** 14.000. **Fase 2:** 7.000.
- **Habilidades:**
  - Copia a última arma que o jogador usou por 6s (o ícone aparece em cima dele).
  - Fica resistente à classe que mais causou dano nele nos últimos 5s; o jogador troca de arma para confundir.
  - Divide em 2 slimes menores em 50% e em 25% de vida.
- **Fase 2:** pulos altos e cópia dupla.
- **Eco:**
  - Arma: **Slime Eco** (summon, um slime que copia o último ataque).
  - Acessório: **Gel Reflexivo** (10% de chance de refletir o dano).
  - Passiva: **Espelho** (trocar de arma dá +5% de dano por 2s).

### 8. Duskfang

- **Runa:** Myrkrot (O Caos). **Local:** Corrupção.
- **Vida:** 16.000. **Fase 2:** 8.000.
- **Habilidades:**
  - Investidas em zigue-zague.
  - Uivo: chama 3 filhotes.
  - Some na sombra e aparece atrás do jogador; os olhos aparecem 1s antes.
- **Fase 2:** a mordida escurece a tela do jogador por 3s (só um círculo de visão).
- **Eco:**
  - Arma: **Presa Sombria** (melee, rápida).
  - Acessório: **Olho no Escuro** (visão melhor no escuro).
  - Passiva: **Passo Sombrio** (dash curto a cada 8s).

### 9. Fleshmaw

- **Runa:** Morveth (A Carne). **Local:** Carmesim.
- **Vida:** 18.000. **Fase 2:** 9.000.
- **Habilidades:**
  - Tentáculos que seguram e puxam.
  - Engole o jogador por 2s; toma dano contínuo até sair.
  - Cospe bolas de carne que quicam.
- **Fase 2:** vomita 3 corações de carne; se chegarem até ele, curam; o jogador precisa destruir.
- **Eco:**
  - Arma: **Boca Carmim** (magic, cospe bolas que quicam).
  - Acessório: **Tentáculo** (puxa itens e inimigos pequenos).
  - Passiva: **Suga** (10% do dano causado vira vida, com limite).

### 10. Dunelord

- **Runa:** Sanblo (Areia). **Local:** deserto.
- **Vida:** 20.000. **Fase 2:** 10.000.
- **Habilidades:**
  - Areia movediça: poça que puxa o jogador para o centro.
  - Túmulos que abrem e soltam múmias.
  - Tempestade de areia: visão curta por 5s.
  - Caixão que gira e dispara raios de areia; ficar na sombra do caixão protege.
- **Fase 2:** dois caixões.
- **Eco:**
  - Arma: **Cetro de Areia** (magic, raio que ricocheteia).
  - Acessório: **Venda de Múmia** (imunidade a areia movediça).
  - Passiva: **Tempestade** (a cada 10s, uma rajada de areia nos inimigos).

### 11. Deepmaw

- **Runa:** Saxum (Rocha). **Local:** cavernas.
- **Vida:** 22.000. **Fase 2:** 11.000.
- **Habilidades:**
  - Cava no teto ou no chão; o chão treme 1s antes de sair.
  - Bote pelo som: se o jogador fica parado, erra o bote.
  - Grito sônico em cone.
- **Fase 2:** dobra de tamanho e divide o bote em dois.
- **Eco:**
  - Arma: **Presa Cega** (melee).
  - Acessório: **Ouvido Atento** (inimigos fora da tela aparecem no radar).
  - Passiva: **Sentido** (inimigos que se movem perto ficam mais lentos).

### 12. Frost Titan

- **Runa:** Nix (Geada). **Local:** gelo.
- **Vida:** 25.000. **Fase 2:** 12.500.
- **Habilidades:**
  - Pisada: rachaduras no chão que explodem depois.
  - Arremessa icebergs que quebram em estilhaços.
  - Sopro de gelo em linha que congela o chão.
- **Fase 2:** a nevasca empurra o jogador; pedaços de gelo caem e podem ser pegos e jogados nele (dano extra).
- **Eco:**
  - Arma: **Sopro Glacial** (magic, cone de gelo).
  - Acessório: **Núcleo de Gelo** (imunidade a congelar).
  - Passiva: **Peso** (pisar forte empurra inimigos).

### Divindades (8) — o meio e o fim do Hardmode

| Ordem | Boss | Domínio | Local | Vida | Fase 2 |
|---|---|---|---|---:|---|
| 13 | Saxum | A Rocha | Cavernas | 35.000 | 17.500 |
| 14 | Thyra | A Selva | Selva | 40.000 | 20.000 |
| 15 | Nix | A Geada | Gelo | 45.000 | 22.500 |
| 16 | Seave | O Oceano | Oceano | 50.000 | 25.000 |
| 17 | Sanblo | A Areia | Deserto | 55.000 | 27.500 |
| 18 | Ignis | A Chama | Inferno | 62.000 | 31.000 |
| 19 | Ubrus | A Sombra | Caverna funda | 70.000 | 35.000 |
| 20 | Skydís | A Tempestade | Céu | 80.000 | 40.000 |

### 13. Saxum

- **Domínio:** A Rocha. **Local:** cavernas.
- **Vida:** 35.000. **Fase 2:** 17.500.
- **Habilidades:**
  - Terremoto que abre rachaduras no chão; explodem depois.
  - Chuva de rochas; a sombra marca o chão.
  - Estalagmites que sobem em fileira.
- **Fase 2:** se parte em 2 (mão esquerda e mão direita). As mãos se juntam de novo em 8s se não forem destruídas juntas.
- **Eco:**
  - Arma: **Martelo de Saxum** (melee, racha o chão).
  - Acessório: **Coração de Pedra** (+defesa quando parado).
  - Passiva: **Terremoto** (ao cair de altura, explode o chão).

### 14. Thyra

- **Domínio:** A Selva. **Local:** selva.
- **Vida:** 40.000. **Fase 2:** 20.000.
- **Habilidades:**
  - Cresce árvores na arena; cada árvore cura ela por 10/s.
  - Cipós que prendem devagar e puxam.
  - Esporos que florescem em flores.
- **Fase 2:** cortar as árvores tira a cura; ela cresce mais rápido.
- **Eco:**
  - Arma: **Lança de Cipó** (melee).
  - Acessório: **Semente Viva** (planta flores que curam você).
  - Passiva: **Raiz** (cortar árvores solta mais madeira).

### 15. Nix

- **Domínio:** A Geada. **Local:** gelo.
- **Vida:** 45.000. **Fase 2:** 22.500.
- **Habilidades:**
  - Nevasca que empurra o jogador.
  - Cria 3 cópias de gelo; só a real toma dano, e a real pisca antes de atacar.
  - Espelhos de gelo refletem os tiros do jogador; podem ser quebrados.
- **Fase 2:** congela a arena em espelhos; o jogador usa os espelhos a favor.
- **Eco:**
  - Arma: **Espelho de Nix** (magic, raio que ricocheteia entre inimigos).
  - Acessório: **Mira de Gelo** (projéteis ricocheteiam).
  - Passiva: **Cópia** (a cada 15s, uma cópia sua atrai o próximo ataque).

### 16. Seave

- **Domínio:** O Oceano. **Local:** oceano.
- **Vida:** 50.000. **Fase 2:** 25.000.
- **Habilidades:**
  - A água sobe; o jogador nada e perde mobilidade.
  - Correntes que puxam para o centro.
  - Chama bichos do fundo (peixes e águas-vivas).
- **Fase 2:** vira uma onda gigante e passa; bolhas de ar dão fôlego e impulso.
- **Eco:**
  - Arma: **Tridente de Seave** (melee).
  - Acessório: **Pulmão de Bolha** (respira mais na água).
  - Passiva: **Corrente** (dash na água).

### 17. Sanblo

- **Domínio:** A Areia. **Local:** deserto.
- **Vida:** 55.000. **Fase 2:** 27.500.
- **Habilidades:**
  - Tempestade de areia: visão curta.
  - Areia movediça que afunda.
  - Túmulos antigos que abrem múmias.
- **Fase 2:** vira redemoinho e suga; para se bater em pedra.
- **Eco:**
  - Arma: **Lança de Dunas** (ranged).
  - Acessório: **Botas de Areia** (não afunda).
  - Passiva: **Duna** (ao correr, deixa um rastro que atrasa inimigos).

### 18. Ignis

- **Domínio:** A Chama. **Local:** inferno.
- **Vida:** 62.000. **Fase 2:** 31.000.
- **Habilidades:**
  - Ondas de magma com aviso.
  - Meteoros com sombra no chão.
  - Explosões em cadeia.
- **Fase 2:** o chão vira lava e sobram plataformas; meteoros quebram o escudo dele.
- **Eco:**
  - Arma: **Lâmina de Magma** (melee).
  - Acessório: **Coração de Fogo** (imunidade a queimadura).
  - Passiva: **Explosão** (inimigos mortos explodem).

### 19. Ubrus

- **Domínio:** A Sombra. **Local:** caverna funda.
- **Vida:** 70.000. **Fase 2:** 35.000.
- **Habilidades:**
  - Apaga as luzes da arena; tochas apagam, itens de luz funcionam.
  - Ataca pelas costas; os olhos aparecem antes.
  - Cria um clone de sombra do jogador, com ataques espelhados.
- **Fase 2:** o clone passa a usar os itens do jogador.
- **Eco:**
  - Arma: **Foice Sombria** (melee).
  - Acessório: **Olho de Ubrus** (visão no escuro).
  - Passiva: **Equilíbrio** (10% de chance de anular dano no escuro).

### 20. Skydís

- **Domínio:** A Tempestade. **Local:** céu.
- **Vida:** 80.000. **Fase 2:** 40.000.
- **Habilidades:**
  - Raios com marca no chão.
  - Vento que empurra.
  - Nuvens que servem de plataforma.
- **Fase 2:** tornado que suga projéteis e devolve; atrair o raio para o tornado o enfraquece.
- **Eco:**
  - Arma: **Arco de Skydís** (ranged, raio).
  - Acessório: **Asas de Nuvem** (voo curto).
  - Passiva: **Vento** (imunidade a empurrão).

## Pós-Moon Lord (10)

| Ordem | Boss | Domínio | Local | Vida | Fase 2 |
|---|---|---|---|---:|---|
| 21 | Myrkrot | O Caos | Corrupção | 220.000 | 110.000 |
| 22 | Morveth | A Carne | Carmesim | 250.000 | 125.000 |
| 23 | Dumetum | A Mata | Floresta | 280.000 | 140.000 |
| 24 | Sakra | A Luz | Hallow | 320.000 | 160.000 |
| 25 | Spaco | As Estrelas | Céu | 360.000 | 180.000 |
| 26 | Chronus | O Tempo | Arena própria | 410.000 | 205.000 |
| 27 | Moruz | O Fim | Arena própria | 470.000 | 235.000 |
| 28 | Vidad | O Início | Arena própria | 540.000 | 270.000 |
| 29 | Orrun | O Escriba | Arena própria | 700.000 | 350.000 |
| 30 | The Hollow Before | O Vazio | Cenário próprio | 1.000.000 | 500.000 |

### 21. Myrkrot

- **Domínio:** O Caos. **Local:** Corrupção.
- **Vida:** 220.000. **Fase 2:** 110.000.
- **Habilidades:**
  - A arena apodrece e encolhe com o tempo.
  - Corrupção espalha pelo chão e acelera o encolhimento.
  - Quanto mais o jogador para, mais rápido a arena encolhe.
- **Fase 2:** divide em 3 pedaços que lutam juntos.
- **Eco:**
  - Arma: **Presa do Caos** (melee).
  - Acessório: **Núcleo Corrompido** (+dano conforme inimigos por perto).
  - Passiva: **Apodrecer** (inimigos mortos deixam uma poça que causa dano).

### 22. Morveth

- **Domínio:** A Carne. **Local:** Carmesim.
- **Vida:** 250.000. **Fase 2:** 125.000.
- **Habilidades:**
  - Vários corpos que se juntam.
  - Braços gigantes que seguram.
  - Cada parte arrancada vira um bebê de carne; o jogador pode pegar e arremessar nele.
- **Fase 2:** junta tudo num corpo só, com uma boca gigante.
- **Eco:**
  - Arma: **Chicote de Carne** (melee).
  - Acessório: **Coração Extra** (vida extra).
  - Passiva: **Assimilar** (ao matar, ganha vida).

### 23. Dumetum

- **Domínio:** A Mata. **Local:** floresta.
- **Vida:** 280.000. **Fase 2:** 140.000.
- **Habilidades:**
  - Raízes pelo mapa todo.
  - Árvore colossal que luta; o selo aparece e ele dorme dentro.
- **Fase 2:** as raízes seguram o próprio selo; quebrar todas expõe o Dumetum.
- **Mudança de mundo:** ao morrer, o selo quebra (efeito de pilar) e o mundo muda: árvores mortas e retorcidas, Living Grove alterado, ecos de raiz mais fortes.
- **Eco:**
  - Arma: **Coração de Dumetum** (summon, uma árvore que luta).
  - Acessório: **Raiz Mãe** (regenera vida longe de inimigos).
  - Passiva: **Crescer** (plantar árvores é mais rápido).

### 24. Sakra

- **Domínio:** A Luz. **Local:** Hallow.
- **Vida:** 320.000. **Fase 2:** 160.000.
- **Habilidades:**
  - Ataques em linha reta; espelhos de luz refletem os raios dela e o jogador pode redirecionar.
  - Luz total: sem sombra para se esconder; cria pontos cegos.
- **Fase 2:** os espelhos giram; o jogador usa os espelhos contra ela.
- **Eco:**
  - Arma: **Raio de Sakra** (magic).
  - Acessório: **Anel de Luz** (luz própria).
  - Passiva: **Brilho** (projéteis inimigos ficam mais lentos perto de você).

### 25. Spaco

- **Domínio:** As Estrelas. **Local:** céu.
- **Vida:** 360.000. **Fase 2:** 180.000.
- **Habilidades:**
  - Fragmentos caem na arena e viram plataformas.
  - Gravidade muda: o jogador fica mais leve.
- **Fase 2:** um meteorito cai devagar; o jogador desvia e usa os fragmentos.
- **Eco:**
  - Arma: **Cetro Estelar** (magic).
  - Acessório: **Fragmento de Estrela** (estrelas caem ao usar mana).
  - Passiva: **Leveza** (pulo mais alto).

### 26. Chronus

- **Domínio:** O Tempo. **Local:** arena própria.
- **Vida:** 410.000. **Fase 2:** 205.000.
- **Habilidades:**
  - Acelera e desacelera o jogador.
  - Congela projéteis no ar.
  - Volta a fase: cura até um ponto, uma vez.
  - O relógio da arena mostra quando ele vai voltar.
- **Fase 2:** troca de lugar com o jogador.
- **Eco:**
  - Arma: **Lâmina do Tempo** (melee).
  - Acessório: **Relógio Quebrado** (recarrega habilidades mais rápido).
  - Passiva: **Lentidão** (a cada 15s, o tempo dos inimigos fica mais lento por 3s).

### 27. Moruz

- **Domínio:** O Fim. **Local:** arena própria.
- **Vida:** 470.000. **Fase 2:** 235.000.
- **Habilidades:**
  - Cada acerto marca o jogador com um fio; mais fios = mais dano.
  - Passar por uma fonte de cura corta um fio.
- **Fase 2:** colheita: todos os fios puxam ao mesmo tempo.
- **Eco:**
  - Arma: **Foice de Moruz** (melee).
  - Acessório: **Fio da Morte** (inimigos com pouca vida tomam mais dano).
  - Passiva: **Ceifar** (acerto em inimigo com 10% de vida mata na hora, a cada 20s).

### 28. Vidad

- **Domínio:** O Início. **Local:** arena própria.
- **Vida:** 540.000. **Fase 2:** 270.000.
- **Habilidades:**
  - Cresce de novo durante a luta.
  - Cria vida: flores e bichos que atrapalham.
- **Fase 2:** vira um ovo e renasce mais forte uma vez; o ovo pode ser destruído antes de chocar (se não, ele volta com mais vida).
- **Eco:**
  - Arma: **Semente do Início** (summon).
  - Acessório: **Coração de Broto** (cura ao plantar).
  - Passiva: **Nascer** (ao morrer, revive com 10% de vida, uma vez por minuto).

### 29. Orrun

- **Domínio:** O Escriba. **Local:** arena própria. Semi-boss final.
- **Vida:** 700.000. **Fase 2:** 350.000.
- **Habilidades:**
  - Reescreve regras na arena: gravidade invertida, tiros do jogador mais lentos, plataformas somem.
  - Cada regra aparece escrita no ar com um símbolo; atirar no símbolo cancela a regra.
  - Usa o Virelith como arma: palavras viram projéteis.
- **Fase 2:** escreve 2 regras ao mesmo tempo.
- **Eco:**
  - Arma: **Pena de Orrun** (magic, escreve projéteis).
  - Acessório: **Página em Branco** (cancela 1 ataque por luta).
  - Passiva: **Reescrever** (a cada 30s, anula uma regra de boss).

### 30. The Hollow Before

- **Domínio:** O Vazio. **Local:** cenário próprio. Boss final.
- **Vida:** 1.000.000. **Fase 2:** 500.000.
- **Habilidades:**
  - Começa sem forma e copia os ataques dos bosses que o jogador já matou.
  - Fase 2: copia os Ecos do jogador.
  - Fase 3: o vazio puro apaga partes da arena.
  - O jogador usa os Ecos dos deuses contra ele.
- **Eco:** não tem. É o fim da campanha.

## Resumo por runa

| Runa | Bosses | Total |
|---|---|---:|
| Dumetum (Mata) | Grovewarden, Dumetum | 2 |
| Myrkrot (Caos) | Duskfang, Myrkrot | 2 |
| Morveth (Carne) | Fleshmaw, Morveth | 2 |
| Vidad (Início) | Echo Slime, Vidad | 2 |
| Sanblo (Areia) | Dunewarden, Dunelord, Sanblo | 3 |
| Saxum (Rocha) | Stonewarden, Deepmaw, Saxum | 3 |
| Nix (Geada) | Frostwarden, Frost Titan, Nix | 3 |
| Seave (Oceano) | Tidewarden, Seave | 2 |
| Thyra (Selva) | Thornwarden, Thyra | 2 |
| Ignis (Chama) | Ignis | 1 |
| Ubrus (Sombra) | Ubrus | 1 |
| Skydís (Tempestade) | Skydís | 1 |
| Sakra (Luz) | Sakra | 1 |
| Spaco (Estrelas) | Spaco | 1 |
| Chronus (Tempo) | Chronus | 1 |
| Moruz (Fim) | Moruz | 1 |
| Orrun (Escriba) | Orrun | 1 |
| The Hollow Before (Vazio) | The Hollow Before | 1 |

## A ordem não dita (resumo)

- Pré-Hardmode: 1.250 a 3.800 de vida. O Grovewarden é o mais fraco. O Stonewarden é o mais forte.
- Hardmode: 14.000 a 80.000. Os guardiões finais vão de 14.000 a 25.000. As divindades vão de 35.000 a 80.000.
- Pós-Moon Lord: 220.000 a 1.000.000. Orrun e The Hollow Before são os dois últimos.
- O jogador sente a ordem pela vida, pelo dano e pelos ataques. Nada obriga a seguir a lista.
