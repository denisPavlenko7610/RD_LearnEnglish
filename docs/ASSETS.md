# Assets and provenance

## Project assets

- HelpReader is a sibling project used as an architectural reference; no child curriculum, characters, audio, or artwork
  were copied.
- Curriculum prompts, explanations, and UI Toolkit layouts are maintained in this repository under
  `Assets/_Project/Content` and `Content/`; no external lesson-corpus source is recorded. Generated volume does
  not establish accuracy or provenance.
- `SkillCatalog.json` and `LegacyProfileMappingManifest.json` are project-authored pilot data. Their
  exercise-to-skill and context links are explicit; they are not generated from legacy `senseId`, exercise IDs, or
  prompt text.
- `MissionContent.json` and `StoryContent.json` hold project-authored missions, transfer variants and stories with no
  external source or audio. Automated validation does not certify linguistic accuracy or learning outcomes.
- `CafeConversation.png` is documented as generated for this project on 18 November 2026; `EveningFox.png` and
  `LibraryOwl.png` are documented as generated for this project on 19 November 2026. The prior provenance record states
  that no reference images or third-party branding were used. All three are present and referenced by UI Toolkit styles.
- `AppIcon.png` and the graphics in `Store/` were drawn for this project on 22 December 2026 with a local Pillow
  script; lettering in the store graphics uses Segoe UI from Windows. `Store/screenshots` are Unity Editor captures with
  an isolated empty save.
- `Art/Fox`, `Art/Themes` and `Art/Scenes` were drawn as code for this project on 23 December 2026 without external
  artwork. `Scene*.png` are the livery scenes (Calm and Race styles); `City*.png` (Anime city), `Neon*.png` (Neon),
  `Themes/PageInk.png`, `Burst.png` and `Slab.png` were drawn the same day with local Pillow scripts.
