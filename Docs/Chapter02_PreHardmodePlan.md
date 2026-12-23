# Virelith — Capítulo 02: Armas e Inimigos do Pré-Hardmode

Documento de design do primeiro pacote de armas, materiais e inimigos comuns do pré-Hardmode.
Nada aqui foi testado em jogo ainda. Números podem mudar depois de testar.

## Ideia do capítulo

- Cada Warden (menos o Grovewarden, que já tem a Casca Viva) solta um **núcleo** próprio.
- O núcleo é o material de crafting das armas do bioma dele.
- Quando o Warden morre, o bioma dele ganha um **inimigo comum novo**.
- O inimigo novo também pode soltar o núcleo do Warden (25%), para o jogador não precisar refazer o boss muitas vezes.
- Todas as armas são do pré-Hardmode (equivalente a Anvil / Bookcases, perto de Demonite/Crimtane até Molten).
- Nenhuma classe nova: só melee, ranged, magic e summon.

## Materiais de boss

| Material | Boss | Drop garantido | Uso |
| --- | --- | ---: | --- |
| Dune Core | Dunewarden | 2 a 4 | Bumerangue, arco, bola de areia, cajado |
| Brine Core | Tidewarden | 2 a 4 | Blaster, livro, chicote, lanterna |
| Thorn Core | Thornwarden | 2 a 4 | Ioio, livro, chicote, cajado de invocação |
| Frost Core | Frostwarden | 2 a 4 | Espada |
| Stone Core | Stonewarden | 2 a 4 | Lança |

Os Wardens continuam soltando Living Bark e Root Fiber como antes.

## Armas

### Melee (4)

| Arma | Dano | Efeito | Receita (Anvil) |
| --- | ---: | --- | --- |
| Dune Boomerang | 16 | Vai, curva de leve, volta para a mão. Quica nos blocos. Acerta 1 inimigo e some. 50% de chance de aplica Slow (2s). | Dune Core 3 + Living Bark 8 + Sand Block 25 |
| Stone Spear | 20 | Lança de estocada: alcance maior que espada e empurrão forte. Acerta 1 inimigo. | Stone Core 3 + Living Bark 12 |
| Thorn Yoyo | 15 | Ioio vanilla. Envenena e marca o alvo para os summons atacarem primeiro. | Thorn Core 3 + Living Bark 8 + Jungle Spores 6 |
| Frostbite Saber | 22 | Cada golpe aplica Frostburn (2s). 25% de chance de aplica Slow (1,5s). Auto-reuse. | Frost Core 3 + Living Bark 12 + Ice Block 25 |

### Ranged (3)

| Arma | Dano | Efeito | Receita (Anvil) |
| --- | ---: | --- | --- |
| Scarab Bow | 14 | Usa flechas (tiro mais lento). 25% de chance de soltar junto uma pelota de areia que quica nos blocos. Acerta 1 inimigo. | Dune Core 3 + Living Bark 10 + Antlion Mandible 3 |
| Sand Ball | 18 | Arremesso consumível. Cai com gravidade e quica nos blocos. Acerta 1 inimigo. Craft gera 40. | Dune Core 2 + Sand Block 30 |
| Brine Blaster | 11 | Sem munição. Dispara 2 bolhas em leque leve. Cada bolha acerta 1 inimigo e aplica Wet. | Brine Core 4 + Living Bark 10 + Coral 10 + Gel 15 |

### Magic (3)

| Arma | Dano | Efeito | Receita |
| --- | ---: | --- | --- |
| Dune Staff | 18 | Raio de areia que quica nos blocos e acerta 1 inimigo. | Dune Core 4 + Living Bark 10 + Fallen Star 2 (Anvil) |
| Thorn Tome | 11 | Livro. Dispara 3 espinhos em leque; cada um acerta 1 inimigo e envenena. | Thorn Core 3 + Book 1 + Living Bark 10 (Bookcase) |
| Brine Tome | 22 | Livro. Orbe lento que acerta 1 inimigo e aplica Slow. | Brine Core 3 + Book 1 + Coral 8 + Gel 10 (Bookcase) |

### Summon (4)

| Arma | Dano | Efeito | Receita |
| --- | ---: | --- | --- |
| Thorn Whip | 14 | Chicote. Acertos envenenam e mandam os summons focarem o alvo. 14 segmentos. | Thorn Core 4 + Living Bark 10 + Vine Rope 10 (Anvil) |
| Brine Lash | 16 | Chicote mais longo e mais lento. Aplica Slow e Wet. 18 segmentos. | Brine Core 4 + Living Bark 10 + Coral 10 + Gel 10 (Anvil) |
| Thornling Staff | 12 | Invoca um Thornling voador que persegue e morde o inimigo mais perto. | Thorn Core 4 + Living Bark 10 + Jungle Spores 6 (Anvil) |
| Brine Lantern | 12 | Invoca uma água-viva flutuante que fica perto do jogador e atira bolhas. | Brine Core 4 + Living Bark 10 + Coral 8 + Fallen Star 1 (Anvil) |

Observação: os summons contam pelo número de projéteis ativos do jogador (limite = `maxMinions`), no mesmo estilo do Bestiary of Living Ink.

## Inimigos comuns novos

Cada um só nasce depois que o Warden do bioma morre (flag nova no `VirelithWorldSystem`).
A mensagem de chat avisa o jogador quando o bioma "acorda".

| Inimigo | Bioma | Libera com | Vida | Dano | Defesa | Comportamento | Drops |
| --- | --- | --- | ---: | ---: | ---: | --- | --- |
| Dune Scarab | Deserto (superfície) | Dunewarden | 70 | 12 | 4 | Anda rápido e pula em direção ao jogador. | Root Fiber 50%; Dune Core 25% |
| Brine Skitter | Praia | Tidewarden | 85 | 14 | 5 | Anda em pulos curtos. | Root Fiber 50%; Brine Core 25% |
| Thorn Stalker | Selva | Thornwarden | 110 | 16 | 4 | Salta para cima do jogador quando chega perto. | Root Fiber 50%; Thorn Core 25% |
| Frost Wisp | Neve/gelo (superfície e subterrâneo raso) | Frostwarden | 60 | 12 | 2 | Flutua, atravessa blocos e persegue devagar. | Root Fiber 50%; Frost Core 25% |
| Stone Grub | Caverna comum | Stonewarden | 160 | 18 | 14 | Lento, muito resistente a empurrão; pula quando bloqueado. | Root Fiber 50%; Stone Core 25%; Living Bark 25% |

O Rootcrawler já existia e continua ligado à morte do Grovewarden.

## Pendências e ideias para depois

- Testar dano e velocidade de cada arma em jogo.
- Ajustar drop dos núcleos se o jogador precisar de mais receitas do que os 2–4 por luta dão.
- Os Ecos (1 arma + 1 acessório + 1 passiva por boss) continuam planejados para depois.
- Novos inimigos de Corrupção/Carmesim do pré-Hardmode podem entrar quando houver boss dessas runas.
