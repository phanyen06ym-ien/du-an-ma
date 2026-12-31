"""Run in Blender background mode on Construction79-Fog.blend from an empty output directory."""
from pathlib import Path

import bpy
from mathutils import Matrix


def write_palette(materials, name, emission):
    """Encode height vertically and the 32 available material slots horizontally."""
    image = bpy.data.images.new(name, width=256, height=128, alpha=False)
    pixels = []
    for row in range(128):
        height = 15 * (row + 0.5) / 128 - 9 - 0.5
        t = max(0, min(1, (-height - 0.75) / 2.7))
        fog = t * t * (3 - 2 * t)
        for x in range(256):
            color = materials[min(x // 8, len(materials) - 1)].diffuse_color
            for component, mist in zip(color[:3], (0.62, 0.76, 0.98)):
                value = mist * fog if emission else component * (1 - fog)
                pixels.append(1.055 * value ** (1 / 2.4) - 0.055 if value > 0.0031308 else 12.92 * value)
            pixels.append(1.0)
    image.pixels = pixels
    image.file_format = "PNG"
    image.filepath_raw = str(Path.cwd() / (name + ".png"))
    image.save()


def export():
    if not bpy.app.background:
        raise RuntimeError("Use blender -b to keep the editable source scene intact.")
    Path("Backdrop79.png").write_bytes(bpy.data.images["Backdrop79.png"].packed_file.data)
    bpy.ops.object.select_all(action="DESELECT")
    # Skip the camera, background and preview-only mist cards.
    parts = [o for o in bpy.context.scene.objects if o.type == "MESH"
             and o.users_collection[0].name[:2] in ("01", "02", "03", "04", "05", "06")]
    for part in parts:
        part.select_set(True)
    bpy.context.view_layer.objects.active = parts[0]
    bpy.ops.object.convert(target="MESH")
    bpy.ops.object.join()
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    arena = bpy.context.object
    mesh = arena.data
    mesh.name = arena.name = "ConstructionArena"
    # Face the gameplay camera and place the origin at the M1 collider centre.
    mesh.transform(Matrix.Diagonal((-1, -1, 1, 1)))
    for vertex in mesh.vertices:
        vertex.co.z += 0.5
    while mesh.uv_layers:
        mesh.uv_layers.remove(mesh.uv_layers[0])
    uv = mesh.uv_layers.new(name="Palette")
    if len(mesh.materials) > 32:
        raise ValueError("The arena palette supports at most 32 material slots.")
    for face in mesh.polygons:
        for index in face.loop_indices:
            z = mesh.vertices[mesh.loops[index].vertex_index].co.z
            uv.data[index].uv = ((face.material_index + 0.5) / 32, (z + 9) / 15)
    write_palette(mesh.materials, "Palette79", False)
    write_palette(mesh.materials, "Mist79", True)
    mesh.materials.clear()
    bpy.ops.export_scene.fbx(
        filepath=str(Path.cwd() / "ConstructionArena.fbx"), use_selection=True,
        object_types={"MESH"}, axis_forward="-Z", axis_up="Y",
        apply_scale_options="FBX_SCALE_UNITS", bake_space_transform=True, bake_anim=False)


if __name__ == "__main__":
    export()
