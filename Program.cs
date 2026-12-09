using System.Numerics;
using System.Text.Json;
using Raylib_cs;

namespace LaboratorioSistemasVivos;

internal static class Program
{
    private record DatosApi(ResultadoApi resultado, VisualApi visual);
    private record ResultadoApi(int[] ruta, float energiaFinal);
    private record VisualApi(float velocidad, DireccionApi direccion);
    private record DireccionApi(float x, float y);

    static void Main()
    {
        const int anchoVentana = 1180;
        const int altoVentana = 770;

        Raylib.InitWindow(anchoVentana, altoVentana, "Práctica 4 - Composición de Matrices y Pivotes (Raylib-cs)");
        Raylib.SetTargetFPS(60);

        Vector2 origenPantalla = new(360f, 430f);
        const float pxPorUnidad = 48f;

        // Geometría original que NUNCA se sobrescribe:
        // Vértice 0 = p(1, 0) de la guía, más dos vértices para formar un triángulo orientable
        Vector2[] geometriaOriginal =
        {
            new(1f, 0f),     // P0 (punto de referencia de la tabla)
            new(-0.5f, 0.5f),// P1
            new(-0.5f, -0.5f)// P2
        };

        // Geometría para el caso de pivote: C = (2, 2), p = (3, 2)
        Vector2 pivote = new(2f, 2f);
        Vector2 puntoPivoteOriginal = new(3f, 2f);

        // Parámetros base de la práctica
        Vector2 traslacion = new(4f, 1f);
        Vector2 escala = new(2f, 1f);
        float angulo = 90f;

        // Estado de control
        bool modoF4Activo = true;
        int orden = 1; // 1 = TRS, 2 = RTS, 3 = TSR
        bool modoPivote = false; // Alternado con tecla V
        bool animandoRotacion = false; // Alternado con P (inicia pausado en 90° exactos)

        string mensajeEstado = "F4 activo. 1: TRS | 2: RTS | 3: TSR | V: Pivote | P: Animar | R: 90° | J: JSON";

        while (!Raylib.WindowShouldClose())
        {
            float dt = Raylib.GetFrameTime();

            if (Raylib.IsKeyPressed(KeyboardKey.F4))
            {
                modoF4Activo = !modoF4Activo;
                mensajeEstado = modoF4Activo ? "Modo F4 ACTIVADO." : "Modo F4 en pausa visual.";
            }

            if (Raylib.IsKeyPressed(KeyboardKey.One))
            {
                orden = 1;
                modoPivote = false;
                mensajeEstado = "Orden 1 seleccionado: M = T * R * S (actúa S, luego R, luego T).";
            }

            if (Raylib.IsKeyPressed(KeyboardKey.Two))
            {
                orden = 2;
                modoPivote = false;
                mensajeEstado = "Orden 2 seleccionado: M = R * T * S (actúa S, luego T, luego R).";
            }

            if (Raylib.IsKeyPressed(KeyboardKey.Three))
            {
                orden = 3;
                modoPivote = false;
                mensajeEstado = "Orden 3 seleccionado: M = T * S * R (actúa R, luego S, luego T).";
            }

            if (Raylib.IsKeyPressed(KeyboardKey.V))
            {
                modoPivote = !modoPivote;
                mensajeEstado = modoPivote
                    ? "Modo PIVOTE activo: M = T(2,2) * R(angulo) * T(-2,-2) sobre p=(3,2)."
                    : "Regresando a comparación de composición (TRS / RTS / TSR).";
            }

            if (Raylib.IsKeyPressed(KeyboardKey.P))
            {
                animandoRotacion = !animandoRotacion;
                mensajeEstado = animandoRotacion ? "Rotación continua ACTIVADA." : $"Rotación PAUSADA en {angulo:F1}°.";
            }

            if (Raylib.IsKeyPressed(KeyboardKey.R))
            {
                traslacion = new Vector2(4f, 1f);
                escala = new Vector2(2f, 1f);
                angulo = 90f;
                animandoRotacion = false;
                mensajeEstado = "Reiniciado sin acumular deformaciones: S=(2,1), R=90°, T=(4,1).";
            }

            if (Raylib.IsKeyPressed(KeyboardKey.J))
            {
                if (File.Exists("mock_polinizadores.json"))
                {
                    string json = File.ReadAllText("mock_polinizadores.json");
                    var datos = JsonSerializer.Deserialize<DatosApi>(json);
                    if (datos is not null)
                    {
                        float factor = Matematicas2D.CalcularFactorEnergia(datos.resultado.energiaFinal);
                        escala = new Vector2(factor, factor);
                        angulo = MathF.Atan2(datos.visual.direccion.y, datos.visual.direccion.x) * 180f / MathF.PI;
                        animandoRotacion = false;
                        mensajeEstado = $"JSON cargado: escala=({factor:F2},{factor:F2}), angulo={angulo:F2}°";
                    }
                }
                else
                {
                    mensajeEstado = "No se encontró mock_polinizadores.json";
                }
            }

            // Actualizar ángulo si no está pausado (siempre recalculando desde geometriaOriginal)
            if (animandoRotacion && modoF4Activo)
            {
                angulo = (angulo + 60f * dt) % 360f;
            }

            // Matrices independientes
            float[,] T = Matematicas2D.CrearTraslacion(traslacion.X, traslacion.Y);
            float[,] R = Matematicas2D.CrearRotacion(angulo);
            float[,] S = Matematicas2D.CrearEscalamiento(escala.X, escala.Y);

            // Construcción de la matriz modelo según el modo y orden elegido
            float[,] modelo;
            string nombreComposicion;

            if (modoPivote)
            {
                modelo = Matematicas2D.CrearRotacionConPivote(pivote, angulo);
                nombreComposicion = "PIVOTE: T(2,2)*R*T(-2,-2)";
            }
            else if (orden == 1)
            {
                modelo = Matematicas2D.Multiplicar(T, Matematicas2D.Multiplicar(R, S));
                nombreComposicion = "1: TRS (M = T * R * S)";
            }
            else if (orden == 2)
            {
                modelo = Matematicas2D.Multiplicar(R, Matematicas2D.Multiplicar(T, S));
                nombreComposicion = "2: RTS (M = R * T * S)";
            }
            else
            {
                modelo = Matematicas2D.Multiplicar(T, Matematicas2D.Multiplicar(S, R));
                nombreComposicion = "3: TSR (M = T * S * R)";
            }

            // Transformar siempre desde geometriaOriginal (nunca sobre el frame anterior)
            Vector2[] transformados = new Vector2[geometriaOriginal.Length];
            for (int i = 0; i < geometriaOriginal.Length; i++)
            {
                transformados[i] = Matematicas2D.AplicarPunto(modelo, geometriaOriginal[i]);
            }

            Vector2 puntoPivoteTransformado = Matematicas2D.AplicarPunto(modelo, puntoPivoteOriginal);
            Vector2 pivoteComprobado = Matematicas2D.AplicarPunto(modelo, pivote);

            // Renderizado
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.RayWhite);

            DibujarCuadricula(origenPantalla, pxPorUnidad);

            if (!modoPivote)
            {
                // Dibujar figura original en azul
                DibujarPoligono(geometriaOriginal, origenPantalla, pxPorUnidad, Color.Blue, "p");

                // Dibujar figura transformada en rojo
                if (modoF4Activo)
                {
                    DibujarPoligono(transformados, origenPantalla, pxPorUnidad, Color.Red, "p'");
                }
            }
            else
            {
                // Dibujar caso de pivote: C=(2,2), p=(3,2) y p'=(2,3)
                Vector2 pC = Matematicas2D.MundoAPantalla(pivote, origenPantalla, pxPorUnidad);
                Vector2 pOrig = Matematicas2D.MundoAPantalla(puntoPivoteOriginal, origenPantalla, pxPorUnidad);
                Vector2 pTrans = Matematicas2D.MundoAPantalla(puntoPivoteTransformado, origenPantalla, pxPorUnidad);

                // Radios desde el pivote C
                Raylib.DrawLineEx(pC, pOrig, 2f, Color.Blue);
                Raylib.DrawLineEx(pC, pTrans, 2.5f, Color.Red);

                // Pivote fijo C
                Raylib.DrawCircleV(pC, 7f, Color.DarkGreen);
                Raylib.DrawText($"C({pivote.X:F0},{pivote.Y:F0})", (int)pC.X - 45, (int)pC.Y + 10, 16, Color.DarkGreen);

                // Punto original p
                Raylib.DrawCircleV(pOrig, 6f, Color.Blue);
                Raylib.DrawText($"p({puntoPivoteOriginal.X:F1},{puntoPivoteOriginal.Y:F1})", (int)pOrig.X + 8, (int)pOrig.Y - 18, 16, Color.Blue);

                // Punto rotado p'
                Raylib.DrawCircleV(pTrans, 6f, Color.Red);
                Raylib.DrawText($"p'({puntoPivoteTransformado.X:F2},{puntoPivoteTransformado.Y:F2})", (int)pTrans.X + 8, (int)pTrans.Y - 18, 16, Color.Red);
            }

            DibujarPanelHUD(
                nombreComposicion, modoPivote, modelo,
                traslacion, escala, angulo, animandoRotacion,
                geometriaOriginal[0], transformados[0],
                pivote, puntoPivoteOriginal, puntoPivoteTransformado, pivoteComprobado,
                mensajeEstado, anchoVentana, altoVentana);

            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }

