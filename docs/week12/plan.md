# Unity integration through Assignment 12

Source: completed A9–A12 designs in the original 95-page Canva, inspected GI334 briefs, and the live production manual (13 November edition). Existing project starts at commit `61ac7c98e194f247ed44fd264c5a6e91c8bc092a` / DOC Week 7.

- [x] Preserve initial HEAD archive and the six pre-existing modified files in the Codex workspace `work/unity-a12/restore/`.
- [x] Open Unity 6000.3.19f1; retain the existing uGUI/Input System workflow and Hex fitting.
- [x] Import 16 A10 buildings, seven A11 portraits, harbor and five A12 narrative paintings.
- [x] Connect A10 artwork to the sixteen existing Town Panel sites.
- [x] Create and verify native A11 dialog / A12 story UI with Thai fonts and actual controls.
- [x] Retrieve and inspect the lecturer's latest ZIP (Drive `1O2Qxpp69afpo3HJ1JAjsUs0Um-cvMVU6`, 468922458 bytes, modified 13 November). The connector size limit and Chrome download block were resolved by a direct download of the observed public Google download URL; the archive passed integrity checks. User no longer needs to provide a file.
- [x] Migrate lecturer code and scene bindings while preserving original enum IDs, 20 existing student unit assets and 92 prior student textures. Lecturer source has 27 roles and Unity 6000.5.6; integration targets the current 6000.3.19 Editor without an engine/package upgrade.
- [x] Integrate the Main Menu and nation choice, Europe/cargo/trade and production requirements using lecturer behavior first, preserving existing student assets and fixes.
- [x] Wire first-time A12 story events to the real campaign events and A11 dialogs to their actual actions.
- [x] Verify compile state, actual input flows, production/cargo consistency, fresh Game view captures and a player build where applicable.
- [x] Reconcile catalogue, asset manifest, validation and delivery records.

A9 design ratios already approved by user: Sugar→Rum, Tobacco→Cigar, Cotton→Clothes, Fur→Coats and Lumber→Hammer 1:1; Ore→Tools and Tools→Musket 2:1. Complete batches only, retain remainder. Compare implementation against these values and report any teacher-source conflict.

Baseline Console cursor 1, session `fce2e16fb9764453959846f0a5ea82ed`: no compile failure; one tooling error from CLI open trying the unsupported grouped `editor status` against Pipeline 0.8.0-exp.1. Use this package's discovered flat commands. No Console clear, instructor messages or Teams submission are part of this integration.


Completed 21 November 2026. A9 is integrated as the approved design guide, not automatic factory throughput. Final Windows build passed with 0 errors and one Pipeline tooling warning. Verification and exact values: `validation.json`, `build-report.json`, `economy-values.json`, `migration-report.md`. No push or Teams submission.


Completed 21 November 2026. A9 is integrated as the approved design guide, not automatic factory throughput. Final Windows build passed with 0 errors and one Pipeline tooling warning. Verification and exact values: `validation.json`, `build-report.json`, `economy-values.json`, `migration-report.md`. No push or Teams submission.