- `Art/Subjects/Subject*.png` are project compositions of `City*.png` and the characters below.
- `Art/Characters/Nora*`, `Rin*` and `Jun*` come from "Image and audio pack for VNDev training" by Klast Halc
  (https://klast-halc.itch.io/vndev-pack), CC0 1.0, no generative AI according to the page. Cropped and resized; Rin is the
  same layered sprite with recoloured hair, eyes and cardigan.
- `Art/Characters/Sam*` ("VN Character: SAM Shopkeeper Casual", https://linxuelian.itch.io/charres-modn-sam-shopkeeper) and
  `Aravind*` ("AVD Modern Casual Hoodie", https://linxuelian.itch.io/charres-modn-avd-moderncasual) are by LinXueLian,
  CC BY 4.0, no generative AI according to the pages. Cropped and resized. Attribution is shown in Settings and must stay.
- Also by LinXueLian under the same terms (no re-upload of the packs): `Lilia*` ("LILIA Modern Shy Girl With Bag",
  https://linxuelian.itch.io/charres-modn-lilia-bag), `AravindHeroProud` and `AravindHeroLaugh` (Aravind with a lotus,
  https://linxuelian.itch.io/charres-glb-avd-si), `SamHeroProud` (SAM After Hours outfit) and `Kai*`, assembled from the
  layers of the customizable sprite HMLF001 (https://linxuelian.itch.io/customchar-hmlf001-malebust): base body,
  shopkeeper face and shirt, Kawamuru hair, Faraway Gaze eyes, heavy scarf.
- `Zoya*`, `Vera*`, `Lada*`, `Dina*`, `Timur*`, `Mark*` and `Arsen*` were added on 27 December 2026 from the
  portraits of the sibling RDLearn project (its `NOTICE`), converted from WebP to PNG at 360x360. By LinXueLian, CC BY 4.0,
  no generative AI according to the pages: Zoya, Vera, Lada and Dina from "FBFFFM001 Fullbody Girl"
  (https://linxuelian.itch.io/customchar-fbfffm001-fullbodyfemale, page checked on 27 December 2026); Timur, Mark
  and Arsen from HMLF001 (https://linxuelian.itch.io/customchar-hmlf001-malebust). Layers combined and cropped; mood marks
  added; RDLearn drew Zoya's earpiece and Vera's glasses. They have no large or determined art.
- LE-509, 28 December 2026: `Selma*.png` uses LinXueLian's "FBFFFM001 Fullbody Girl" (CC BY 4.0,
  https://linxuelian.itch.io/customchar-fbfffm001-fullbodyfemale, https://creativecommons.org/licenses/by/4.0/).
  The head-and-shoulder portraits combine the Mocha body, Yuelan brows and mouths, Taiyakina ginger hair and green
  eyes, and the Moderna navy blouse from the cached original packs. Composited, cropped and resized to 360x360.
- `Hugo*.png` uses the blue-shirt variant of LinXueLian's "Mr McKay Modern-Day Dad"
  (https://linxuelian.itch.io/charres-modn-mrmckay). The eight cropped and resized adaptations use CC BY 4.0
  (https://creativecommons.org/licenses/by/4.0/). Attribution appears in Settings. Both source pages disclose no
  generative AI. The original archives are kept out of the repository.
- Rejected for LE-509: the two-character free sample has only five expressions per character; RDLearn's Delta is a robot
  with reserved rights; RDLearn's Iona is the Lilia sprite already used here. Mei's free set is noncommercial and includes
  a school uniform (https://ratarios.itch.io/mei-sprite).
- The mood marks and the cheek blush and open mouths of Nora, Rin and Jun were drawn over the sprites with a local script.
- Rejected on 23 December 2026: ready-made foxes (pixel art or a children's cartoon look), "Free Japanese Backgrounds"
  (AI-assisted, old-Japan theme) and Noraneko Games sprites (their terms forbid any pairing with AI).
- `Art/Icons` holds copies of Tabler icons already recorded under "Words in Pictures", with the same MIT license;
  `Back.svg` is `arrow-left`. `Radio.svg` (the voice on the radio in "Station Aurora") was drawn for this project.
- `Art/Fonts/Inter-*.ttf` (weights 430 and 620) and `Exo2-*.ttf` (Bold 700, ExtraBold Italic 800) are static instances of the
  variable fonts from https://github.com/google/fonts, SIL Open Font License 1.1, texts in `Inter-OFL.txt` and
  `Exo2-OFL.txt`. Inter contains the IPA letters used by the course.
- `Rubik-*`, `MPlusRounded-*`, `FiraSans-*`, `DelaGothicOne-*` and `Tektur-*` in `Art/Fonts` come from the same
  repository under the SIL Open Font License 1.1, texts in the matching `*-OFL.txt`. M PLUS Rounded 1c has no license file
  upstream; its text combines the copyright line from the font with the standard OFL 1.1.
- `Audio/*.ogg` come from Kenney's CC0 packs, commercial use allowed without attribution: "Interface Sounds"
  (https://opengameart.org/content/interface-sounds) for `Tap` (drop_001), `Correct1` and `Correct2` (confirmation_001, 003),
  `Wrong` (question_004) and `Hint` (pluck_002); "85 Short Music Jingles"
  (https://opengameart.org/content/85-short-music-jingles) for `LessonDone` (PIZZA10) and `Reward` (STEEL07). License text:
  `Audio/Kenney-License.txt`.
- Shared Runtime/Editor sources from `UnityTemplates` are linked, not copied. Keep the upstream notices and licenses;
  source units are listed in `UnityTemplates.txt`.
- CEFR materials are used as a design reference, not redistributed as a course or used to certify
  proficiency: https://www.coe.int/en/web/common-european-framework-of-reference-for-languages-learning-teaching-assessment-cefr-

## Advertising SDK

Added 2026-12-22, copied from the sibling Career_XP project.

- Google Mobile Ads Unity plugin 11.7.0 (`Assets/GoogleMobileAds`, `Assets/Plugins/Android/googlemobileads-unity.aar`,
  `GoogleMobileAdsPlugin.androidlib`), Apache License 2.0, see `Assets/GoogleMobileAds/LICENSE`. Source:
  https://github.com/googleads/googleads-mobile-unity.
- External Dependency Manager 2.2.0 (`com.unity.external-dependency-manager`), Unity Companion License.
- The native Google Mobile Ads and User Messaging Platform Android libraries that the plugin resolves at build time are
  used under the AdMob and Android SDK terms. No Android build has resolved them yet.

## Words in Pictures

The current offline catalog contains 868 cards across 11 topics, using 787 distinct
[Tabler Icons Outline SVGs, version 3.60.0](https://github.com/tabler/tabler-icons/tree/v3.60.0/icons/outline), by
Pawel Kuna and contributors. The [MIT license](https://github.com/tabler/tabler-icons/blob/v3.60.0/LICENSE) is bundled
in full and shown in Settings with the source and creator credit. The SVG geometry and 2px strokes come from the
published package. The imported copies set the theme-tinted stroke and fill to white for UI Toolkit and omit redundant
markup. Every card records its stable ID, the source URL and its shared image key.

The current selection adds 581 terms and preserves 287 cards from the former Twemoji catalog; 459 former Twemoji cards
remain only in the external backup. The catalog assigns 277 cards a bundled NGSL frequency rank using the term itself
or, for a phrase, a selected headword.
Headword ranks do not measure the frequency of the entire phrase. Illustrations are shared by terms and phrases that use
the same artwork. The 746-card Twemoji catalog, art and license remain in the external backup.

The 787 SVG files total 301,343 bytes. The SVGs, catalog and license total 536,895 bytes, or 275,079 bytes in a test ZIP.
These figures measure source files before Unity import; the ZIP is a size check, not a Player build measurement. The app
bundles selected and adapted artwork from the published `@tabler/icons` archive.

### Legacy Flaticon assets

The user identified Flaticon as the source of the 820 legacy PNGs in English_by_picrures_unity-master and recalled
removing the ic_ filename prefix. The local filenames and Inkscape export metadata do not include Flaticon asset IDs,
contributors or license certificates. The original project and a copy of the previously imported PNGs, list and Unity
metadata are outside this Unity project.

For a Flaticon Free asset, open its original listing, confirm the contributor and license, and keep the asset or pack
certificate. Use the listing's attribution text next to the illustration when feasible, or in Settings / Credits. A
typical line is “Designed by {Author's Name} from Flaticon”, with a link to that author's icon or pack. The store
listing can carry the same credits. Group credits by documented author and keep an asset-to-source
mapping. [Flaticon Free License Certificate](https://www.flaticon.com/license/license.pdf) · [Flaticon Terms, section 8](https://www.flaticon.com/legal).

Flaticon restricts standalone redistribution of its assets and some uses in products for resale. Keep Flaticon PNGs out
of public source distribution unless the applicable license explicitly permits it.

## Vocabulary reference data

`Assets/_Project/Content/Resources/VocabularyReference.json` is an adapted offline index. `Tools/Import-Vocabulary.py`
selects headwords and parts of speech at A1–C1, keeps the earliest level for repeated headword/POS pairs, joins
available NGSL ranks, and imports up to three Russian glosses matched by part of speech. Some common function-word
explanations are project-authored. The current index has 8,693 entries; its source glosses remain third-party reference
material.

The previously tracked provenance record documented these inputs as retrieved on 19 November 2026. Source files are not
included in the repository; the checksums below are preserved from that record and were not independently recomputed
during LE-004.

| Input          | Documented source and terms                                                                                                                                                                                                                                                                                                                                 | Recorded SHA-256                                                   |
|----------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|--------------------------------------------------------------------|
| `cefrj.csv`    | [CEFR-J Wordlist 1.5](https://github.com/openlanguageprofiles/olp-en-cefrj/blob/master/cefrj-vocabulary-profile-1.5.csv), compiled by Yukio Tono, Tono Laboratory at Tokyo University of Foreign Studies; reuse with attribution.                                                                                                                           | `b0dd3c635f1c9a4fdf1490c7e5b7c48e8bbe55b652ad0c9860a95f98e10ae498` |
| `octanove.csv` | [Octanove Vocabulary Profile C1/C2 1.0](https://github.com/openlanguageprofiles/olp-en-cefrj/blob/master/octanove-vocabulary-profile-c1c2-1.0.csv) by Octanove Labs; [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/). The index selects C1 entries.                                                                                         | `18c33a407f2f89f7b8de9671c6d45fe3ea0bce45e7d2d7dcaab48d73e0f7b380` |
| `ngsl.csv`     | [New General Service List 1.2 statistics](https://www.newgeneralservicelist.com/s/NGSL_12_stats.csv) by Charles Browne, Brent Culligan, and Joseph Phillips; [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/).                                                                                                                               | `2098bab8955a120a9766c6282a51d7d578c6cb0a7d946600d2ffb73ba25a0b44` |
| `wikdict.tei`  | [English–Russian FreeDict+WikDict TEI 2025.11.23](https://download.wikdict.com/dictionaries/tei/no-infl/eng-rus.tei), maintained by Karl Bartel from [Wiktionary contributors](https://en.wiktionary.org/) via [DBnary](https://kaiko.getalp.org/about-dbnary/); the TEI declares [CC BY-SA 3.0 Unported](https://creativecommons.org/licenses/by-sa/3.0/). | `7c48ef3981903361ea90f8ef9a64e58cc7899341d0fb873c2f61198198cba7af` |

Retain the corresponding attribution and share-alike terms for third-party fields in the derived index. Re-check the
upstream source terms before redistribution.

`Assets/_Project/Content/Resources/DailyWordCatalog.json` contains 185 earlier project entries and 815 compact
additions: 750 headwords (150 per A1–C1) and 65 phrasal verbs (13 per level), for 1,000 expanded runtime entries total.
Single-word levels, parts of speech and default first Russian glosses are resolved from the existing
`VocabularyReference.json`; selected entries have explicit project-authored gloss overrides. An internal editorial pass
on 18 December 2026 corrected confirmed gloss/POS issues and replaced a small number of duplicate or unsuitable terms;
this is not independent or native-speaker review. The phrasal-verb glosses are project-authored. The reference index has
third-party CEFR and Russian gloss provenance described above, so its attribution/share-alike requirements also apply to
these derived fields; this catalog is not an independent project-authored lexicon.

Pronunciations were derived from the CMU Pronouncing Dictionary (`cmudict.dict`)
at [cmusphinx/cmudict](https://github.com/cmusphinx/cmudict), fetched from the unpinned `master` branch on 17
December 2026. ARPAbet phones and stress were converted to broad General American IPA; a small set of ambiguous
pronunciations was explicitly overridden. The 18 December internal audit corrected clear transcription issues in four
entries, but did not independently verify every pronunciation. No CMUdict source file or audio is bundled. The official
README says CMU does not guarantee dictionary accuracy and requests acknowledgement when used or redistributed; the
official LICENSE is reproduced below. The upstream commit and source-file checksum were not recorded. The meanings,
parts of speech, level assignments and 1,000 IPA values have not had independent verification; this is a documented
accuracy limitation, not a required editorial-review gate. These entries do not certify CEFR proficiency or course
completeness. Re-check source terms and license obligations before redistribution.

CMUdict license notice:

Copyright (C) 1993-2015 Carnegie Mellon University. All rights reserved.

Redistribution and use in source and binary forms, with or without modification, are permitted provided that the
following conditions are met:

1. Redistributions of source code must retain the above copyright notice, this list of conditions and the following
   disclaimer. The contents of this file are deemed to be source code.
2. Redistributions in binary form must reproduce the above copyright notice, this list of conditions and the following
   disclaimer in the documentation and/or other materials provided with the distribution.

This work was supported in part by funding from the Defense Advanced Research Projects Agency, the Office of Naval
Research and the National Science Foundation of the United States of America, and by member companies of the Carnegie
Mellon Sphinx Speech Consortium. We acknowledge the contributions of many volunteers to the expansion and improvement of
this dictionary.

THIS SOFTWARE IS PROVIDED BY CARNEGIE MELLON UNIVERSITY ``AS IS'' AND ANY EXPRESSED OR IMPLIED WARRANTIES, INCLUDING,
BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO
EVENT SHALL CARNEGIE MELLON UNIVERSITY NOR ITS EMPLOYEES BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL,
EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF
USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT,
STRICT LIABILITY, OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS SOFTWARE, EVEN
IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.

This repository copy does not ensure the notice is included in a Unity Player build. Before any binary distribution
containing these derived pronunciations, reproduce the required notice, conditions and disclaimer in the shipped
documentation or other materials; no Player license bundle has been added.

## Audio and speech

- The 56 unverified A2 lesson clips, their manifest and curriculum audio fields were removed under LE-121; their source
  and license were never verified. No lesson activity creates Listening evidence.
- LE-132's optional Dictionary/My Words pronunciation uses installed system voices (Windows SAPI and Android embedded
  synthesis). It is word pronunciation, not recorded lesson audio or listening assessment, and is not required by lesson
  content. Physical-device compatibility and audible output remain unverified.