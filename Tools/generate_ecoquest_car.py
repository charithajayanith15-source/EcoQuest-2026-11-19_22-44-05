from pathlib import Path
import math


class ObjBuilder:
    def __init__(self):
        self.vertices = []
        self.faces = []

    def mesh(self, vertices, faces, material, double_sided=False):
        base = len(self.vertices) + 1
        self.vertices.extend(vertices)
        for face in faces:
            self.faces.append((material, tuple(base + index for index in face)))
            if double_sided:
                self.faces.append((material, tuple(base + index for index in reversed(face))))

    def box(self, center, size, material):
        x, y, z = center
        sx, sy, sz = (dimension * 0.5 for dimension in size)
        vertices = [
            (x - sx, y - sy, z - sz), (x + sx, y - sy, z - sz),
            (x + sx, y + sy, z - sz), (x - sx, y + sy, z - sz),
            (x - sx, y - sy, z + sz), (x + sx, y - sy, z + sz),
            (x + sx, y + sy, z + sz), (x - sx, y + sy, z + sz),
        ]
        faces = [
            (0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4),
            (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7),
        ]
        self.mesh(vertices, faces, material)

    def quad(self, vertices, material, flip=False):
        face = (3, 2, 1, 0) if flip else (0, 1, 2, 3)
        self.mesh(vertices, [face], material)

    def loft_body(self):
        stations = [
            (-2.05, 0.56, 0.39, 0.65, 0.78),
            (-1.82, 0.78, 0.29, 0.84, 0.92),
            (-1.35, 0.91, 0.28, 0.93, 0.98),
            (0.95, 0.91, 0.28, 0.93, 0.95),
            (1.55, 0.83, 0.30, 0.78, 0.79),
            (2.04, 0.62, 0.40, 0.64, 0.68),
        ]
        vertices = []
        for z, width, bottom, shoulder, roof in stations:
            vertices.extend([
                (-width * 0.86, bottom, z), (width * 0.86, bottom, z),
                (width * 1.02, bottom + 0.14, z), (width, shoulder, z),
                (width * 0.83, roof, z), (-width * 0.83, roof, z),
                (-width, shoulder, z), (-width * 1.02, bottom + 0.14, z),
            ])

        faces = []
        for station in range(len(stations) - 1):
            start = station * 8
            next_start = (station + 1) * 8
            for point in range(8):
                next_point = (point + 1) % 8
                faces.append((start + point, start + next_point, next_start + next_point, next_start + point))
        faces.append(tuple(range(7, -1, -1)))
        faces.append(tuple((len(stations) - 1) * 8 + index for index in range(8)))
        self.mesh(vertices, faces, "CarPaint")

    def x_cylinder(self, center, radius, depth, material, sides=24):
        cx, cy, cz = center
        vertices = []
        for x in (-depth * 0.5, depth * 0.5):
            for side in range(sides):
                angle = 2.0 * 3.141592653589793 * side / sides
                vertices.append((cx + x, cy + radius * math.sin(angle), cz + radius * math.cos(angle)))
        faces = []
        for side in range(sides):
            nxt = (side + 1) % sides
            faces.append((side, sides + side, sides + nxt, nxt))
        faces.append(tuple(range(sides)))
        faces.append(tuple(range(sides * 2 - 1, sides - 1, -1)))
        self.mesh(vertices, faces, material)


