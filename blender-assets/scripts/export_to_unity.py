"""
export_to_unity.py — Exportar seleção para FBX (Unity)
Destino por defeito: <raiz do repositório>/unity-app/Assets/ImportedModels
(sinónimo de unity-app/VR/Assets/ImportedModels — ver link unity-app/Assets → VR/Assets)
"""

from __future__ import annotations

import re
import bpy
from pathlib import Path


# Pasta relativa à raiz do repositório (pasta que contém `blender-assets/` e `unity-app/`)
UNITY_IMPORT_REL = Path("unity-app") / "Assets" / "ImportedModels"


def _repo_root_from_script() -> Path:
    try:
        script_path = Path(__file__).resolve()
    except NameError:
        return Path.cwd()
    # .../blender-assets/scripts/export_to_unity.py → raiz = parents[2]
    return script_path.parents[2]


def _default_export_dir() -> Path:
    return _repo_root_from_script() / UNITY_IMPORT_REL


def safe_filename(name: str, max_len: int = 64) -> str:
    """Nome de ficheiro seguro para Unity (ASCII, sem caracteres de caminho)."""
    raw = name.strip()
    if not raw:
        raw = "ExportedModel"
    # Substitui tudo que não seja alfanumérico, ponto ou hífen
    s = re.sub(r"[^\w\.\-]", "_", raw, flags=re.ASCII)
    s = re.sub(r"_+", "_", s).strip("._")
    if not s:
        s = "ExportedModel"
    if len(s) > max_len:
        s = s[:max_len].rstrip("._")
    if not s.lower().endswith(".fbx"):
        s += ".fbx"
    return s


def _pick_basename_from_selection(selected: list[bpy.types.Object]) -> str:
    act = bpy.context.view_layer.objects.active
    if act and act in selected:
        return act.name
    return selected[0].name


def export_selected_to_unity(
    export_dir: Path | None = None,
    *,
    apply_transforms: bool = True,
) -> Path:
    """
    Exporta os objetos atualmente selecionados para um ficheiro FBX.

    :param export_dir: pasta de destino (por defeito unity-app/Assets/ImportedModels)
    :param apply_transforms: se True, duplica a seleção, aplica loc/rot/escala e exporta os duplicados
    :return: caminho absoluto do FBX escrito
    """
    selected = list(bpy.context.view_layer.objects.selected)
    if not selected:
        raise RuntimeError("Nenhum objeto selecionado. Selecione pelo menos um objeto na Viewport.")

    export_dir = Path(export_dir) if export_dir is not None else _default_export_dir()
    export_dir.mkdir(parents=True, exist_ok=True)

    base = safe_filename(_pick_basename_from_selection(selected))
    fpath = (export_dir / base).resolve()

    # Guardar seleção original
    original_selected = selected[:]
    original_active = bpy.context.view_layer.objects.active

    dupes: list[bpy.types.Object] = []

    try:
        if apply_transforms:
            bpy.ops.object.select_all(action="DESELECT")
            for o in original_selected:
                o.select_set(True)
            bpy.context.view_layer.objects.active = original_selected[0]
            bpy.ops.object.duplicate()
            dupes = list(bpy.context.view_layer.objects.selected)
            bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
            to_export = dupes
        else:
            to_export = original_selected

        bpy.ops.object.select_all(action="DESELECT")
        for o in to_export:
            o.select_set(True)
        bpy.context.view_layer.objects.active = to_export[0]

        bpy.ops.export_scene.fbx(
            filepath=str(fpath),
            check_existing=False,
            use_selection=True,
            apply_scale_options="FBX_SCALE_ALL",
            axis_forward="-Z",
            axis_up="Y",
            use_mesh_modifiers=True,
            mesh_smooth_type="OFF",
            bake_anim=False,
            path_mode="AUTO",
            embed_textures=False,
        )
    finally:
        if dupes:
            bpy.ops.object.select_all(action="DESELECT")
            for o in dupes:
                if o.name in bpy.data.objects:
                    o.select_set(True)
            if bpy.context.view_layer.objects.selected:
                bpy.ops.object.delete(use_global=False)

        bpy.ops.object.select_all(action="DESELECT")
        for o in original_selected:
            if o.name in bpy.data.objects:
                o.select_set(True)
        if original_active and original_active.name in bpy.data.objects:
            bpy.context.view_layer.objects.active = original_active

    print(f"[export_to_unity] Sucesso: exportado para {fpath}")
    return fpath


def main():
    try:
        export_selected_to_unity()
    except RuntimeError as e:
        print(f"[export_to_unity] Erro: {e}")


if __name__ == "__main__":
    main()


# -----------------------------------------------------------------------------
# Instruções de uso (Português)
# -----------------------------------------------------------------------------
#
# 1) Na Viewport, selecione os objetos (ou hierarquia) que pretende enviar para o Unity.
#
# 2) Text Editor > Open > blender-assets/scripts/export_to_unity.py > Run Script.
#    O FBX é gravado em:
#      <raiz do repo>/unity-app/Assets/ImportedModels/<NomeSeguro>.fbx
#    O nome do ficheiro baseia-se no objeto ativo (ou no primeiro selecionado), com
#    caracteres não seguros substituídos por sublinhados.
#
# 3) Transformações: por defeito o script duplica a seleção, aplica Location/Rotation/Scale
#    aos duplicados, exporta esses duplicados e apaga-os — os originais mantêm-se intactos.
#
# 4) Linha de comando (exemplo):
#      blender /caminho/projeto.blend --background --python export_to_unity.py
#    Abre o .blend indicado (com a seleção já gravada no ficheiro) antes de correr o script.
#
# 5) Se o seu projeto Unity estiver noutro caminho (ex.: unity-app/VR/Assets/ImportedModels),
#    chame no consola do Blender:
#      import bpy
#      from pathlib import Path
#      exec(open("/caminho/export_to_unity.py").read())
#      # ou importar o módulo e:
#      export_to_unity.export_selected_to_unity(Path("/caminho/absoluto/ImportedModels"))
#
# 6) No Unity: importe a pasta Assets/ImportedModels (ou a que configurou); eixos FBX
#    usam axis_forward='-Z' e axis_up='Y', habitualmente compatíveis com o importador Unity.
#
# -----------------------------------------------------------------------------
