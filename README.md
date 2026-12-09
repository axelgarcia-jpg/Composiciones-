# Práctica 4: Composición de matrices y pivotes

**Sesión:** C# y Raylib-cs · **Proyecto:** `LaboratorioSistemasVivos`

## Ejecución rápida
```bash
dotnet run
```

## Controles
- **`F4`**: Abrir / alternar modo de composición de matrices
- **`1`**: Seleccionar orden **TRS** ($M = T \cdot R \cdot S$)
- **`2`**: Seleccionar orden **RTS** ($M = R \cdot T \cdot S$)
- **`3`**: Seleccionar orden **TSR** ($M = T \cdot S \cdot R$)
- **`V`**: Alternar modo **Pivote** ($M = T(c_x, c_y) \cdot R(	heta) \cdot T(-c_x, -c_y)$ con $C = (2, 2)$ y $p = (3, 2)$)
- **`P`**: Pausar / reanudar animación del ángulo
- **`R`**: Reiniciar ángulo a `90°` y parámetros base
- **`J`**: Cargar escala (`energiaFinal`) y orientación (`direccion`) desde `mock_polinizadores.json`

---

## Bitácora de error documentado

### Registro de intento, error y corrección
- **Intento y efecto observado:** Se aplicó la matriz de rotación directamente sobre el punto $p = (3, 2)$ alrededor del pivote $C = (2, 2)$ sin trasladar primero al origen ($M = R(90^\circ)$ en lugar de $T(c_x, c_y) R(90^\circ) T(-c_x, -c_y)$). Como resultado, el punto giró alrededor de $(0, 0)$ aterrizando en $(-2, 3)$ en lugar de $(2, 3)$, desplazando también el propio pivote $C$ a $(-2, 2)$.
- **Corrección y relación con la fórmula:** Se implementó la composición completa $M = T(2, 2) \cdot R(90^\circ) \cdot T(-2, -2)$. Al restar $C$ primero ($p - C = (1, 0)$), el pivote coincide con el origen local durante la rotación $(1, 0) \mapsto (0, 1)$, y al sumar $C$ al final se devuelve al marco original en $(2, 3)$, manteniendo a $C = (2, 2)$ invariante.

---

## Evidencias (Capturas con parámetros visibles)
Guarda tus dos capturas dentro de la carpeta `capturas/` con los nombres `captura1.png` y `captura2.png`:

1. **Captura 1 (Comparación TRS / RTS / TSR con parámetros visibles):**
   ![Captura 1](capturas/captura1.png)

2. **Captura 2 (Rotación alrededor del pivote C=(2,2) con V):**
   ![Captura 2](capturas/captura2.png)
