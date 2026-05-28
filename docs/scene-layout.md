# Layout da cena de treino — VR mobile (iOS + Google Cardboard)

Este documento descreve uma cena de **treinamento simples**, pensada para ser **confortável** e **leve** em telemóvel com viewer Cardboard: poucos objetos, distâncias moderadas e interação por **gaze** (dwell), alinhada aos scripts em `unity-app/VR/Assets/Scripts/` (equivalente a `unity-app/Assets/Scripts/` via link simbólico) e à montagem pelo menu **Tools → VR → Setup Mobile VR Scene** (`SetupVRSceneEditor.cs`).

## Objetivo

- Familiarizar o utilizador com o **olhar como input** (raycast a partir do centro da vista).
- Guiar **passo a passo** sem sobrecarga cognitiva ou visual.
- Manter **desempenho** estável (geometria simples, UGUI mínimo em World Space).

## Layout da sala

- **Ambiente:** espaço aberto e neutro (cor de céu / URP por defeito ou fundo simples). Não é obrigatório modelar uma sala fechada; o foco é legibilidade e conforto.
- **Chão implícito:** o utilizador está “em pé” ou sentado; não é necessário um mesh de chão para o MVP, mas pode acrescentar-se um plano discreto para ancoragem visual se desejado.
- **Conteúdo principal:** tudo o que importa para o fluxo fica **à frente** da câmera, num arco entre **~4 m e ~7 m** de profundidade (valores aproximados no mundo), ligeiramente distribuído em **X** e **Y** para evitar que os alvos fiquem todos no mesmo ponto.

## Posição do utilizador

- **Rig / câmera:** o ponto de vista é o da **Main Camera** (ou câmera central do rig XR quando integrar Cardboard). No template URP típico, a câmera pode estar por exemplo em `(0, 1, -10)` olhando para **+Z**.
- **Altura (~1,6–1,7 m):** corresponde a olhar aproximadamente ao nível dos olhos de um adulto em pé; ajuste `Y` se o público for maioritariamente sentado ou crianças.
- **Rotação:** o utilizador **roda a cabeça** no mundo real; os objetos devem estar majoritariamente no **hemisfério frontal** inicial (sem obrigar a rotações extremas no primeiro contacto).

## Posição do painel inicial

- **Função:** instruções iniciais + primeira tarefa de dwell no painel.
- **Sugestão:** um **Quad** grande (por exemplo escala ~2,2 × 1,4 m), centrado em frente ao utilizador, aproximadamente em **`(0, 1,6, -6,5)`** (metros), com rotação **`(0°, 180°, 0°)`** para o plano virado para a câmera quando esta olha para **+Z**.
- **Collider:** obrigatório no mesmo `GameObject` que o `GazeInteractable` (o script exige `Collider`).

## Posição dos 3 objetos interativos

Objetos simples (ex.: **cubos** ~0,45 m) para manter a cena leve; colocar num **arco ligeiramente inferior e lateral** ao painel para variedade natural de movimento da cabeça:

| Objeto   | Papel no fluxo | Posição sugerida (aprox.) |
|----------|----------------|----------------------------|
| Objeto 1 | Primeiro alvo após o painel | `(1,8, 1,2, -5,5)` |
| Objeto 2 | Segundo alvo | `(-1,8, 1,2, -5,5)` |
| Objeto 3 | Terceiro alvo | `(0, 2,4, -5,5)` |

Ajuste fino: mantenha distâncias semelhantes entre si e ao painel para **tempos de foco** consistentes; evite colocar alvos muito perto da câmera (< ~2 m) ou com ângulos muito altos em baixo.

## Fluxo de ativação

1. **Painel inicial** — único `GazeInteractable` ativo; o utilizador mantém o olhar até cumprir o *dwell* (`GazeInteractable` + `GazePointer`).
2. **Objeto 1** — após conclusão do painel, o `TrainingFlowManager` desativa o painel e ativa só o objeto 1.
3. **Objeto 2** — após conclusão do objeto 1.
4. **Objeto 3** — após conclusão do objeto 2.
5. **Mensagem final** — o `FeedbackPanel` mostra o estado de conclusão (texto dedicado / grupo de conclusão).

A lógica está centralizada no **`TrainingFlowManager`**; o **`GazePointer`** deve estar na câmera que representa o centro da vista.

## Mensagens exibidas (texto por defeito nos scripts)

| Fase            | Mensagem (resumo) |
|-----------------|-------------------|
| Painel inicial  | Orientação a olhar para o painel até completar o foco. |
| Objeto 1       | Indicação a ativar o objeto 1 com o olhar. |
| Objeto 2       | Idem para o objeto 2. |
| Objeto 3       | Idem para o objeto 3. |
| Conclusão      | Confirmação de treino concluído e sugestão de retirar o telemóvel do viewer. |

Os textos completos são configuráveis no Inspector do `TrainingFlowManager`. O `FeedbackPanel` usa **dois** elementos de texto (instrução + conclusão) num **Canvas World Space**.

## Cuidados de conforto em mobile VR (iOS + Cardboard)

- **Duração:** sessões curtas; o treino deve caber em **1–3 minutos** na primeira utilização.
- **Dwell:** tempos de foco **não muito longos** (ex.: 1,5–2,5 s); evitar fadiga; permitir cancelar implicitamente ao desviar o olhar (o script repõe o temporizador).
- **Movimento:** preferir **conteúdo estático** e câmera só por tracking da cabeça; evitar acelerações artificiais da câmera.
- **UI:** texto **grande**, alto contraste, poucas linhas por ecrã; Canvas World Space com escala legível à distância de leitura.
- **Iluminação real:** lembrar que o utilizador pode precisar de **permissão da câmara** para o QR do viewer (requisito do SDK Cardboard no iOS); num espaço bem iluminado o fluxo de pareamento é mais fiável.
- **Temperatura e peso:** telemóvel aquece em VR; pausas e gráficos leves ajudam.
- **Orientação:** seguir o [quickstart Unity do Cardboard](https://developers.google.com/cardboard/develop/unity/quickstart) (paisagem, definições de *player* e XR Plug-in Management).

## Nomes dos GameObjects sugeridos no Unity

| Nome | Conteúdo sugerido |
|------|-------------------|
| `TrainingMVP` | Raiz de organização de todo o treino (opcional mas útil). |
| `InitialPanel` | Quad + `GazeInteractable` (painel inicial). |
| `Interactable_Step1` | Cubo (ou mesh simples) + `GazeInteractable`. |
| `Interactable_Step2` | Idem. |
| `Interactable_Step3` | Idem. |
| `FeedbackWorldUI` | `Canvas` (World Space) + `FeedbackPanel` + textos filhos (ex.: `InstructionText`, `CompletionText`). |
| `TrainingFlow` | `GameObject` vazio com `TrainingFlowManager` e referências preenchidas. |
| `Main Camera` | Câmera principal + `GazePointer` (referência à própria `Camera`). |

Manter a **Main Camera** com tag `MainCamera` para o `GazePointer` encontrar a câmera quando o campo não está atribuído.

---

*Referência de implementação:* scripts `GazePointer`, `GazeInteractable`, `TrainingFlowManager`, `FeedbackPanel`; montagem em `Assets/Editor/SetupVRSceneEditor.cs` (menu **Tools → VR → Setup Mobile VR Scene**).
