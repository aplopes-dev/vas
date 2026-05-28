"""
generate_room.py — Sala simples para VR mobile (Blender 3.x / 4.x)
Unidades: metros (ajusta a cena para métrico ao correr o script).
"""

import bpy
from math import radians
# --- Dimensões da sala (metros) ---
ROOM_WIDTH = 8.0       # eixo X
ROOM_DEPTH = 6.0       # eixo Y (frente = +Y, fundo = -Y)
WALL_HEIGHT = 3.0
WALL_THICKNESS = 0.06
FLOOR_THICKNESS = 0.04

# Painel frontal (área tipo “ecrã” / instruções)
PANEL_WIDTH = 2.4
PANEL_HEIGHT = 1.5
PANEL_THICKNESS = 0.05
# Distância do painel à face interior da parede da frente (sala aberta em +Y)
PANEL_OFFSET_Y = ROOM_DEPTH / 2 - 0.02

# Pedestais (cilindros)
PEDESTAL_RADIUS = 0.18
PEDESTAL_HEIGHT = 0.75
PEDESTAL_POSITIONS = (
    (1.85, ROOM_DEPTH / 2 - 1.2, PEDESTAL_HEIGHT / 2),
    (-1.85, ROOM_DEPTH / 2 - 1.2, PEDESTAL_HEIGHT / 2),
    (0.0, ROOM_DEPTH / 2 - 0.6, PEDESTAL_HEIGHT / 2),
)

COLLECTION_NAME = "VR_Room"
ROOT_EMPTY_NAME = "VR_Room_Root"


def _ensure_metric_scene():
    us = bpy.context.scene.unit_settings
    us.system = "METRIC"
    us.scale_length = 1.0
    us.length_unit = "METERS"


def _ensure_collection(name: str) -> bpy.types.Collection:
    if name in bpy.data.collections:
        return bpy.data.collections[name]
    col = bpy.data.collections.new(name)
    bpy.context.scene.collection.children.link(col)
    return col


def _link_to_collection(obj: bpy.types.Object, col: bpy.types.Collection):
    for c in obj.users_collection:
        c.objects.unlink(obj)
    col.objects.link(obj)


def _make_material(name: str, color: tuple, roughness: float = 0.85) -> bpy.types.Material:
    if name in bpy.data.materials:
        mat = bpy.data.materials[name]
    else:
        mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    nt = mat.node_tree
    bsdf = nt.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = (*color[:3], 1.0)
        if "Roughness" in bsdf.inputs:
            bsdf.inputs["Roughness"].default_value = roughness
    return mat


def _new_mesh_object(name: str, col: bpy.types.Collection) -> bpy.types.Object:
    mesh = bpy.data.meshes.new(f"{name}_Mesh")
    obj = bpy.data.objects.new(name, mesh)
    _link_to_collection(obj, col)
    return obj


def _build_box_mesh(mesh: bpy.types.Mesh, sx: float, sy: float, sz: float, mat: bpy.types.Material):
    """Cubo centrado na origem com arestas sx, sy, sz (metros)."""
    import bmesh

    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=1.0)
    # Cubo bmesh size=1 → vértices em ±1 (aresta 2); escala para as dimensões finais
    bmesh.ops.scale(bm, verts=bm.verts, vec=(sx / 2, sy / 2, sz / 2))
    bm.to_mesh(mesh)
    bm.free()
    mesh.materials.append(mat)


def _cylinder_mesh(mesh: bpy.types.Mesh, radius: float, depth: float, mat: bpy.types.Material):
    import bmesh

    bm = bmesh.new()
    bmesh.ops.create_cone(
        bm,
        cap_ends=True,
        cap_tris=False,
        segments=24,
        radius1=radius,
        radius2=radius,
        depth=depth,
    )
    bm.to_mesh(mesh)
    bm.free()
    mesh.materials.append(mat)


def clear_room_objects():
    """Remove coleção e objetos gerados por este script (inclui VR_Room_Root)."""
    col = bpy.data.collections.get(COLLECTION_NAME)
    if not col:
        return
    for obj in list(col.objects):
        bpy.data.objects.remove(obj, do_unlink=True)
    for scene in bpy.data.scenes:
        for child in list(scene.collection.children):
            if child == col:
                scene.collection.children.unlink(col)
                break
    bpy.data.collections.remove(col)