    private static void DibujarCuadricula(Vector2 origen, float k)
    {
        for (int x = -6; x <= 6; x++)
        {
            Vector2 pArriba = Matematicas2D.MundoAPantalla(new Vector2(x, 6), origen, k);
            Vector2 pAbajo = Matematicas2D.MundoAPantalla(new Vector2(x, -4), origen, k);
            Color c = x == 0 ? Color.DarkGray : Color.LightGray;
            Raylib.DrawLineEx(pArriba, pAbajo, x == 0 ? 2f : 1f, c);
            Raylib.DrawText(x.ToString(), (int)pAbajo.X - 6, (int)pAbajo.Y + 8, 15, Color.DarkGray);
        }

        for (int y = -4; y <= 6; y++)
        {
            Vector2 pIzq = Matematicas2D.MundoAPantalla(new Vector2(-6, y), origen, k);
            Vector2 pDer = Matematicas2D.MundoAPantalla(new Vector2(6, y), origen, k);
            Color c = y == 0 ? Color.DarkGray : Color.LightGray;
            Raylib.DrawLineEx(pIzq, pDer, y == 0 ? 2f : 1f, c);
            Raylib.DrawText(y.ToString(), (int)pIzq.X - 24, (int)pIzq.Y - 7, 15, Color.DarkGray);
        }
    }

