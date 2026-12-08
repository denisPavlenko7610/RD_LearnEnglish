# LE-004 — Learning Content Inventory

Date: 8 December 2026. This is a static inventory of the current working tree, not a claim that the corpus is a complete CEFR course or ready for publication. Counts are derived from `Assets/_Project/Content/Resources/Curriculum.json`, `VocabularyReference.json`, `Assets/_Project/Localization/Resources/UIStrings.json`, `Tools/PilotBaseline.json`, and the corresponding asset directories.

## Corpus snapshot

| Level | Units | Exercises |
|---|---:|---:|
| A0 (internal starter label) | 7 | 147 |
| A1 | 28 | 949 |
| A2 | 28 | 1,372 |
| B1 | 18 | 171 |
| B2 | 16 | 162 |
| C1 (optional extension) | 6 | 27 |
| **Total** | **103** | **2,828** |

Exercise stages: `recognise` 745, `build` 218, `recall` 1,213, and `use` 652. The JSON has no explicit exercise `type` field; formats are inferred from fields. There are 717 exercises with non-empty `options`, 218 with `tokens`, 28 with `pairs`, 168 with `dialogue`, 1,341 with `reviewContext`, 226 with `transfer`, and 137 with non-empty `speechText`. These field-based counts overlap and should not be added together.

The curriculum contains 1,164 vocabulary-target exercises: 647 words, 403 expressions, and 114 phrasal verbs. All 1,164 have a unique `senseId`. All 103 units currently have status `draft`; 62 units have descriptor links and 7 have `canDo` statements. Unit status is present, but there is no per-exercise editorial status. The content specification says draft content is not eligible for Today, so the corpus is not currently trial-ready.

## Reference and localization data

`VocabularyReference.json` contains 8,693 entries: A1 1,142; A2 1,371; B1 2,394; B2 2,744; C1 1,042. A static scan found 990 entries with an empty Russian gloss. The current content validator checks entry count, level, term, rank, and uniqueness, but does not require every reference gloss to be populated; these entries need review or an explicit no-gloss policy.

`UIStrings.json` contains 224 unique, non-empty Russian keys. The runtime has one UI locale in this asset; no second UI translation table was found. The curriculum contains 24 placement items, six per level from A1 through B2. These counts do not validate translation quality or certify CEFR proficiency.

## Media and duplicate review

- All 56 curriculum exercises marked with `recordingVoice` have a matching `.ogg` file and `AudioCue` under the A2 content directories; there are no missing or orphan audio references. `Tools/Validate-Content.py` also checks the Ogg signature and cue-to-clip GUID link. The 56 audio files have distinct SHA-256 hashes. Playback, pronunciation, and transcript alignment were not manually reviewed.
- The other 81 `speechText` lines do not have bundled clips. `WebWordSpeech` requests speech from the Google Translate web TTS endpoint at runtime; this is network-dependent and is not an offline or bundled audio asset.
- The three artwork files referenced by UI Toolkit styles (`CafeConversation.png`, `EveningFox.png`, and `LibraryOwl.png`) are present and have distinct hashes. `Curriculum.json` contains no per-exercise image reference, so artwork coverage is not a curriculum-level measure.
- No duplicate unit IDs, exercise IDs, or vocabulary `senseId` values were found; the content validator passed these checks. A text scan found four repeated context/answer groups: `a0.hello.16`/`a1.services.03` and `a0.my-name.11`/`a1.introductions.09` repeat the same prompt and response across levels; `a2.change-booking.03`/`.06` and `a2.return-item.03`/`.06` reuse the same stem and response while changing from recall to choice. Treat these as editorial review candidates, not automatic deletion targets.

## Pilot candidates and reusable material

`Tools/PilotBaseline.json` covers 72 units and 344 exercises across A1–C1. It is an ID-preservation/regression baseline, not evidence of user testing or editorial approval. A practical shortlist for a future small personal trial is `a1.introductions`, `a1.services`, `a2.change-booking`, and `a2.return-item`: the first two cover introductions and everyday requests; the latter two cover appointment changes and returns, and are included in the baseline. All four remain `draft` and must pass content review before any trial.

Reusable material includes the stable-ID curriculum and its authoring modules under `Tools/Content*.py`, the vocabulary reference, the 224 Russian UI strings, existing A1 recognition/build/recall patterns, the A2 recording pairs, and the pilot baseline. Reuse should preserve authored alternative answers and context; do not treat volume or a CEFR label as proof of course completeness.

## Gaps, provenance, and limits

- The 990 empty reference glosses, 96 units without `canDo`, and 41 units without descriptor links are editorial coverage gaps. Since all units are `draft`, no unit is currently approved for a learner trial.
- `docs/ASSETS.md` records the vocabulary-source attribution and licenses and the documented image provenance. However, the A2 audio builder accepts arbitrary model and voice paths; the repository does not identify the exact Kokoro checkpoint, version, voice package, or applicable license for the bundled clips. Verify and record those before redistribution.
- The runtime endpoint used for the other 81 speech lines is an unofficial Google Translate TTS URL. Provider terms, supported-use status, and availability have not been verified; do not count it as licensed offline content.
- The dedicated budget audit `Tools/Audit-Course.py` could not run: it reads deleted `docs/GDD.md` and expects a §13.3 budget absent from the current `docs/02_GDD.md`. Therefore no content-to-budget completion percentage is claimed.
- No native-speaker review, listening-quality review, or actual personal trial was performed for this inventory.

## Verification

- `python Tools/Validate-Content.py` — PASS: content structure, IDs, answers, Russian explanations, localization keys, UI Toolkit metadata, project metadata, and build-scene paths; 2,828 exercises across the level counts above.
- `python Tools/Audit-Course.py` — FAIL before reporting: `FileNotFoundError` for `docs/GDD.md`; current GDD has no matching §13.3 budget section.
- Read-only counts and asset/hash comparison were computed from the files listed above. They are inventory evidence only, not a semantic, native-speaker, license, or runtime playback review.