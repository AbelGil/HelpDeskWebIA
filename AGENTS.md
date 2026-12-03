# Instrucciones del proyecto

Este proyecto usa Spec Driven Development sin framework. Estas instrucciones son para cualquier agente: Claude Code, GitHub Copilot u otro.

## Al iniciar cualquier sesión de trabajo
1. Lee `docs/rules.md`. Contiene el stack permitido, las convenciones de nombres y las prohibiciones.
2. Lee `docs/memory.md`. Contiene el estado actual, las decisiones tomadas y los aprendizajes.
3. Si la tarea tiene que ver con specs, lee también `docs/roadmap.md`.

## Reglas no negociables
- **Lo que no esté permitido en `docs/rules.md` está prohibido.** Si necesitas una tecnología, librería, patrón o convención que no aparece ahí, detente y pregunta.
- **Haz las preguntas de una en una.** Espera la respuesta antes de hacer la siguiente.
- Toda decisión que el usuario tome en una respuesta se registra en `docs/memory.md`.
- Nunca modifiques `docs/rules.md` sin confirmación explícita del usuario.
- Implementa una sola tarea a la vez y no empieces la siguiente sin que el usuario lo pida.

## Flujo y skills (en `.claude/skills/`)
1. `sdd-spec`: divide el proyecto en specs numerados (`docs/roadmap.md`) y redacta cada `specs/NNN-nombre/spec.md`.
2. `sdd-plan`: convierte un `spec.md` en `specs/NNN-nombre/tasks.md`.
3. `sdd-implement`: implementa la siguiente tarea de `tasks.md` y actualiza la memoria.

Si tu entorno no carga skills automáticamente, lee el `SKILL.md` correspondiente y sigue sus pasos.
