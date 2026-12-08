
import struct
from pathlib import Path
from PIL import Image, ImageDraw

# Ubicacion de las capturas generadas por C#
CARPETA_CAPTURAS = (
    Path(__file__).resolve().parent
    / "bin"
    / "Debug"
    / "net9.0"
    / "Capturas"
)

CARPETA_SECUENCIAL = CARPETA_CAPTURAS / "Secuencial"
CARPETA_PARALELA = CARPETA_CAPTURAS / "Paralela"

ARCHIVO_SALIDA = (
    Path(__file__).resolve().parent
    / "epidemia_comparativa.gif"
)

# Colores de los estados de la poblacion
COLORES = [
    (220, 220, 220),  # Susceptible
    (230, 50, 50),    # Infectado
    (60, 170, 90),    # Recuperado
    (35, 35, 35)      # Fallecido
]

ANCHO_IMAGEN = 400
ALTO_IMAGEN = 400


def leer_captura(ruta):
    with open(ruta, "rb") as archivo:
        encabezado = archivo.read(12)

        filas, columnas, dia = struct.unpack(
            "<iii", encabezado
        )

        datos = archivo.read(filas * columnas)

    if len(datos) != filas * columnas:
        raise ValueError(
            f"Captura incompleta: {ruta.name}"
        )

    imagen = Image.frombytes(
        "P",
        (columnas, filas),
        datos
    )

    paleta = []

    for color in COLORES:
        paleta.extend(color)

    paleta.extend([0] * (768 - len(paleta)))
    imagen.putpalette(paleta)

    return imagen.convert("RGB"), dia, datos


def crear_frame(imagen_secuencial, imagen_paralela, dia):
    ancho = 900
    alto = 560

    lienzo = Image.new(
        "RGB",
        (ancho, alto),
        (245, 245, 245)
    )

    dibujo = ImageDraw.Draw(lienzo)

    dibujo.text(
        (350, 15),
        f"EVOLUCION DE LA EPIDEMIA - DIA {dia}",
        fill="black"
    )

    dibujo.text(
        (150, 50),
        "SIMULACION SECUENCIAL",
        fill="black"
    )

    dibujo.text(
        (590, 50),
        "SIMULACION PARALELA",
        fill="black"
    )

    imagen_secuencial = imagen_secuencial.resize(
        (ANCHO_IMAGEN, ALTO_IMAGEN),
        Image.Resampling.NEAREST
    )

    imagen_paralela = imagen_paralela.resize(
        (ANCHO_IMAGEN, ALTO_IMAGEN),
        Image.Resampling.NEAREST
    )

    lienzo.paste(imagen_secuencial, (30, 80))
    lienzo.paste(imagen_paralela, (470, 80))

    # Leyenda de los estados
    leyenda = [
        ("Susceptibles", COLORES[0]),
        ("Infectados", COLORES[1]),
        ("Recuperados", COLORES[2]),
        ("Fallecidos", COLORES[3])
    ]

    posiciones = [45, 265, 470, 680]

    for (nombre, color), x in zip(leyenda, posiciones):
        dibujo.rectangle(
            (x, 510, x + 20, 530),
            fill=color,
            outline="black"
        )

        dibujo.text(
            (x + 27, 513),
            nombre,
            fill="black"
        )

    return lienzo


def main():
    if not CARPETA_SECUENCIAL.exists():
        raise FileNotFoundError(
            f"No se encontro: {CARPETA_SECUENCIAL}"
        )

    if not CARPETA_PARALELA.exists():
        raise FileNotFoundError(
            f"No se encontro: {CARPETA_PARALELA}"
        )

    archivos_secuenciales = sorted(
        CARPETA_SECUENCIAL.glob("dia_*.bin")
    )

    archivos_paralelos = sorted(
        CARPETA_PARALELA.glob("dia_*.bin")
    )

    if not archivos_secuenciales:
        raise ValueError(
            "No se encontraron capturas secuenciales."
        )

    if len(archivos_secuenciales) != len(archivos_paralelos):
        raise ValueError(
            "La cantidad de capturas no coincide."
        )

    frames = []

    print("GENERANDO ANIMACION COMPARATIVA")
    print("--------------------------------")

    for archivo_seq, archivo_par in zip(
        archivos_secuenciales,
        archivos_paralelos
    ):
        imagen_seq, dia_seq, datos_seq = leer_captura(
            archivo_seq
        )

        imagen_par, dia_par, datos_par = leer_captura(
            archivo_par
        )

        if dia_seq != dia_par:
            raise ValueError(
                f"Los dias no coinciden: {archivo_seq.name}"
            )

        if imagen_seq.size != imagen_par.size:
            raise ValueError(
                f"Las dimensiones no coinciden en el dia {dia_seq}."
            )

        if datos_seq != datos_par:
            raise ValueError(
                f"Los resultados son diferentes en el dia {dia_seq}."
            )

        frame = crear_frame(
            imagen_seq,
            imagen_par,
            dia_seq
        )

        frames.append(frame)

        print(f"Dia {dia_seq}: capturas verificadas.")

    # Convertir los fotogramas al formato GIF
    frames_gif = [
        frame.convert(
            "P",
            palette=Image.Palette.ADAPTIVE,
            colors=256
        )
        for frame in frames
    ]

    frames_gif[0].save(
        ARCHIVO_SALIDA,
        save_all=True,
        append_images=frames_gif[1:],
        duration=300,
        loop=0,
        optimize=False
    )

    print("--------------------------------")
    print("ANIMACION GENERADA CORRECTAMENTE")
    print(f"Total de fotogramas: {len(frames)}")
    print(f"Archivo: {ARCHIVO_SALIDA}")


if __name__ == "__main__":
    main()
