# Hierarquia sugerida — `MainScene` (Unity, VR mobile + Google Cardboard)

Documento de referência para organizar a **`Assets/Scenes/MainScene.unity`** (ou equivalente no build). Combina um **rig de câmara** compatível com **Cardboard XR Plugin**, o **MVP de treino** por gaze e os elementos mínimos de **iluminação / URP**.

> **Nota:** O Unity pode gerar nomes ligeiramente diferentes consoante o template (3D URP, XR Interaction Toolkit, etc.). Ajuste os nomes para o que o seu projeto já usa; mantenha a **separação lógica** (rig vs. conteúdo vs. UI).

---

## Visão em árvore

```text
MainScene (raiz da cena — não é um GameObject)
│
├── Directional Light
│   └── [Componentes] Light, Universal Additional Light Data (URP)
│
├── Global Volume
│   └── [Componentes] Volume (URP)
│
├── CameraRig_Cardboard          ← origem do jogador / altura dos olhos
│   └── Main Camera               ← tag: MainCamera; centro da vista (gaze)
│       ├── [Componentes] Camera, AudioListener,
│       │   Universal Additional Camera Data (URP),
│       │   GazePointer           ← raycast viewport (0.5, 0.5)
│       └── (opcional) CardboardReticlePointer   ← se usar sample Hello Cardboard
│
├── TrainingMVP                   ← agrupa conteúdo do fluxo de treino
│   ├── InitialPanel
│   │   └── [Componentes] MeshFilter, MeshRenderer, MeshCollider (Quad),
│   │       GazeInteractable
│   │
│   ├── Interactable_Step1
│   │   └── [Componentes] MeshFilter, MeshRenderer, BoxCollider (Cube),
│   │       GazeInteractable
│   │
│   ├── Interactable_Step2
│   │   └── [Componentes] MeshFilter, MeshRenderer, BoxCollider,
│   │       GazeInteractable
│   │
│   ├── Interactable_Step3
│   │   └── [Componentes] MeshFilter, MeshRenderer, BoxCollider,
│   │       GazeInteractable
│   │
│   ├── FeedbackWorldUI           ← Canvas World Space + textos
│   │   ├── [Componentes] Canvas, CanvasScaler, GraphicRaycaster,
│   │   │   RectTransform, FeedbackPanel
│   │   ├── InstructionText
│   │   │   └── [Componentes] RectTransform, CanvasRenderer, Text (uGUI)
│   │   └── CompletionText
│   │       └── [Componentes] RectTransform, CanvasRenderer, Text (uGUI)
│   │
│   └── TrainingFlow
│       └── [Componentes] TrainingFlowManager
│
└── (opcional) EventSystem        ← só se precisar de input UI por toque/raio UI
    └── [Componentes] EventSystem, StandaloneInputModule (ou Input System UI)
```

---

## Raiz da cena — resumo por GameObject

| GameObject | Papel | Colliders / física |
|------------|--------|---------------------|
| **Directional Light** | Iluminação global; sombras opcionais (leves em mobile). | Nenhum. |
| **Global Volume** | Pós-processamento URP (ex.: correcção de cor); manter perfil **simples** em mobile. | Nenhum. |
| **CameraRig_Cardboard** | `Transform` à altura dos olhos (~1,6 m); move-se com o **head tracking** do Cardboard (câmara filha atualizada pelo XR). | Nenhum (só transform). |
| **Main Camera** (filho do rig) | Vista estereoscópica; **único** `AudioListener` típico; **GazePointer** usa esta `Camera`. | Nenhum na câmera. |
| **TrainingMVP** | Organização; sem collider. | Nenhum. |
| **InitialPanel** | Primeiro alvo de gaze; superfície visível + hit. | **MeshCollider** (Quad) ou equivalente; não trigger, salvo decisão de design. |
| **Interactable_Step1/2/3** | Alvos seguintes do fluxo. | **BoxCollider** (Cubo primitivo) por defeito. |
| **FeedbackWorldUI** | Painel de instruções/conclusão no mundo. | Nenhum no Canvas (gaze usa **Physics** nos alvos 3D; este UI é só leitura visual). |
| **TrainingFlow** | Orquestra fases e referências no Inspector. | Nenhum. |
| **EventSystem** (opcional) | Necessário se houver interação **uGUI** por ponteiro/touch; o MVP de gaze nos cubos **não** exige hit em UI. | Nenhum. |

---

## CameraRig / Cardboard

