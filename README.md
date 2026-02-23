# Mixer Sample

## How to implement new code in this project

If you want to safely integrate new mixer logic (for example Preview/PGM switch behavior), use this workflow:

1. **Create a backup branch first**
   - In your repo root:
   - `git checkout -b backup-before-mixer-changes`

2. **Create a working branch for new code**
   - `git checkout -b feature/vmix-take-refine`

3. **Apply changes in small steps**
   - Update one behavior at a time in `Form1.cs` (for example only TAKE behavior first, then trackbar output logic).
   - Keep compile-safe checkpoints and commit after each step.

4. **Build and run from Visual Studio**
   - Open `Mixer Sample.sln` in Visual Studio (the project was created for VS2013).
   - Build in `Debug` and verify:
     - Preview bus shows expected source.
     - PGM bus updates only when TAKE is pressed.
     - TAKE performs preview->PGM and old PGM->preview swap behavior.

5. **Validate critical runtime cases manually**
   - Start with two different scenes loaded (one in Preview, one in PGM).
   - Press TAKE multiple times.
   - Confirm audio meters and tree bindings still match each bus.
   - Confirm no null-reference errors when no scene is selected.

6. **Commit and tag stable checkpoints**
   - Example:
   - `git add Form1.cs`
   - `git commit -m "Add TAKE swap logic for preview/PGM"`

7. **If a change breaks runtime behavior, roll back quickly**
   - Undo last commit: `git reset --hard HEAD~1`
   - Or restore only one file: `git checkout -- Form1.cs`

---

## Practical integration options

### Option A: Keep your current branch and manually copy code
Use this when you receive a code snippet and only want selected parts:
- Open both old/new versions of `Form1.cs` side-by-side.
- Copy only methods you want (for example a new `Take()` method).
- Rebuild and test each copied block before copying the next one.

### Option B: Cherry-pick a known-good commit
Use this when the new code already exists in another branch/clone:
- `git cherry-pick <commit_hash>`
- Resolve conflicts in `Form1.cs`, rebuild, then test.

### Option C: Apply a patch file
Use this when you have a diff from review:
- Save patch as `changes.patch`
- `git apply changes.patch`
- Rebuild and test.

---

## Recommendation for your vMix-style goal

For stability, keep `m_objMixer` and `m_objMixerPGM` as fixed Preview/PGM buses and implement TAKE as a **data swap** (scene/content swap), not an object reference swap. This avoids side effects in controls that were originally wired to fixed objects.

If you want, I can provide a drop-in `TakeSwapPreviewToProgram()` implementation in `Form1.cs` that follows this safer pattern.
