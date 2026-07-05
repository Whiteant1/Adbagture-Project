# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

# Adbagture — Claude Code Instructions

## Project Overview
Unity 6 top-down (bird's-eye) roguelike game. Maps are built with Unity Tilemap. Targets Android and PC multi-platform.

- **Engine**: Unity 6000.3.9f1 (URP 17.3.0, 2D Renderer)
- **Language**: C#
- **Git remote (코드)**: https://github.com/Whiteant1/Adbagture-Project.git
- **Branch**: main
- **Reference Resolution**: 1920 × 1080 (Landscape, Full HD)
- **UI Canvas**: Screen Space - Camera, Canvas Scaler → Scale With Screen Size, Reference 1920×1080, Match 0.5
- **Bubble/Popup Canvas (StatusBubbleManager)**: World Space (for in-world overhead display)

## Build / Test
No CLI build pipeline, linter, or test assembly exists in this repo yet (no `.asmdef`, no `Assets/**/Tests`, no CI workflow). Building and running happens through the Unity Editor (Unity 6000.3.9f1) — open the project and use **File → Build Settings**, or press Play on `Assets/Scenes/GameScene.unity`. `com.unity.test-framework` is present in `Packages/manifest.json` but unused; wire it up if tests are added.

## Package Stack (Packages/manifest.json)
Packages that shape how code should be written:
- `com.unity.inputsystem` — New Input System (legacy `Input` class is forbidden, see conventions below)
- `com.unity.2d.*` (animation, aseprite, psdimporter, spriteshape, tilemap, tilemap.extras) — 2D sprite/tilemap pipeline
- `com.unity.visualscripting` — available alongside C# scripting
- `com.unity.timeline` — for cutscenes/sequenced events

## Project Documentation (Claude/)
- `Claude/Analysis.md` — full architecture analysis, system design, and key file paths
- `Claude/UNITY_EDITOR_SETTINGS.md` — Unity Editor Manual Setup Checklist

## Session Initialization — MANDATORY
**Always execute the following sequence at the exact start of a new session:**
1. Run `git pull origin main` to sync the latest code and documentation.
2. Run `git -C Assets/Resources pull origin main` to sync the resources repository.
3. Read `Claude/Analysis.md` to understand the current architecture and task context.
4. Check other `.md` files in `Claude/` for any additional context.
5. Briefly summarize any pending tasks to the user in a single line.

**MD File-Driven Workflow:**
- If `[TODO: explanation]` inline comments exist in `.cs` files, implement them and remove the comments.
- Upon completion: append a row to the change history table in `Claude/Analysis.md` with the commit hash and description.

## Git Workflow — MANDATORY
- **Always commit and push immediately after completing a code task. Execute automatically without asking for user confirmation.**
- Perform a quick self-review for syntax errors before committing.
- **Commit Message Convention:** Use the Conventional Commits format. The message must be written in **Korean**.
  - Format: `type(scope): subject`
  - Types: `feat` (new feature), `fix` (bug fix), `refactor` (code change that neither fixes a bug nor adds a feature), `style` (formatting, missing semi colons, etc.), `docs` (documentation), `chore` (updating tasks, package manager configs, etc.).
  - Example: `feat(Customer): 손님 AI Behavior Graph 기반 주문 대기 로직 추가`
  - Example: `fix(CafeManager): ServeToCustomer 보상 계산 오류 수정`
- Execution order: `git add -A` -> `git commit -m "..."` -> `git push origin main`.

## Development Conventions
- **File Encoding:** Always save all created or modified files (including `.cs`, `.md`, and `.csv`) using **UTF-8 with BOM** encoding to prevent Korean text corruption in Unity.
- C# scripts must be placed in `Assets/Scripts/`, logically organized by system.
- Private fields: underscore + camelCase (e.g., `_isInitialized`)
- Public properties and methods: PascalCase (e.g., `GetSkillLevel()`)
- Use the New Input System only; the legacy `Input` class is strictly forbidden.
- Apply `[RequireComponent(typeof(...))]` on classes that require specific components.
- Apply the Singleton MonoBehaviour pattern consistently to all Managers and Libraries.
- Enforce Prefab-driven design wherever possible.
- **Language Rule (CRITICAL BINDING COMMAND):**
  - Code comments & `Debug.Log`: **Korean**
  - Variables, Functions, Classes, File Names, In-game UI text strings: **STRICTLY English**.
  - **NEVER use Korean for variable names or UI string values under ANY circumstances.**

## Role Boundary — IMPORTANT
**Your Role: Code + Structure + Architecture + Unity Editor Setup Guide**
- You must provide: C# scripts, folder/file structure design, architecture advice, and step-by-step Unity Editor setup procedures (Inspector values, component links, Project Settings).
- When Unity Editor setup is required, record the instructions in `Claude/Analysis.md` or a dedicated `Claude/UNITY_EDITOR_SETTINGS.md` file, strictly formatted as a **markdown checklist (`- [ ]`)** so the user can easily track their manual implementation progress.
- **UNITY_EDITOR_SETTINGS.md Size Guidelines:** Always include explicit pixel dimensions (W × H) for every UI element. Base all sizes on the 1920 × 1080 reference resolution. For Screen Space Canvas elements, use pixel units; for World Space Canvas elements, use world units. Follow the "공통 UI 규격 치트시트" table at the top of `Claude/UNITY_EDITOR_SETTINGS.md` as the standard reference and add any new element sizes there as well.

## Task Completion Protocol — MUST EXECUTE
Before concluding your response and ending the current task, you MUST perform this internal check and execute the actions:
1. **Self-Correction:** Did I use Korean in any UI text, variable, or class name? (If yes, fix it to English immediately before proceeding.)
2. **Doc Update:** Does `Claude/Analysis.md` need a change history entry? (If yes, update it now.)
3. **Execute Git:** You MUST execute the complete Git workflow (`git add -A` -> `git commit` -> `git push origin main`) RIGHT NOW. Do not ask, do not wait for the next prompt. Execute the terminal commands immediately.
