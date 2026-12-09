using System.Numerics;

namespace LaboratorioSistemasVivos;

public static class Matematicas2D
{
    public static float[,] CrearIdentidad()
    {
        return new float[3, 3]
        {
            { 1f, 0f, 0f },
            { 0f, 1f, 0f },
            { 0f, 0f, 1f }
        };
    }

    public static float[,] CrearTraslacion(float tx, float ty)
    {
        return new float[3, 3]
        {
            { 1f, 0f, tx },
            { 0f, 1f, ty },
            { 0f, 0f, 1f }
        };
    }

    public static float[,] CrearEscalamiento(float sx, float sy)
    {
        return new float[3, 3]
        {
            { sx, 0f, 0f },
            { 0f, sy, 0f },
            { 0f, 0f, 1f }
        };
    }

    public static float[,] CrearRotacion(float anguloGrados)
    {
        float theta = anguloGrados * MathF.PI / 180f;
        float c = MathF.Cos(theta);
        float s = MathF.Sin(theta);

        return new float[3, 3]
        {
            { c, -s, 0f },
            { s,  c, 0f },
            { 0f, 0f, 1f }
        };
    }

    /// <summary>
    /// Producto matricial 3x3: C = A * B (convención de puntos columna).
    /// </summary>
    public static float[,] Multiplicar(float[,] a, float[,] b)
    {
        float[,] c = new float[3, 3];
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                for (int k = 0; k < 3; k++)
                    c[i, j] += a[i, k] * b[k, j];
        return c;
    }

    /// <summary>
    /// Construye la matriz de rotación alrededor de un pivote C = (cx, cy):
    /// M = T(cx, cy) * R(anguloGrados) * T(-cx, -cy)
    /// </summary>
    public static float[,] CrearRotacionConPivote(Vector2 pivote, float anguloGrados)
    {
        float[,] tIda = CrearTraslacion(-pivote.X, -pivote.Y);
        float[,] rot = CrearRotacion(anguloGrados);
        float[,] tVuelta = CrearTraslacion(pivote.X, pivote.Y);

        return Multiplicar(tVuelta, Multiplicar(rot, tIda));
    }

    public static Vector2 AplicarPunto(float[,] m, Vector2 p)
    {
        float x = m[0, 0] * p.X + m[0, 1] * p.Y + m[0, 2];
        float y = m[1, 0] * p.X + m[1, 1] * p.Y + m[1, 2];
        return new Vector2(x, y);
    }

    public static float CalcularFactorEnergia(float energiaFinal)
    {
        float n = Math.Clamp(energiaFinal / 100f, 0f, 1f);
        return 0.6f + 0.8f * n;
    }

    public static Vector2 MundoAPantalla(Vector2 puntoMundo, Vector2 origenPantalla, float escala)
    {
        return new Vector2(
            origenPantalla.X + puntoMundo.X * escala,
            origenPantalla.Y - puntoMundo.Y * escala
        );
    }
}
