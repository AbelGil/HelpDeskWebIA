---
name: sdd-implement
description: Implementa la siguiente tarea pendiente de un tasks.md respetando estrictamente docs/rules.md, preguntando una cosa a la vez cuando algo no esté claro, y actualizando la memoria al terminar. Úsala cuando el usuario pida implementar, continuar o hacer la siguiente tarea.
---

# sdd-implement: una tarea a la vez

## Paso 1 · Cargar contexto
1. Lee `docs/rules.md` completo.
2. Lee `docs/memory.md` completo. De ahí sale el spec activo y la siguiente tarea.
3. Lee el `spec.md` y el `tasks.md` del spec activo.
4. Si el usuario nombró una tarea (ej. "haz T-004"), usa esa. Si no, la primera pendiente cuyas dependencias estén completas.
5. Lee los archivos existentes que la tarea va a tocar.

## Paso 2 · Verificar antes de escribir código
Comprueba que puedes hacer la tarea **solo** con lo permitido en `rules.md`:
- ¿Necesitas una dependencia, API, patrón o convención que no aparece? → **Detente y pregunta.**
- ¿La descripción de la tarea o un criterio es ambiguo? → **Pregunta.**
- ¿El código existente contradice `rules.md`? → Avisa y pregunta si corregirlo o dejarlo.

Haz **una pregunta por mensaje**, espera la respuesta y regístrala en `docs/memory.md` → "Decisiones" antes de la siguiente. Nunca supongas una respuesta para poder seguir.

## Paso 3 · Implementar
- Marca la tarea como `[~] en curso` en `tasks.md`.
- Toca solo los archivos listados en la tarea. Si necesitas otro, explica por qué antes de crearlo.
- Aplica las convenciones de nombres de `rules.md` a cada variable, función, clase, archivo, tabla y columna.
- Escribe los tests de los criterios de aceptación que cubre la tarea.
- No añadas funcionalidad que no pida la tarea, aunque parezca útil. Anótala en "Pendientes" de `memory.md`.

## Paso 4 · Verificar
- Ejecuta los comandos de compilación, tests y formato de la sección "Comandos" de `rules.md`.
- Repasa la sección "Definición de hecho" de `rules.md`, la sección "Principios obligatorios" y los criterios "Hecho cuando" de la tarea.
- Revisa cada nombre nuevo contra la tabla de convenciones.
- Si algo falla y no lo puedes arreglar dentro de las reglas, detente y explica qué pasa.

## Paso 5 · Cerrar la tarea
1. En `tasks.md`: marca la tarea `[x] hecha` y tacha sus criterios.
2. En `docs/memory.md`:
   - "Estado actual": última tarea completada y la siguiente.
   - "Specs": actualiza el contador de tareas.
   - "Aprendizajes": añade lo que valga la pena recordar (solo si hay algo).
3. Si era la primera tarea del spec, cambia su estado a `en curso` en `spec.md` y en `docs/roadmap.md`. Si era la última, cámbialo a `terminado` en ambos.
4. Resume al usuario en 3-5 líneas qué cambió y cuál es la siguiente tarea. **No empieces la siguiente** hasta que lo pida.