- **`CameraRig_Cardboard`:** nome sugerido para o objeto que representa o **pivot do jogador**. Em projetos XR pode chamar-se `XR Origin`, `VR_Root` ou, no sample **Hello Cardboard**, algo como **`Player`** com a câmera como filho.
- Coloque o rig na origem lógica do nível **`(0, alturaOlhos, 0)`** e deixe o **Cardboard / XR Management** atualizar a rotação (e posição, se aplicável) da **Main Camera** filha.
- **`Main Camera`:** deve manter a tag **`MainCamera`** para `GazePointer` resolver `Camera.main` quando o campo não estiver preenchido.
- **`GazePointer`:** no mesmo GameObject que a **Camera** (centro da vista em modo mono do editor; em play com Cardboard, o pipeline XR usa a câmara correta).
- Integração com o sample Google: pode existir **retícula** (`CardboardReticlePointer`) como filho da câmera; o nosso MVP usa **raycast físico** + `GazeInteractable` — os dois podem coexistir se as layers estiverem bem definidas.

---

## Canvas de feedback (`FeedbackWorldUI`)

- **Render Mode:** **World Space**.
- **Filhos:** `InstructionText` e `CompletionText` (componentes **`Text`** uGUI + `RectTransform`).
- **`FeedbackPanel`:** no root do Canvas; referencia os dois `Text` e, opcionalmente, o GameObject do texto de conclusão como **grupo** para mostrar/ocultar.
- **Escala / distância:** ajustar `RectTransform` e `localScale` do Canvas para leitura confortável (ver também `docs/scene-layout.md`).
- **Colliders:** normalmente **nenhum** no Canvas do MVP; o gaze atua nos **meshes 3D** com collider atrás do painel de instruções no mundo (Quad inicial + cubos).

---

## Objetos interativos

| GameObject | Mesh | Collider | Scripts |
|------------|------|----------|---------|
| `InitialPanel` | Quad | `MeshCollider` | `GazeInteractable` (+ `MeshRenderer` / `MeshFilter`) |
| `Interactable_Step1` | Cube | `BoxCollider` | `GazeInteractable` |
| `Interactable_Step2` | Cube | `BoxCollider` | `GazeInteractable` |
| `Interactable_Step3` | Cube | `BoxCollider` | `GazeInteractable` |

Cada **`GazeInteractable`** referencia o mesmo **`GazePointer`** da `Main Camera`. Tempos de foco e `interactionEnabled` são controlados pelo **`TrainingFlowManager`** no objeto **`TrainingFlow`**.

---

## Luzes

- **`Directional Light`:** luz principal; intensidade e sombras moderadas para **iPhone** em sessões longas.
- **`Global Volume`:** efeitos globais URP; evitar cadeias pesadas em mobile.
- **Opcional:** `Point Light` ou `Spot Light` localizados **fora** de `TrainingMVP` se precisar de realce nos cubos; prefira **1** luz extra a muitas fontes.

---

## Relação com o projeto atual

- O código Unity vive em **`unity-app/VR/`**. A pasta **`unity-app/Assets`** no repositório é um **link simbólico** para `unity-app/VR/Assets` (útil para documentação e scripts que referem `unity-app/Assets/...`).
- Scripts: `unity-app/VR/Assets/Scripts/` (`GazePointer`, `GazeInteractable`, `TrainingFlowManager`, `FeedbackPanel`).
- Montagem base: menu **Tools → VR → Setup Mobile VR Scene** (`Assets/Editor/SetupVRSceneEditor.cs`) — cria `Environment`, `Managers`, `UI` / `WorldCanvas_Feedback`, `Interactables`, etc.
- Para alinhar **100%** com a árvore acima, pode **parentar** a `Main Camera` a um novo empty **`CameraRig_Cardboard`** sem alterar a lógica dos scripts, desde que a tag `MainCamera` e o `GazePointer` permaneçam na câmera.

---

## Checklist rápido

- [ ] Uma **Main Camera** com tag `MainCamera` e **GazePointer**.
- [ ] **Cardboard XR Plugin** ativo em **XR Plug-in Management** para iOS (e câmera a ser conduzida pelo XR em *build*).
- [ ] Quatro alvos com **Collider** + **GazeInteractable** e referência ao **GazePointer**.
- [ ] **TrainingFlowManager** com referências ao painel, aos três cubos e ao **FeedbackPanel**.
- [ ] **LayerMask** do `GazePointer` a incluir as layers dos alvos (por defeito *Everything* está OK).
- [ ] Iluminação e Volume **leves** para telemóvel.
