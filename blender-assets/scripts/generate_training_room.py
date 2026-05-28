"""
generate_training_room.py — Sala de treino VR (iPhone / Unity)
Blender 3.x / 4.x · apenas bpy + bmesh (sem dependências externas).
"""

import bpy
import bmesh
from math import radians

# --- Dimensões (metros) ---
FLOOR_SIZE = 4.0
FLOOR_THICKNESS = 0.03
WALL_HEIGHT = 2.8
WALL_THICKNESS = 0.06
# Metade do piso: interior x,y ∈ [-HALF, HALF]
HALF = FLOOR_SIZE / 2

PANEL_WIDTH = 1.8
PANEL_HEIGHT = 1.1
PANEL_THICKNESS = 0.04

PEDESTAL_RADIUS = 0.12
PEDESTAL_HEIGHT = 0.5
# Alinhados à frente do utilizador (+Y), espaçados em X
PEDESTAL_X = (-1.05, 0.0, 1.05)
PEDESTAL_Y = 1.15

INTERACTABLE_SCALE = 0.14  # cubo ~14 cm; esfera/cilindro proporcionais

START_AREA_SIZE = 1.0
START_AREA_Y = -1.15

COLLECTION_NAME = "VR_Training_Room"


# --- Limpeza e cena ---


def clear_scene():
    """Remove todos os objetos da cena (malhas, luzes, câmaras, etc.)."""
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete(use_global=False)


def ensure_metric_scene():
    """Garante unidades métricas (metros)."""
    us = bpy.context.scene.unit_settings
    us.system = "METRIC"
    us.scale_length = 1.0
    us.length_unit = "METERS"


def get_or_create_collection(name: str) -> bpy.types.Collection:
    if name in bpy.data.collections:
        return bpy.data.collections[name]
    col = bpy.data.collections.new(name)
    bpy.context.scene.collection.children.link(col)
    return col


def link_object(obj: bpy.types.Object, col: bpy.types.Collection):
    for c in obj.users_collection:
        c.objects.unlink(obj)
    col.objects.link(obj)


# --- Materiais ---


def make_material(name: str, rgb: tuple, roughness: float = 0.8) -> bpy.types.Material:
    if name in bpy.data.materials:
        mat = bpy.data.materials[name]
    else:
        mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = (*rgb[:3], 1.0)
        if "Roughness" in bsdf.inputs:
            bsdf.inputs["Roughness"].default_value = roughness
    return mat


def apply_mat(mesh: bpy.types.Mesh, mat: bpy.types.Material):
    if mat.name not in [m.name for m in mesh.materials]:
        mesh.materials.append(mat)


# --- Geometria (malhas novas) ---


def new_mesh_object(name: str, col: bpy.types.Collection) -> bpy.types.Object:
    mesh = bpy.data.meshes.new(f"{name}_Mesh")
    obj = bpy.data.objects.new(name, mesh)
    link_object(obj, col)
    return obj


def build_box(mesh: bpy.types.Mesh, sx: float, sy: float, sz: float, mat: bpy.types.Material):
    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=1.0)
    bmesh.ops.scale(bm, verts=bm.verts, vec=(sx / 2, sy / 2, sz / 2))
    bm.to_mesh(mesh)
    bm.free()
    apply_mat(mesh, mat)


def build_cylinder(mesh: bpy.types.Mesh, radius: float, depth: float, mat: bpy.types.Material):
    """Cilindro ao longo de Z (create_cone com r1=r2 — compatível com Blender sem create_cylinder)."""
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
    apply_mat(mesh, mat)


def build_sphere(mesh: bpy.types.Mesh, radius: float, mat: bpy.types.Material):
    bm = bmesh.new()
    bmesh.ops.create_icosphere(bm, subdivisions=2, radius=radius)
    bm.to_mesh(mesh)
    bm.free()
    apply_mat(mesh, mat)