def build_car():
    model = ObjBuilder()
    model.box((0, 0.31, 0), (1.58, 0.19, 3.36), "LowerTrim")
    model.loft_body()

    # Cabin, tinted windows and a gently raised roof.
    model.box((0, 1.43, -0.08), (1.13, 0.12, 1.26), "CarPaint")
    model.quad([(-0.64, 0.91, 0.78), (0.64, 0.91, 0.78), (0.49, 1.36, 0.27), (-0.49, 1.36, 0.27)], "Glass")
    model.quad([(-0.49, 1.36, -0.43), (0.49, 1.36, -0.43), (0.64, 0.91, -0.89), (-0.64, 0.91, -0.89)], "Glass")
    for side in (-1, 1):
        x = side * 0.735
        model.quad([
            (x, 0.94, 0.19), (x, 0.94, -0.24),
            (side * 0.59, 1.35, -0.35), (side * 0.59, 1.35, 0.23),
        ], "Glass", flip=side < 0)
        model.quad([
            (x, 0.94, -0.34), (x, 0.94, -0.78),
            (side * 0.62, 1.34, -0.57), (side * 0.59, 1.35, -0.42),
        ], "Glass", flip=side < 0)
        model.box((side * 0.76, 0.52, 0.05), (0.045, 0.065, 0.32), "CarPaint")
        model.box((side * 0.94, 1.02, 0.48), (0.17, 0.13, 0.22), "CarPaint")
        model.box((side * 0.91, 1.01, 0.48), (0.025, 0.075, 0.12), "MirrorGlass")
        model.box((side * 0.93, 0.75, -0.15), (0.035, 0.07, 0.24), "Chrome")

    # Four tires with metallic hubs.
    for side in (-1, 1):
        for z in (-1.24, 1.22):
            center = (side * 0.88, 0.38, z)
            model.x_cylinder(center, 0.37, 0.27, "Tire")
            model.x_cylinder((center[0] + side * 0.145, center[1], center[2]), 0.205, 0.025, "Rim")
            model.x_cylinder((center[0] + side * 0.163, center[1], center[2]), 0.07, 0.035, "Chrome")

    # Bumpers, grille, plate and distinctive lights.
    model.box((0, 0.43, 2.01), (1.45, 0.16, 0.12), "Bumper")
    model.box((0, 0.43, -2.01), (1.45, 0.16, 0.12), "Bumper")
    model.box((0, 0.66, 2.046), (0.66, 0.22, 0.035), "Grille")
    model.box((0, 0.66, 2.07), (0.13, 0.12, 0.025), "Chrome")
    model.box((0, 0.39, 2.075), (0.48, 0.11, 0.025), "Plate")
    model.box((0, 0.39, -2.075), (0.48, 0.11, 0.025), "Plate")
    for side in (-1, 1):
        model.box((side * 0.58, 0.69, 1.99), (0.31, 0.18, 0.075), "Headlight")
        model.box((side * 0.58, 0.68, -1.99), (0.27, 0.19, 0.07), "TailLight")
        model.box((side * 0.91, 0.48, -0.7), (0.035, 0.09, 0.28), "CarPaint")
    model.box((0.82, 0.3, -1.55), (0.12, 0.1, 0.28), "Chrome")

    return model


def main():
    output_dir = Path(__file__).resolve().parents[1] / "Assets" / "Resources"
    output_dir.mkdir(parents=True, exist_ok=True)
    model = build_car()

    mtl_path = output_dir / "EcoQuestCar.mtl"
    obj_path = output_dir / "EcoQuestCar.obj"
    materials = {
        "CarPaint": (0.72, 0.12, 0.09), "Glass": (0.11, 0.30, 0.39),
        "MirrorGlass": (0.25, 0.47, 0.55), "LowerTrim": (0.07, 0.08, 0.09),
        "Tire": (0.025, 0.03, 0.035), "Rim": (0.36, 0.40, 0.43),
        "Chrome": (0.70, 0.73, 0.72), "Bumper": (0.12, 0.13, 0.14),
        "Grille": (0.025, 0.035, 0.04), "Plate": (0.83, 0.86, 0.79),
        "Headlight": (1.0, 0.82, 0.42), "TailLight": (0.78, 0.035, 0.025),
    }
    with mtl_path.open("w", encoding="utf-8", newline="\n") as output:
        for name, color in materials.items():
            output.write(f"newmtl {name}\nKa {color[0] * 0.2:.4f} {color[1] * 0.2:.4f} {color[2] * 0.2:.4f}\n")
            output.write(f"Kd {color[0]:.4f} {color[1]:.4f} {color[2]:.4f}\nKs 0.24 0.24 0.24\nNs 64\nd 1.0\nillum 2\n\n")

    with obj_path.open("w", encoding="utf-8", newline="\n") as output:
        output.write("# EcoQuest stylized city hatchback; importable into Blender and Unity\n")
        output.write("mtllib EcoQuestCar.mtl\n")
        for x, y, z in model.vertices:
            output.write(f"v {x:.5f} {y:.5f} {z:.5f}\n")
        last_material = None
        for material, face in model.faces:
            if material != last_material:
                output.write(f"usemtl {material}\n")
                last_material = material
            output.write("f " + " ".join(str(index) for index in face) + "\n")

    print(f"Created {obj_path}")
    print(f"Created {mtl_path}")


if __name__ == "__main__":
    main()
