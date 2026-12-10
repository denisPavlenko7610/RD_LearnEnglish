# Assets and provenance

## Project assets

- HelpReader is a sibling project used as an architectural reference; no child curriculum, characters, audio, or artwork were copied.
- Curriculum prompts, explanations, and UI Toolkit layouts are maintained in this repository under `Assets/_Project/Content` and `Tools/Content*.py`; no external lesson-corpus source is recorded. Do not treat generated volume as editorial approval.
- `SkillCatalog.json` and `LegacyProfileMappingManifest.json` are project-authored pilot data. Their four exercise-to-skill and context links are explicit; they are not generated from legacy `senseId`, exercise IDs, or prompt text.
- `MissionContent.json` is a limited project-authored clinic appointment dialogue and separate transfer variant, created for the LE-052 runtime pilot. Its text has no external source or audio asset; automated structural validation is not native-speaker/pedagogical review, and redistribution/release readiness is not claimed.
- `CafeConversation.png` is documented as generated for this project on 18 November 2026; `EveningFox.png` and `LibraryOwl.png` are documented as generated for this project on 19 November 2026. The prior provenance record states that no reference images or third-party branding were used. All three are present and referenced by UI Toolkit styles.
- Unity's runtime font is used by the UI.
- Shared Runtime/Editor sources from `UnityTemplates` are linked, not copied. Keep the upstream notices and licenses; source units are listed in `UnityTemplates.txt`.
- CEFR materials are used as a design reference, not redistributed as a course or used to certify proficiency: https://www.coe.int/en/web/common-european-framework-of-reference-for-languages-learning-teaching-assessment-cefr-

## Vocabulary reference data

`Assets/_Project/Content/Resources/VocabularyReference.json` is an adapted offline index. `Tools/Import-Vocabulary.py` selects headwords and parts of speech at A1–C1, keeps the earliest level for repeated headword/POS pairs, joins available NGSL ranks, and imports up to three Russian glosses matched by part of speech. Some common function-word explanations are project-authored. The current index has 8,693 entries; its source glosses remain third-party reference material.

The previously tracked provenance record documented these inputs as retrieved on 19 November 2026. Source files are not included in the repository; the checksums below are preserved from that record and were not independently recomputed during LE-004.

| Input | Documented source and terms | Recorded SHA-256 |
|---|---|---|
| `cefrj.csv` | [CEFR-J Wordlist 1.5](https://github.com/openlanguageprofiles/olp-en-cefrj/blob/master/cefrj-vocabulary-profile-1.5.csv), compiled by Yukio Tono, Tono Laboratory at Tokyo University of Foreign Studies; reuse with attribution. | `b0dd3c635f1c9a4fdf1490c7e5b7c48e8bbe55b652ad0c9860a95f98e10ae498` |
| `octanove.csv` | [Octanove Vocabulary Profile C1/C2 1.0](https://github.com/openlanguageprofiles/olp-en-cefrj/blob/master/octanove-vocabulary-profile-c1c2-1.0.csv) by Octanove Labs; [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/). The index selects C1 entries. | `18c33a407f2f89f7b8de9671c6d45fe3ea0bce45e7d2d7dcaab48d73e0f7b380` |
| `ngsl.csv` | [New General Service List 1.2 statistics](https://www.newgeneralservicelist.com/s/NGSL_12_stats.csv) by Charles Browne, Brent Culligan, and Joseph Phillips; [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/). | `2098bab8955a120a9766c6282a51d7d578c6cb0a7d946600d2ffb73ba25a0b44` |
| `wikdict.tei` | [English–Russian FreeDict+WikDict TEI 2025.11.23](https://download.wikdict.com/dictionaries/tei/no-infl/eng-rus.tei), maintained by Karl Bartel from [Wiktionary contributors](https://en.wiktionary.org/) via [DBnary](https://kaiko.getalp.org/about-dbnary/); the TEI declares [CC BY-SA 3.0 Unported](https://creativecommons.org/licenses/by-sa/3.0/). | `7c48ef3981903361ea90f8ef9a64e58cc7899341d0fb873c2f61198198cba7af` |

Retain the corresponding attribution and share-alike terms for third-party fields in the derived index. Re-check the upstream source terms before redistribution.

## Audio and speech

- `AudioManifest.json` maps all 56 bundled A2 `.ogg` clips to their `AudioCue` resources and legacy exercise IDs; transcript and voice values resolve to `speechText` and `recordingVoice` in `Curriculum.json`. Its `source` and `license` fields are explicitly `unverified`: `Tools/Build-A2-Audio.py` contains a `kokoro_onnx.Kokoro` renderer and `Tools/ContentA2Listening.py` names voice identifiers (`af_heart`, `am_michael`, `bf_emma`, and `bm_george`), but the repository does not link the current clips to a specific model/checkpoint, voice package version, or applicable licenses. These clips are catalogued for listening only; no separate model-pronunciation recordings or slow variants are catalogued. Do not claim rights to redistribute the clips until those exact inputs and terms are verified and recorded.
- LE-059's B1 `b1.daily-standup.listening` explicitly reuses existing audio ID `a2.progress-update.18`; it adds no media file and does not change the clip's `unverified` provenance/license status. The content validator checks its transcript against the existing manifest record; that is not an audio-quality or rights review.
- Other authored `speechText` lines use `WebWordSpeech` and the Google Translate web TTS endpoint at runtime. The downloaded response is temporary and not bundled. This endpoint is unofficial, requires network access, and its provider terms and supported-use status have not been verified; it is not an approved offline or redistributable voice source.
- Listening transcripts and prompt text are authored in the curriculum. Recording quality, pronunciation, transcript alignment, and native-speaker review require separate validation; file presence alone does not establish them.