def build_plane(mesh: bpy.types.Mesh, size_x: float, size_y: float, mat: bpy.types.Material):
    """Plano no XY (normal +Z), tamanho size_x x size_y — quad manual (API create_grid varia por versão)."""
    hx, hy = size_x / 2, size_y / 2
    bm = bmesh.new()
    v0 = bm.verts.new((-hx, -hy, 0.0))
    v1 = bm.verts.new((hx, -hy, 0.0))
    v2 = bm.verts.new((hx, hy, 0.0))
    v3 = bm.verts.new((-hx, hy, 0.0))
    bm.faces.new((v0, v1, v2, v3))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(mesh)
    bm.free()
    apply_mat(mesh, mat)


# --- Objetos da sala ---


def create_floor(col: bpy.types.Collection, mat: bpy.types.Material):
    obj = new_mesh_object("Room_Floor", col)
    build_box(obj.data, FLOOR_SIZE, FLOOR_SIZE, FLOOR_THICKNESS, mat)
    obj.location = (0.0, 0.0, -FLOOR_THICKNESS / 2)


def create_walls(col: bpy.types.Collection, mat: bpy.types.Material):
    hz = WALL_HEIGHT / 2
    inner = HALF

    # Fundo: y = -inner (face interior); centro do volume da parede
    back = new_mesh_object("Room_Wall_Back", col)
    build_box(back.data, FLOOR_SIZE + 2 * WALL_THICKNESS, WALL_THICKNESS, WALL_HEIGHT, mat)
    back.location = (0.0, -inner - WALL_THICKNESS / 2, hz)

    left = new_mesh_object("Room_Wall_Left", col)
    build_box(left.data, WALL_THICKNESS, FLOOR_SIZE, WALL_HEIGHT, mat)
    left.location = (-inner - WALL_THICKNESS / 2, 0.0, hz)

    right = new_mesh_object("Room_Wall_Right", col)
    build_box(right.data, WALL_THICKNESS, FLOOR_SIZE, WALL_HEIGHT, mat)
    right.location = (inner + WALL_THICKNESS / 2, 0.0, hz)


def create_panel(col: bpy.types.Collection, mat: bpy.types.Material):
    """Painel no centro da parede de fundo (interior), virado para +Y."""
    obj = new_mesh_object("Panel_Instructions", col)
    build_box(obj.data, PANEL_WIDTH, PANEL_THICKNESS, PANEL_HEIGHT, mat)
    # Face interior do fundo em y = -inner; painel ligeiramente para dentro da sala
    offset = 0.02
    obj.location = (
        0.0,
        -HALF + offset + PANEL_THICKNESS / 2,
        PANEL_HEIGHT / 2,
    )
    obj.rotation_euler = (0.0, 0.0, 0.0)


def create_pedestals(col: bpy.types.Collection, mat_ped: bpy.types.Material):
    objs = []
    for i, x in enumerate(PEDESTAL_X, start=1):
        name = f"Pedestal_{i:02d}"
        obj = new_mesh_object(name, col)
        build_cylinder(obj.data, PEDESTAL_RADIUS, PEDESTAL_HEIGHT, mat_ped)
        zc = PEDESTAL_HEIGHT / 2
        obj.location = (x, PEDESTAL_Y, zc)
        objs.append((obj, zc))
    return objs


def create_interactables(col: bpy.types.Collection, mats: dict, pedestal_infos: list):
    """Cubo, esfera e cilindro sobre cada pedestal (mesma ordem X)."""
    shapes = (
        ("Interactable_Cube", "cube", mats["cube"]),
        ("Interactable_Sphere", "sphere", mats["sphere"]),
        ("Interactable_Cylinder", "cylinder", mats["cylinder"]),
    )
    for (ped, zc), (name, kind, mat) in zip(pedestal_infos, shapes):
        px, py, _ = ped.location
        top_z = zc + PEDESTAL_HEIGHT / 2
        obj = new_mesh_object(name, col)
        if kind == "cube":
            s = INTERACTABLE_SCALE
            build_box(obj.data, s, s, s, mat)
            obj.location = (px, py, top_z + s / 2)
        elif kind == "sphere":
            r = INTERACTABLE_SCALE * 0.55
            build_sphere(obj.data, r, mat)
            obj.location = (px, py, top_z + r)
        else:
            r = INTERACTABLE_SCALE * 0.45
            h = INTERACTABLE_SCALE * 1.1
            build_cylinder(obj.data, r, h, mat)
            obj.location = (px, py, top_z + h / 2)


