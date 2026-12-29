# Runner contribution rules

- Keep one responsibility per class. Gameplay owns rules, views own UI, infrastructure owns scenes and saves.
- Prefer plain C# for rules. Use MonoBehaviours for Unity callbacks and Zenject for wiring.
- Keep classes within 200 code lines, methods within 50 and constructors within six parameters. Review at 150, 30 and four.
- Make one tested change per commit. Aim for 200 changed code lines. Split above 400. Include matching Unity metadata.
- Preserve unrelated edits. Never bypass hooks, weaken checks or push without permission.
- On failure, fix the cause, rerun the failed check and run the full commit checks. If blocked, preserve the work and report why.
- Record each repair in local `CodexOvernight/Repairs.md`. Use one row with UTC, status, cause, change and verification. Limit each field to 120 characters. Leave out secrets and logs.
- During an overnight run the launcher owns staging, commits, notes and alerts. Return the exact files and check results.
- Keep documentation short. Explain what changed, why and how to verify it.
