# vr-ios-cardboard

App VR mobile para **iPhone** com **Unity 6** e **Google Cardboard**; assets no **Blender**.

> A pasta do repositório no disco pode chamar-se `vr` ou outro nome; a estrutura lógica do projeto é a seguinte.

## Estrutura do repositório

```text
vr-ios-cardboard/
├── blender-assets/
│   ├── scripts/
│   │   └── generate_training_room.py
│   ├── source/
│   ├── exports/
│   └── textures/
├── unity-app/
└── README.md
```

Outros ficheiros úteis (não listados na árvore mínima): `docs/`, scripts adicionais em `blender-assets/scripts/`, projeto Unity em `unity-app/VR/`, atalho `unity-app/Assets` → `VR/Assets`.

## Pastas

| Pasta | Uso |
|--------|-----|
| `blender-assets/` | Modelos e pipeline Blender (`scripts`, `source`, `exports`, `textures`) |
| `unity-app/VR/` | Projeto Unity 6 (abrir esta pasta no Hub) |
| `unity-app/Assets` | Atalho: link simbólico → `VR/Assets` |
| `docs/` | Documentação (`scene-layout.md`, `unity-hierarchy.md`, …) |

## iPhone + Cardboard (vista dividida)

Se no **iPhone** a app **não** mostrar os **dois olhos** (ecrã partido para o viewer):

1. No Unity, use **Tools → VR → Ensure Cardboard XR (iOS & Android)** (ou **Setup Mobile VR Scene**, que chama o mesmo passo). Isto regista o **Cardboard XR Plugin** no **XR Plug-in Management** para iOS/Android e ativa **Allow XR Rendering** nas câmaras URP.
2. Confirme **Edit → Project Settings → XR Plug-in Management → iOS** (e Android, se aplicável): **Cardboard XR Plugin** marcado.
3. Volte a **Build** e substitua o projeto **Xcode** em `build/` (ficheiros em `build/` são gerados pelo Unity; avisos de API deprecada em `iPhone_Sensors.mm`, `GfxPluginCardboard.m`, etc. vêm do motor/plugin — em geral só desaparecem com **atualização do Unity** ou do pacote Cardboard).
4. **Ícone 1024×1024**: em **Player Settings → iOS → Icon**, adicione o tamanho exigido pela App Store (o aviso do `Images.xcassets` resolve-se assim).
5. Fases de script Xcode “sem outputs”: pode marcar **“Based on dependency analysis”** desligado nessa fase ou definir ficheiros de saída — é cosmético para o build.

**Nota:** Não edite manualmente `build/Classes/*.mm` para corrigir deprecações: o próximo **Build** do Unity sobrescreve.

## Cenário Servir (NYC)

O GLB está em `Assets/StreamingAssets/Maas/new_york_city.glb`. O prefab `ServirNewYorkCity` em `Assets/Resources/` é gerado no Editor:

- **Automático:** ao abrir o projeto, se o prefab não existir (pode demorar 1–3 min).
- **Manual:** **Tools → VR → Setup Servir NYC City GLB…**
- **Linha de comando** (Unity fechado): `./tools/bake-servir-nyc.sh`

Depois de gerar o prefab, faça commit de `ServirNewYorkCity.prefab` e `.meta` em `Assets/Prefabs/` e `Assets/Resources/`.
