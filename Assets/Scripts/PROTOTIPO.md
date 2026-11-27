# Protótipo FPS Zumbi

Cena greybox para validar o ciclo principal do GDD: sobreviver a ondas, escolher uma arma e eliminar zumbis antes de perder a vida.

## Como iniciar

1. Abra o projeto no Unity 6.3.
2. No menu, escolha **FPS Zumbi > Criar cena de protótipo jogável**.
3. A cena abre com Player, Player Camera, Arena Floor, Arena Cover 1–16 e Arena Light visíveis na Hierarchy. Pressione Play.

A cena original `MainScene` permanece intacta. O comando também registra a cena de protótipo nas Build Settings.

## Controles

- **WASD:** mover; **Shift:** correr; **Espaço:** pular.
- **Mouse:** mirar; **botão esquerdo:** disparar.
- **1:** Pistola Neon (munição ilimitada); **2:** Viper automática; **3:** Tactical Pump; **4:** Bouncer explosivo.
- **R:** recarregar; **Esc:** liberar o cursor; após a derrota, **R** reinicia a cena.

## Escopo desta fatia

Inclui arena de teste gerada por primitivas no Editor, HUD, vida, ondas crescentes, pooling de zumbis, armas hitscan e granada física com dano em área. As variantes Walker, Runner, Brute e Boomer têm velocidades, resistências, tamanhos e ataques distintos. Os valores são hipóteses iniciais para ajuste em Play Mode. Zumbis e efeitos são objetos de runtime e aparecem na Hierarchy durante o Play Mode.

Modelos/animações Mixamo, NavMesh, efeitos de áudio e pooling para popups/projéteis ficam para uma próxima fatia; os zumbis usam navegação direta de greybox para o protótipo funcionar sem bake de NavMesh.