    private static void DibujarPoligono(Vector2[] vertices, Vector2 origen, float k, Color color, string etiqueta)
    {
        for (int i = 0; i < vertices.Length; i++)
        {
            Vector2 a = Matematicas2D.MundoAPantalla(vertices[i], origen, k);
            Vector2 b = Matematicas2D.MundoAPantalla(vertices[(i + 1) % vertices.Length], origen, k);
            Raylib.DrawLineEx(a, b, 2.5f, color);
            Raylib.DrawCircleV(a, i == 0 ? 6.5f : 4.5f, color);

            if (i == 0)
            {
                Raylib.DrawText($"{etiqueta}({vertices[0].X:F2},{vertices[0].Y:F2})", (int)a.X + 8, (int)a.Y - 20, 16, color);
            }
        }
    }

    private static void DibujarPanelHUD(
        string nombreComp, bool modoPivote, float[,] m,
        Vector2 t, Vector2 s, float angulo, bool animando,
        Vector2 pOrig, Vector2 pTrans,
        Vector2 pivote, Vector2 pPivOrig, Vector2 pPivTrans, Vector2 pivoteResultado,
        string mensaje, int ancho, int alto)
    {
        int panelX = 720;
        Raylib.DrawRectangle(panelX, 0, ancho - panelX, alto, new Color(243, 246, 249, 255));
        Raylib.DrawLine(panelX, 0, panelX, alto, Color.Gray);

        int x = panelX + 16;
        int y = 16;

        Raylib.DrawText(nombreComp, x, y, 17, Color.DarkBlue);
        y += 28;

        Raylib.DrawText("MATRIZ MODELO (3x3):", x, y, 15, Color.DarkGray);
        y += 22;
        for (int r = 0; r < 3; r++)
        {
            Raylib.DrawText($"[ {m[r, 0],6:F2}  {m[r, 1],6:F2}  {m[r, 2],6:F2} ]", x + 10, y, 16, Color.Black);
            y += 21;
        }

        y += 8;
        Raylib.DrawLine(x, y, ancho - 16, y, Color.LightGray);
        y += 8;

        Raylib.DrawText("PARAMETROS BASE", x, y, 16, Color.DarkBlue); y += 22;
        Raylib.DrawText($"Escala S     : ({s.X:F2}, {s.Y:F2})", x, y, 15, Color.Black); y += 20;
        Raylib.DrawText($"Rotacion R   : {angulo:F1} deg ({(animando ? "Animando" : "Pausado")})", x, y, 15, Color.Black); y += 20;
        Raylib.DrawText($"Traslacion T : ({t.X:F2}, {t.Y:F2}) u", x, y, 15, Color.Black); y += 26;

        Raylib.DrawLine(x, y, ancho - 16, y, Color.LightGray);
        y += 8;

        if (!modoPivote)
        {
            Raylib.DrawText("PUNTO DE PRUEBA p = (1, 0)", x, y, 16, Color.DarkBlue); y += 22;
            Raylib.DrawText($"Original  : ({pOrig.X:F2}, {pOrig.Y:F2})", x, y, 15, Color.Blue); y += 20;
            Raylib.DrawText($"Resultado : ({pTrans.X:F2}, {pTrans.Y:F2})", x, y, 16, Color.Red); y += 28;
        }
        else
        {
            Raylib.DrawText("CASO PIVOTE C = (2, 2)", x, y, 16, Color.DarkBlue); y += 22;
            Raylib.DrawText($"p original  : ({pPivOrig.X:F2}, {pPivOrig.Y:F2})", x, y, 15, Color.Blue); y += 20;
            Raylib.DrawText($"p rotado    : ({pPivTrans.X:F2}, {pPivTrans.Y:F2})", x, y, 16, Color.Red); y += 20;
            Raylib.DrawText($"M * C       : ({pivoteResultado.X:F2}, {pivoteResultado.Y:F2}) (Fijo)", x, y, 15, Color.DarkGreen); y += 24;
        }

        Raylib.DrawLine(x, y, ancho - 16, y, Color.LightGray);
        y += 8;

        Raylib.DrawText("CONTROLES", x, y, 16, Color.DarkBlue); y += 22;
        string[] controles =
        {
            "F4        : Alternar composicion",
            "1 / 2 / 3 : TRS / RTS / TSR",
            "V         : Alternar caso pivote C=(2,2)",
            "P         : Pausar / animar angulo",
            "R         : Reiniciar angulo a 90 deg",
            "J         : Cargar escala/dir desde JSON"
        };
        foreach (string c in controles)
        {
            Raylib.DrawText(c, x, y, 14, Color.DarkGray);
            y += 19;
        }

        y += 10;
        Raylib.DrawRectangle(x - 4, y, ancho - x - 12, 54, Color.White);
        Raylib.DrawRectangleLines(x - 4, y, ancho - x - 12, 54, Color.Gray);
        Raylib.DrawText(mensaje, x + 4, y + 10, 13, Color.DarkBlue);
    }
}