def generate_room(clear_existing: bool = True):
    _ensure_metric_scene()
    if clear_existing:
        clear_room_objects()

    col = _ensure_collection(COLLECTION_NAME)

    m_floor = _make_material("VR_Mat_Floor", (0.32, 0.34, 0.36), 0.9)
    m_wall = _make_material("VR_Mat_Wall", (0.78, 0.80, 0.82), 0.75)
    m_panel = _make_material("VR_Mat_Panel", (0.22, 0.38, 0.62), 0.55)
    m_ped = _make_material("VR_Mat_Pedestal", (0.45, 0.42, 0.40), 0.65)

    # --- Piso ---
    floor = _new_mesh_object("Room_Floor", col)
    _build_box_mesh(
        floor.data,
        ROOM_WIDTH,
        ROOM_DEPTH,
        FLOOR_THICKNESS,
        m_floor,
    )
    floor.location = (0.0, 0.0, -FLOOR_THICKNESS / 2)

    # --- Três paredes: esquerda, direita, fundo (frente +Y aberta) ---
    hz = WALL_HEIGHT / 2

    wall_l = _new_mesh_object("Room_Wall_Left", col)
    _build_box_mesh(
        wall_l.data,
        WALL_THICKNESS,
        ROOM_DEPTH,
        WALL_HEIGHT,
        m_wall,
    )
    wall_l.location = (-ROOM_WIDTH / 2 + WALL_THICKNESS / 2, 0.0, hz)

    wall_r = _new_mesh_object("Room_Wall_Right", col)
    _build_box_mesh(
        wall_r.data,
        WALL_THICKNESS,
        ROOM_DEPTH,
        WALL_HEIGHT,
        m_wall,
    )
    wall_r.location = (ROOM_WIDTH / 2 - WALL_THICKNESS / 2, 0.0, hz)

    wall_b = _new_mesh_object("Room_Wall_Back", col)
    _build_box_mesh(
        wall_b.data,
        ROOM_WIDTH - 2 * WALL_THICKNESS,
        WALL_THICKNESS,
        WALL_HEIGHT,
        m_wall,
    )
    wall_b.location = (0.0, -ROOM_DEPTH / 2 + WALL_THICKNESS / 2, hz)

    # --- Painel frontal (superfície vertical centrada na abertura +Y) ---
    panel = _new_mesh_object("Room_Panel_Front", col)
    _build_box_mesh(
        panel.data,
        PANEL_WIDTH,
        PANEL_THICKNESS,
        PANEL_HEIGHT,
        m_panel,
    )
    panel.location = (0.0, PANEL_OFFSET_Y - PANEL_THICKNESS / 2, PANEL_HEIGHT / 2)

    # --- Pedestais ---
    for i, pos in enumerate(PEDESTAL_POSITIONS, start=1):
        ped = _new_mesh_object(f"Room_Pedestal_{i:02d}", col)
        _cylinder_mesh(ped.data, PEDESTAL_RADIUS, PEDESTAL_HEIGHT, m_ped)
        ped.location = pos

    # --- Luzes simples ---
    sun_data = bpy.data.lights.new("VR_Light_Sun_Data", type="SUN")
    sun_data.energy = 2.5
    sun_obj = bpy.data.objects.new("Light_Sun", sun_data)
    sun_obj.location = (3.5, -2.0, 4.5)
    sun_obj.rotation_euler = (radians(50), radians(20), radians(10))
    _link_to_collection(sun_obj, col)

    fill_data = bpy.data.lights.new("VR_Light_Fill_Data", type="AREA")
    fill_data.energy = 150.0
    fill_data.shape = "RECTANGLE"
    fill_data.size = 2.5
    fill_data.size_y = 2.5
    fill_obj = bpy.data.objects.new("Light_Fill_Ceiling", fill_data)
    fill_obj.location = (0.0, 0.0, WALL_HEIGHT - 0.15)
    fill_obj.rotation_euler = (radians(180), 0.0, 0.0)
    _link_to_collection(fill_obj, col)

    # --- Empty raiz (organização / export) ---
    root = bpy.data.objects.new(ROOT_EMPTY_NAME, None)
    root.empty_display_type = "CUBE"
    root.empty_display_size = 0.25
    _link_to_collection(root, col)
    root.location = (0.0, 0.0, 0.0)

    for obj in col.objects:
        if obj != root and obj.parent is None:
            obj.parent = root

    bpy.context.view_layer.update()
    return root


if __name__ == "__main__":
    generate_room(clear_existing=True)


# -----------------------------------------------------------------------------
# Instruções de uso (Português)
# -----------------------------------------------------------------------------
#
# 1) Abrir o Blender (recomendado 3.6+ ou 4.x).
#
# 2) Uso pelo editor de texto interno:
#    - Menu superior: "Scripting" (ou dividir uma área em Editor Type > Text Editor).
#    - Text > Open e escolher: blender-assets/scripts/generate_room.py
#    - Clicar em "Run Script" (ícone de play).
#    A cena passa a ter a coleção "VR_Room" com piso, 3 paredes, painel frontal,
#    3 pedestais, duas luzes e um empty "VR_Room_Root" como pai dos objetos.
#
# 3) Uso em linha de comando (sem interface):
#    blender --background --python /caminho/completo/para/generate_room.py
#    Nota: o ficheiro deve ser passado com caminho absoluto ou a partir do
#    diretório de trabalho atual.
#
# 4) O script remove objetos da coleção "VR_Room" anterior (se existir) antes
#    de gerar de novo, para evitar duplicados. Materiais com prefixo "VR_Mat_*"
#    são reutilizados se já existirem.
#
# 5) Unidades: o script define a cena para sistema métrico (metros). Todas as
#    medidas nas constantes no topo do ficheiro estão em metros — ajuste
#    ROOM_WIDTH, ROOM_DEPTH, WALL_HEIGHT, PANEL_* e PEDESTAL_* conforme o
#    layout desejado no motor de jogo (ex.: Unity).
#
# 6) Exportação para o motor VR:
#    - Selecionar o empty "VR_Room_Root" (ou toda a coleção "VR_Room") e
#      exportar FBX/glTF (File > Export). Em Unity, importe para a pasta de
#      modelos e mantenha escala 1 = 1 metro.
#
# 7) Conforto VR: mantenha paredes simples (poucos vértices), texturas leves e
#    poucas luzes em runtime; no Blender pode refinar materiais e UVs depois.
#
# -----------------------------------------------------------------------------
