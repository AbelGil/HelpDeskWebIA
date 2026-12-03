---
name: sdd-spec
description: Divide el proyecto en specs numerados (001, 002…) y redacta cada spec.md haciendo preguntas una a una. Úsala cuando el usuario quiera definir el proyecto, saber qué specs faltan, crear un spec nuevo o el roadmap.
---

# sdd-spec: generar specs numerados

Esta skill tiene dos modos. Si el usuario no indica cuál quiere, revisa `docs/roadmap.md`: si no existe o está vacío, usa el **Modo A**; si existe, pregúntale qué modo prefiere.

## Paso 0 · Cargar contexto (en ambos modos)
1. Lee `docs/rules.md`, `docs/memory.md` y `docs/roadmap.md` (si existe).
2. Lista las carpetas de `specs/`. Ignora `_plantilla`.
3. El **siguiente número** es el número `NNN` más alto que exista en `specs/` o en `docs/roadmap.md`, más 1, con tres dígitos (001, 002…). Nunca reutilices un número, aunque se haya borrado su spec.

## Modo A · Dividir el proyecto en specs (roadmap)

### A1 · Entender el proyecto
Si el usuario no ha descrito el proyecto, pídele en un solo mensaje una descripción libre: qué es, para quién y qué problema resuelve.

Después haz preguntas **de una en una** hasta entender:
- Los tipos de usuario y lo que hace cada uno.
- Las funcionalidades imprescindibles de la primera versión frente a las que pueden esperar.
- Las integraciones externas (pagos, correo, APIs).
- Las restricciones que todavía no aparecen en `rules.md`.

Cuando sea posible, ofrece de 2 a 4 opciones con tu recomendación. Registra cada respuesta en `docs/memory.md` → "Decisiones". No preguntes nada que `memory.md` ya responda.

### A2 · Proponer el roadmap
Divide el proyecto en specs con estos criterios:
- Cada spec es una funcionalidad vertical y demostrable (por ejemplo "registro e inicio de sesión", no "crear tablas").
- Cada spec es lo bastante pequeño para generar de 3 a 12 tareas.
- El primer spec es la base que necesitan los demás (estructura del proyecto, configuración, modelo inicial).
- Las dependencias van siempre hacia specs anteriores, nunca hacia posteriores.

Muestra la propuesta al usuario como una tabla y **pide confirmación** antes de crear archivos. Si pide cambios, ajusta la tabla y vuelve a mostrarla.

### A3 · Crear archivos
Cuando el usuario confirme:
1. Crea o actualiza `docs/roadmap.md`:

```markdown
# Roadmap

| ID | Carpeta | Objetivo | Depende de | Estado |
|----|---------|----------|------------|--------|
| 001 | specs/001-base-proyecto | <una frase> | — | pendiente |
| 002 | specs/002-autenticacion | <una frase> | 001 | pendiente |
```

2. Por cada spec crea `specs/NNN-nombre-kebab/spec.md` a partir de `specs/_plantilla/spec.md`. Rellena solo el título, el estado (`pendiente`), el campo "Depende de" y la sección 1 "Objetivo". Las demás secciones se completan en el Modo B.
3. Actualiza `docs/memory.md` → tabla "Specs".
4. Pregunta al usuario si quiere detallar ya el primer spec con el Modo B.

## Modo B · Redactar un spec completo
Se usa con un spec que está `pendiente` en el roadmap o con uno nuevo que pida el usuario.

1. Si es nuevo, asígnale el siguiente número, crea su carpeta a partir de la plantilla y agrégalo a `docs/roadmap.md`. Si al revisarlo resulta demasiado grande (más de 12 tareas estimadas), propón dividirlo en dos specs con números consecutivos.
2. Recorre la plantilla sección por sección. Por cada sección que no puedas deducir del roadmap, de `memory.md` o de specs anteriores, haz **una pregunta, espera la respuesta** y continúa con la siguiente.
3. Numera los requisitos (RF-n, RNF-n) y los criterios de aceptación (CA-n). Cada RF necesita al menos un CA que se pueda verificar.
4. Usa solo las tecnologías de `rules.md`. Si el spec necesita algo que no está ahí, pregunta y, si el usuario lo aprueba, propón el cambio exacto en `rules.md` y pide confirmación antes de editarlo.
5. Al terminar:
   - Cambia el estado del spec a `borrador` en el archivo y en `docs/roadmap.md`.
   - Registra las decisiones en `docs/memory.md`.
   - Dile al usuario que el siguiente paso es la skill `sdd-plan` con ese spec.

## Reglas
- No escribas código en esta skill.
- No inventes requisitos que el usuario no haya confirmado. Si propones uno, márcalo como sugerencia y pregunta.
- Una sola pregunta por mensaje.