def create_start_area(col: bpy.types.Collection, mat: bpy.types.Material):
    """Marcação no chão (plano fino logo acima do piso)."""
    obj = new_mesh_object("Start_Area", col)
    build_plane(obj.data, START_AREA_SIZE, START_AREA_SIZE, mat)
    obj.location = (0.0, START_AREA_Y, 0.002)
    # Plano já em XY; normal +Z aponta para cima


def create_ceiling_light(col: bpy.types.Collection):
    """Point light: URP mobile não suporta area light em realtime (só baked)."""
    light_data = bpy.data.lights.new("Light_Main_Data", type="POINT")
    light_data.energy = 180.0
    light_data.shadow_soft_size = 0.4
    obj = bpy.data.objects.new("Light_Main", light_data)
    link_object(obj, col)
    obj.location = (0.0, 0.0, WALL_HEIGHT - 0.35)


def create_reference_camera(col: bpy.types.Collection):
    """Referência visual apenas (Unity usa a câmara do jogo)."""
    cam_data = bpy.data.cameras.new("Camera_Reference_Data")
    cam_data.lens = 28.0
    obj = bpy.data.objects.new("Camera_Reference", cam_data)
    link_object(obj, col)
    # Utilizador aprox. na área de início, a olhar para os pedestais (+Y)
    obj.location = (0.0, START_AREA_Y, 1.62)
    obj.rotation_euler = (radians(72), 0.0, 0.0)


def generate_training_room():
    clear_scene()
    ensure_metric_scene()

    col = get_or_create_collection(COLLECTION_NAME)

    m_floor = make_material("TR_Mat_Floor", (0.35, 0.36, 0.38))
    m_wall = make_material("TR_Mat_Wall", (0.82, 0.84, 0.88))
    m_panel = make_material("TR_Mat_Panel", (0.2, 0.45, 0.65))
    m_ped = make_material("TR_Mat_Pedestal", (0.5, 0.48, 0.45))
    m_cube = make_material("TR_Mat_Cube", (0.85, 0.35, 0.25))
    m_sphere = make_material("TR_Mat_Sphere", (0.3, 0.65, 0.4))
    m_cyl = make_material("TR_Mat_Cylinder", (0.45, 0.4, 0.75))
    m_start = make_material("TR_Mat_Start", (0.25, 0.55, 0.35), roughness=0.6)

    create_floor(col, m_floor)
    create_walls(col, m_wall)
    create_panel(col, m_panel)

    pedestal_infos = create_pedestals(col, m_ped)

    mats_i = {"cube": m_cube, "sphere": m_sphere, "cylinder": m_cyl}
    create_interactables(col, mats_i, pedestal_infos)

    create_start_area(col, m_start)
    create_ceiling_light(col)
    create_reference_camera(col)

    bpy.context.view_layer.update()
    print("[generate_training_room] Cena criada com sucesso. Coleção:", COLLECTION_NAME)


if __name__ == "__main__":
    generate_training_room()


# -----------------------------------------------------------------------------
# Como executar (Blender)
# -----------------------------------------------------------------------------
#
# 1) Abrir o Blender → área "Scripting" (ou Text Editor).
# 2) Text → Open → escolher: blender-assets/scripts/generate_training_room.py
# 3) Clicar em "Run Script".
#
# A cena atual é limpa e volta a ser criada a coleção "VR_Training_Room" com:
# Room_Floor, paredes, painel, pedestais, interativos, Start_Area, Light_Main,
# Camera_Reference.
#
# Linha de comando:
#   blender --background --python /caminho/absoluto/generate_training_room.py
#
# Exportar para Unity (opcional, se ainda não tiver Environment na cena):
#   File → Export → FBX → unity-app/VR/Assets/ImportedModels/training_room.fbx
# Se a cena Unity já tiver Environment/Start_Area, o FBX no disco não é obrigatório.
# -----------------------------------------------------------------------------
