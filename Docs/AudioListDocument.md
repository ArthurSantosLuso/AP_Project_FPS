<!-- markdownlint-disable-file MD033 -->
<!-- markdownlint-disable-file MD034 -->
<!-- markdownlint-disable-file MD024 -->

# SFX para Altershot

## Player

### Movimentação

- Passos
  - 4 ou 5 sons diferentes
  - Se possivel, ter variações, como passos em pedra, terra e água

- Dash

![Dash](ImagesSFX/PlayerDash.gif)

- Salto

![Jump](ImagesSFX/PlayerJump.gif)

- Aterrar
  - Som que toca quando o player volta a estar no chão depois de estar no ar.

### Combate

#### Disparos

- Disparo Aether
  - Descrição: É o tiro regular. Visualmente é uma bullet cinza com um trail de "água".

- Disparo Cinder
  - Descrição: Essa bullet causa dano em área ao acerta um inimigo ou objecto, é um tipo de fogo. Visualmente é um fogo de cor turquesa e com outline rosa.

- Disparo Hush
  - Descrição: Essa Bullet é a bullet que prende os inimigos, é representada a partir de correntes laranjas.

  ![HushChains](ImagesSFX/HushChains.png)

- Disparo Choir
  - Descrição:

- Disparo Burden
  - Descrição:

- Disparo Blindspot
  - Descrição:

#### Habilidades

- Habilidade Aether
  - Descrição: Todos os tiros são disparados em sequência automática (como se fosse uma arma automática)
  - Sugestão: Como essa habilidade é apenas disparos em sequencia, pode ser reutilizado o som de disparo. Então não seria preciso implementar nada.

- Habilidade Cinder (Habilidade e Queimar)
  - Descrição: Ao segurar, o disparo vai afetar uma área maior e causar mais dano e os inimigos ficam a queimar por X segundos.

  ![ChargeEffect](ImagesSFX/CinderAbilityCharge.gif) Exemplo de Charge de habilidade

  ![BurningEffect](ImagesSFX/BurningEffectIdea.jpg) Exemplo de inimigo a queimar

- Habilidade Hush
  - Descrição: Criar uma área de tempestade de correntes. Todos inimigos dentro dela são paralizados e presos por X segundos.

  ![HushAbility](ImagesSFX/HushAbility.gif)

- Habilidade Choir
  - Descrição:

- Habilidade Burden
  - Descrição:

- Habilidade Blindspot
  - Descrição:

### Vida

- Sofrer dano

![Damage](ImagesSFX/PlayerGetDamaged.gif)

- Morte

![Death](ImagesSFX/PlayerDeath.gif)

## Inimigos

### Inimigo Basico

![SimpleEnemyConcept](ImagesSFX/SimpleEnemyConcept.png)

#### Movimentação

- Andar / Correr
  - Aqui pode-se reutilizar o mesmo efeito para ambos, com um pitch maior ou menor

![SimpleEnemyWalk](ImagesSFX/EnemyWalk.gif)

#### Combate

- Atacar

![SimpleEnemyAttack](ImagesSFX/SimpleEnemyAttack.gif)

- Desvio

![SimpleEnemyDogde](ImagesSFX/SimpleEnemyDodge.gif)

### Inimigo Bomber

#### Movimentação

- Voar

![BomberEnemyFly](ImagesSFX/BomberEnemyFly.gif)

- Indo atrás do player
  - Sugestão: Som de "beep", como se fosse os segundos de uma bomba a passar  

#### Combate

- Atacar
  - Ele auto destroi-se com uma explosão

### Inimigo Tank/Escudo

#### Movimentação

#### Combate

### Vida (Efeitos servem para todos inimigos)

- Sofrer Dano

![EnemyDamaged](ImagesSFX/SimpleEnemyAttacked.gif)

## Ambiente

### Props

### Som Ambiente

## UI

- Click em botão de UI
![GifBotao](ImagesSFX/Click_UI.gif)

- Efeito quando rato está por cima de algum botão
![GifBotao](ImagesSFX/HoverButton_UI.gif)

- Efeito ao mexer em slides do UI
![GifBotao](ImagesSFX/Slider_UI.gif)

- Efeito ao Salvar o jogo
![GifBotao](ImagesSFX/Save_UI.gif)

## Outro

- Som de antecipação dos ataques dos inimigos (Ver gif do ataque do inimigo basico). É representado por um faixo de luz.
