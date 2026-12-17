# Vianca Liza Maldonado Mejia

**Matrícula:** 2025-3294

# Registro de calificaciones

## Descripción

Aplicación de Windows Forms para registrar las calificaciones de estudiantes. Calcula el promedio de tres notas, determina si cada estudiante aprobó o reprobó y mantiene un resumen de los resultados del curso.

## Datos de entrada

- **Matrícula:** identificador del estudiante; no puede estar vacío.
- **Nombre:** nombre del estudiante; no puede estar vacío ni contener números o símbolos.
- **Nota 1, Nota 2 y Nota 3:** valores numéricos entre 0 y 100.

## Proceso

El promedio individual se calcula con la fórmula:

`Promedio = (nota 1 + nota 2 + nota 3) / 3`

Se considera aprobado al estudiante con promedio igual o superior a 70. Si el promedio es menor de 70, se solicita confirmación antes de registrarlo. Al registrar a cada estudiante, se actualizan los contadores de aprobados y reprobados, la suma de promedios y el promedio mayor.

El promedio del curso se calcula dividiendo la suma de los promedios individuales entre la cantidad de estudiantes registrados.

## Datos de salida

El formulario muestra el promedio y el estado del estudiante actual. También presenta la cantidad de aprobados y reprobados, el promedio del curso y el promedio mayor. La opción **Resumen** presenta estos resultados en un mensaje informativo.

## Validaciones y mensajes

- `ErrorProvider` indica si la matrícula está vacía, el nombre está vacío o contiene números/símbolos, o si una nota no es numérica o está fuera del rango de 0 a 100.
- **Error:** avisa cuando hay campos inválidos.
- **Advertencia:** avisa si se solicita el resumen sin estudiantes y confirma el registro de promedios menores de 70.
- **Pregunta:** confirma antes de salir.
- **Información:** presenta el resumen del curso.

## Botones

- **Registrar:** valida los datos, calcula el promedio y actualiza los resultados. Se desactiva después de registrar.
- **Nuevo:** limpia los campos y habilita el registro de otro estudiante sin borrar los contadores del curso.
- **Resumen:** muestra los resultados acumulados; si no hay estudiantes, presenta una advertencia.
- **Salir:** pide confirmación antes de cerrar la aplicación.

## Caso de prueba

| Estudiante | Matrícula | Notas | Promedio | Estado |
|---|---|---|---:|---|
| Ana Gómez | 2026-001 | 90, 85, 95 | 90.00 | Aprobada |
| Luis Peña | 2026-002 | 60, 70, 65 | 65.00 | Reprobado |
| Carla Díaz | 2026-003 | 75, 80, 70 | 75.00 | Aprobada |

**Resultado esperado:** 2 aprobados, 1 reprobado, promedio del curso **76.67** y promedio mayor **90.00**.

## Capturas de pantalla

### Registro de estudiante aprobado

![Formulario con un estudiante aprobado registrado](Screenshot%202026-12-17%20174917.png)

### Confirmación para registrar un promedio menor de 70

![Mensaje de confirmación para registrar a un estudiante reprobado](Screenshot%202026-12-17%20180433.png)

### Resumen con los tres estudiantes del caso de prueba

![Tres estudiantes registrados con los resultados del curso](Screenshot%202026-12-17%20180839.png)

### Mensaje con el resumen del curso

![Ventana con el resumen final del curso](Screenshot%202026-12-17%20180914.png)




