---
name: sdd-plan
description: Convierte un spec (specs/NNN-nombre/spec.md) en una lista de tareas implementables (tasks.md), aclarando ambigüedades con el usuario una pregunta a la vez. Úsala cuando el usuario pida planificar, desglosar o generar tareas de un spec.
---

# sdd-plan: de spec a tareas

## Entrada
El spec que indique el usuario (ej. `specs/002-pedidos/spec.md`). Si no indica cuál, toma el más reciente con estado `borrador` y confirma con el usuario antes de seguir.

## Paso 1 · Cargar contexto
Lee, en este orden y completos:
1. `docs/rules.md`
2. `docs/memory.md`
3. Los specs de los que depende este (campo "Depende de") y sus `tasks.md`
4. El spec a planificar

## Paso 2 · Detectar dudas
Revisa el spec buscando:
- Requisitos ambiguos, contradictorios o sin criterio de aceptación.
- Entidades, campos o interfaces sin definir.
- Cualquier tecnología, librería o patrón que el spec necesite y **no esté permitido en `rules.md`**.
- Conflictos con decisiones ya registradas en `memory.md` o con specs previos.
- Casos límite obvios que el spec no cubra.

Antes de preguntar, comprueba si `memory.md` ya responde la duda. Si la responde, no preguntes.

## Paso 3 · Preguntar una por una
- Haz **una sola pregunta por mensaje** y espera la respuesta.
- Cuando sea posible, ofrece 2-4 opciones concretas y di cuál recomiendas y por qué.
- Después de cada respuesta, regístrala en `docs/memory.md` → sección "Decisiones", con fecha y `[spec NNN]`.
- Si la respuesta exige cambiar `rules.md` (ej. aprobar una librería), muestra el cambio exacto y pide confirmación explícita antes de editarlo.
- Si la respuesta cambia el alcance, actualiza `spec.md` y dilo.
- Sigue hasta que no queden dudas. Entonces avisa: "No quedan dudas, genero las tareas."

## Paso 4 · Generar `tasks.md`
Crea `specs/NNN-nombre/tasks.md` con este formato:

```markdown
# Tareas · Spec NNN: <nombre>

Generado: AAAA-MM-DD · Total: N tareas

## T-001 · <título en imperativo>
- Estado: [ ] pendiente
- Cubre: RF-1, CA-1
- Depende de: ninguna
- Archivos: `src/pedidos/pedido-service.ts` (crear), `src/pedidos/pedido-service.test.ts` (crear)
- Descripción: <qué hacer, en 2-4 frases, con nombres que sigan rules.md>
- Hecho cuando:
  - [ ] <criterio verificable>
  - [ ] Tests de CA-1 pasan
```

Reglas para las tareas:
- Cada tarea se completa en una sesión corta y deja el proyecto funcionando.
- Orden: modelo de datos → lógica → interfaces → integración.
- Todo RF y todo CA del spec aparece en el campo "Cubre" de al menos una tarea. Si alguno queda sin cubrir, crea la tarea que falta.
- Los nombres de archivos, funciones y tablas que propongas cumplen `rules.md`.
- No incluyas ninguna tecnología que no esté en `rules.md`.

## Paso 5 · Cerrar
1. Cambia el estado del spec a `planificado`, tanto en `spec.md` como en `docs/roadmap.md`.
2. Actualiza `docs/memory.md`: tabla "Specs" y "Estado actual" (siguiente tarea = T-001).
3. Muestra al usuario un resumen: número de tareas, la lista de títulos y cualquier riesgo detectado.
