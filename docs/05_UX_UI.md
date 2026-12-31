# 05. UX/UI — Calm, clear and focused

## Navigation

The three main navigation sections are Today, Practice, and Progress. A left side rail exposes three navigation tabs
with an icon and a label (the rail keeps Settings at its bottom; see "Moving between screens"): Today and Practice
switch between separate areas of the home screen, while Progress opens its own course-roadmap screen. My Words is an
optional utility opened from Practice, not a main navigation section; the core learning flow never requires adding or
importing personal entries. Today leads with the planned topic and its goal beside Start. It keeps starting or
continuing a lesson in view, with the plan composition, time budget, and a compact route-progress summary always
visible; course-wide counts live on Progress; none of these details has a hide or collapse action. The summary links to
the full roadmap for per-topic detail. The topic catalog, levels, ladders, filters, and special tracks appear only in
Practice. Settings remains a separate icon; navigation must not interrupt an active response or unsaved input. Settings
offers focus and color themes; pronunciation buttons appear only in the Dictionary and My Words when an installed voice
is available. There is no language switch while Russian is the only UI resource. Do not create a scene for each card;
keep UI Toolkit and the current App scene.

### Moving between screens

- **Current section.** One tab is marked: Today, Practice or Progress. Dictionary, Words in Pictures, the phrasebook, My
  Words and Stories belong to Practice, so its tab stays marked and all tabs stay available there. While Settings is
  open only Settings is marked.
- **Activities hide the tabs.** A lesson (including a mission and its result), the placement check and the My Words
  entry form hide the tabs, because leaving them ends a task or drops typed text. Settings and Themes stay available and
  closing them returns to the same question with the typed answer kept. Everything else is reached after leaving the
  activity; the only side step from a lesson is "add to My Words", which returns to the same card.
- **One Back rule.** Back is the first control of the screen, has an arrow and names its destination. It always goes up
  one level: an open layer (entry form, delete confirmation, transfer panel, story, additional placement probes) closes
  first, then the screen returns to the section it was opened from. Escape does the same, and in a selected Practice
  topic it returns to the catalog. An open dropdown list closes before the screen does. Android Back follows the same
  rule and goes one step further on Home: from the Practice catalog it returns to Today, and from Today it leaves the
  app. It never leaves while an answer or setting is still waiting to be saved. Escape on PC never closes the app.
- **Lesson exit is not Back.** The lesson header button ends the lesson and names where it leads; Escape asks for
  confirmation first.
- A tab always opens the top of its section. Leaving a story by a tab closes the reader; its saved episode is kept. Tabs
  and Back wait while a save is pending.

| Screen      | Main action                            | Additional information/actions                                                                                                                                                                              |
|-------------|----------------------------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Today       | Start / continue a lesson              | Always-visible route goal and plan composition, compact course summary, and a link to the roadmap; a paused exercise plan shows its saved next topic and step beside Continue instead of a new-plan preview |
| Lesson plan | Start or skip the introduction         | Today's content: reviews / new material / mission                                                                                                                                                           |
| Exercise    | Answer                                 | Hint, skip, exit                                                                                                                                                                                            |
| Mission     | Reply to the NPC                       | Model, self-recording, self-check                                                                                                                                                                           |
| Result      | Finish                                 | Topics and steps, confirmed can-do only, one suggestion; optional selectable new words with one action to add chosen entries to My Words; an optional new finite five-minute plan                           |
| Practice    | Browse topics or start manual practice | Catalog, levels, filters, review, lessons, stories, speaking, work; optional personal vocabulary                                                                                                            |
| Progress    | View the course roadmap                | Ordered topic progress, skill evidence and weekly review; delayed recall, transfer and refresh needs remain separate facts; the minute goal is optional                                                     |
| Settings    | Choose a practice focus                | General/work/listening/speaking; color theme; optional Android-only daily-word toggle. Focus gently changes the order of new Today items, without a strict weekly quota or changes to the saved route       |

On Android, Settings offers an off-by-default “слово дня” toggle and explains that it schedules a local notification for
12:00 device-local time. Enabling it is the only point that requests Android notification permission; if permission is
denied or later revoked, the toggle and saved setting return to off, and the UI directs the learner to system settings
before they try again. Learning remains usable. Disabling the toggle cancels this feature's pending notifications. Each
notification contains one English headword or phrasal verb, its IPA transcription and Russian meaning; the level is the
last saved route unit (A0 uses the A1 list), not an overall proficiency estimate. The setting is absent on other
platforms.

Settings ends with one "О приложении" card after every control, the Done button included: the course scope, character
and sound credits, the picture catalog's source and a collapsible section with the full graphics license and copyright
notice.

## Progress

The Progress screen starts with the course overview and a scrollable, curriculum-ordered roadmap of authored units. Each
roadmap row shows the intended level, topic title, recalled-card count, and current-route marker where applicable; it
describes recorded learning progress and never certifies CEFR proficiency. Keep the optional level/theme breakdown
secondary. Below the roadmap, list skills from the authored skill catalog dynamically, with each skill's theme, intended
level, and title. Show its derived knowledge status and recorded practice channels separately; present delayed recall,
successful use in a distinct authored context, and `NeedsRefresh` as independent facts. A due flag never removes or
downgrades an earned status.

Channel counts describe recorded practice, not proficiency: Choice, Matching, Assembly, Reading, assistance, and
self-report do not establish independent recall or transfer. Label self-report as a learner reflection, never as
assessed speaking. Only the evidence policy may produce `Applied`; historical recall alone and choice must not imply it.
The screen has one scroll area: the roadmap and skill lists take their full height and never scroll on their own. The
roadmap is grouped by intended level; a group whose topics are all recalled starts collapsed, the others start open, and
pressing a topic row opens that topic in Practice. Keep both lists data-driven, without XP, rankings, or fixed ladder
rows. With no skill evidence, catalog skills remain visible as `New`.

The course card shows course card tiers (practised, recalled independently, recalled after a delay) as “X of Y” with a
stacked bar and a plain legend, plus started and fully recalled topic counts. The ordered roadmap follows with per-topic
recalled counts and a current-topic marker; authored rows then break the same tiers down by intended content level
(Start/A0–C1) and by theme. The weekly review and skill catalog each keep their own heading; the skill list includes its
four skill counters. Today shows the due-review count, the current route topic with its recalled count and the next
milestone, alongside the always-visible plan and time budget; course-wide counts and bars appear only on Progress. The
four time choices stay in one row, and the topic heading, time choices and Start are visible without scrolling at
1280x720 and 960x540. Short windows drop the time explanation and tighten the spacing. The lesson header shows the
current topic's recalled count, and lesson, plan and closing result cards show the changes since the session was opened.
Personal vocabulary practice shows none of these course counts.

Add a weekly review card above the skill list with active practice minutes, an optional goal selector (off by default),
completion marks for stories, and a neutral four-strand activity balance: input, output, language focus and fluency. Use
the UTC Monday-start week; changing or missing a goal never blocks practice, clears history, creates a streak, or
presents a penalty. Count time only while a practice screen is focused and for at most 60 seconds after the last user
input; stop immediately when the app loses focus or pauses, and resume only after new interaction. Strand time describes
the visible activity format only; do not label typed dialogue or self-report as assessed speaking or mastery. Preserve
completed-story marks independently from skill evidence.

## Story Reader

A conversation-order card shows shuffled lines as full-width buttons. Pressing a line places it, numbered, in the
answer; pressing a placed line returns it. Focus moves to the next waiting line and then to Check, which works when
every line is placed. The hint shows the first line.

Practice starts with the shelf of seasons, up to ten cards in two columns or one column in the compact layout. A card
shows the cover (a city scene and the lead character), level, title, question, the episode reached and a bar of finished
episodes; the whole card is one button. “Сразу к темам” above the cards scrolls to the topic search and moves focus to
the topic buttons, not to the search field, so no software keyboard opens. A season opens its six episodes; locked
episodes say what opens them. A scene shows the last two lines, one large speaker with a bubble, and the task,
choice or Continue in the same place. The fox narrates and the companion in the rail is hidden. Translation, hint and,
after a hint or a mistake, the answer are one press away. Keys 1-4 answer or choose, Enter checks or continues, Escape
goes back to the episodes, then to Practice. The end of an episode lists the lines that needed help and offers the next
episode and ordinary cards of the linked topic.

On Today, the optional companion game opens a card below the host. Choose one of three English sentences by touch,
mouse or keyboard. The card reveals the invented sentence and a short Russian explanation. A close button returns focus
to the launcher. Opening the game again starts a fresh attempt.

Each part of a companion story uses the existing lesson bubble. A new exercise card can show the next part by that host.
Pressing the companion, opening Today or opening a guide can show a standalone line without consuming a pending part.

Stories live in Practice as a browsable library. All structurally validated non-draft stories are listed; editorial or
native-speaker review is not required for publication. Optional `reviewed`, `native` and `trialled` labels report
evidence only when it exists. Each card shows its title, intended level and reading status; the reader restores an
unfinished story at its saved episode, while a completed story opens from the beginning for rereading. Show episode text
in a scrollable region, optional Russian glosses. Optional decision choices are never graded, and the primary Continue
action remains available without selecting one; the learner can move back, continue, leave for the library and reread at
any time. Save episode position and completion locally, separately from learning progress; never show mastery, a score
or a mandatory quiz.

## Picture choices

A listed A0–A2 choice card shows either one picture above four English words, or an English word with four picture
buttons in the same places and with the same 1–4 keys. The written context is hidden until the answer;
`pictureTextButton` switches between the picture and written forms of the card. After an answer the context returns and
picture buttons also show their words, so correct and wrong choices keep the `✓` and `×` cues.

## Dictionary

Practice opens Words in Pictures in the Dictionary. The picture view shows a single card with an illustration, English
term and Russian gloss, with Previous and Next actions, a bilingual search and the existing topic filter. Add opens the
My Words form with the term and gloss filled in. Returning from the form restores the visible card and filters. Browsing
changes no learning progress.

## Personal Vocabulary

My Words is an optional Practice utility; learners can ignore it without setup or import. It supports search across the
English phrase, meaning, example, and note; add, edit, and favorite actions. Adding from the catalog, current exercise
or result screen uses only the known term and meaning; entries with the same term but different meanings remain
separate. Examples and notes are optional. The Listen button appears next to English terms in the Dictionary and My
Words when an installed offline English voice is available. A new request interrupts the current pronunciation. Leaving
the list or pausing the app stops playback. Each entry has a manual “Review” action in the shared exercise UI; it does
not start a separate trainer and returns to the list when finished.

A Dictionary row shows the term, its meaning, a learning status only after the word has evidence, and a speaker icon for
Listen. Activating the rest of the row by click, touch or keyboard opens its Practice and Add to My Words actions; one
row is open at a time, and a new search, filter or page closes it.

Deletion requires explicit confirmation and removes the entry by stable ID without changing the bundled catalog, skills,
or learning progress. An unknown or damaged save remains untouched and makes the section read-only; a failed write can
be retried without reapplying the mutation.

Personal entries may appear in a finite Today/ReviewOnly plan as identified personal-vocabulary steps. Recall uses only
the learner-entered term/meaning and any available example/note; an unlisted answer goes to neutral self-check and does
not create an attempt. A personal response does not confirm can-do or Transfer, and editing/deleting an entry never
changes bundled content. When a change or deletion removes cards from a paused plan, My Words says so in one neutral
status line; Continue then opens the next remaining step without a recovery prompt.

When a learner chooses to use My Words, the screen offers export to a read-only, versioned JSON field with an explicit
copy action, and import from pasted JSON. Import first shows a preview of the merge and replace outcomes, including
duplicate senses, retained context variants, ID remapping and entries removed by replacement. Merge and replace are
separate confirmation actions; both create and verify a local backup before saving. The screen states that transfer
stays on-device, does not include learning progress, and is not cloud sync. Invalid data, a stale preview or a blocked
dictionary keeps the active entries unchanged and explains that no import was applied.

## Wireframes (conceptual hierarchy; not verified screenshots)

Today keeps the primary navigation and theme/settings actions in the side rail. The scrollable main area puts the plan
and Continue action beside the host scene, then shows course progress and the weekly theme.

```text
┌──────────────────────┬──────────────────────────────────────────────┐
│ Fox English          │ Цель и состав плана                          │
│ Сегодня              │ [Продолжить]          Персонаж · реплика     │
│ Практика             │                      Лиса                    │
│ Прогресс             ├──────────────────────────┬───────────────────┤
│                      │ Прогресс курса · обзор   │ Тема недели       │
│ Оформление           │ Обзор маршрута · этап    │                   │
│ Настройки            └──────────────────────────┴───────────────────┘
└──────────────────────┴──────────────────────────────────────────────┘
```

During a lesson, navigation tabs are hidden. The lesson content scrolls while save status and the primary next action
stay in the bottom dock.

```text
┌──────────────────────┬──────────────────────────────────────────────┐
│ Ведущий              │ ← Выйти · уровень · шаг                      │
│ Реплика              │ Прогресс занятия · тема                      │
│                      │ Задание                                       │
│                      │ Диалог · контекст                             │
│                      │ [Варианты / блоки / поле ответа] [Проверить]  │
│                      │ [Подсказка] [Пропустить] [Правило]            │
│ Оформление           ├──────────────────────────────────────────────┤
│ Настройки            │ Статус сохранения       [Дальше]              │
└──────────────────────┴──────────────────────────────────────────────┘
```

After the placement guide, the learner can open optional diagnostics: a separate independent-writing field with an
example-comparison button, a speaking self-report. The result states that the default Today plan may begin below the
suggested band when higher-level units are draft; “Choose a level manually” opens Practice and scrolls to the authored
level tabs, where the learner can select any level. “Skip probes” returns to the result. Diagnostics do not save typed
responses or present speaking as an assessed skill.

## Layout and devices

On first launch, the home card offers From zero and the available starting levels. The home action and subtitle follow
the course route, with a separate skip-topic action. The course map groups compact topic tiles by level and opens the
current level by default. Topics passed by starting-level choice are identified separately from practised topics.

The selected-topic preview shows the activity formats present in its authored exercises, the number of authored lessons
and a rough content-based time estimate. The estimate is explicitly approximate, rounded up to five-minute blocks and
never acts as a timer or limit.

Practice has two steps on one screen: the catalog (track filters, the shelf of seasons, topic search, a Topics group with a
“Выбрать по уровню” control and equal subject cards, then a separate Tools group where each tool has an icon, a name and a short
description) and the selected topic (level tabs, preview, start, pager and ladder), with “К темам” returning to the
catalog. Topic search takes Russian or English and matches the start of every typed word in the title first, then the
goal, subject, topic type and level, then the rule, can-do statements and vocabulary; common endings are ignored. It
lists up to eight topics with level and subject in place of both groups and says how many were found; an empty result
suggests another word. “К темам” keeps the query, while opening Practice from the navigation clears it. Search is only a
way to find a topic: it never changes the route or learning evidence. Subject cards keep equal widths in every style, so
the last card never stretches. In a lesson, Continue, save status and save retry stay in a bottom dock outside the
scrolling exercise; a planned session shows a step progress bar. Exit, the step and the level share one header row, the
topic is one quiet line, and evidence details follow the exercise. Opening Today or Practice always starts at the top.
Today keeps the plan and compact progress summary visible without a disclosure control. Progress keeps the course
overview and ordered topic roadmap visible, followed by weekly review and skills; the secondary level/theme breakdown
may stay collapsed. The pilot notice and tagline live in Settings.

On a touch device the panel uses a 960×540 reference resolution and at least 56px buttons. Widths below 1100 panel units
use the compact rail, heights below 600 the short spacing. The device safe area is applied as padding of the panel root.
In the compact layout welcome choices stack (they stay in a row on short screens), and answer choices and tool buttons
take one column when two would be narrower than 240 units. Physical touch sizes and safe areas are not yet verified on a
device.

## Visual system

Five design styles (`look-calm`, `look-city`, `look-manga`, `look-neon`, `look-race`; all but Calm also carry
`look-poster`) are classes on the app root beside the colour theme class, so any style works with any of the ten themes.
Settings opens with the style cards, then the colour cards; both apply at once and are saved. Each style sets its own
fonts through `--font-text`, `--font-strong`, `--font-title` and `--font-display`.

Settings offers a text size of 100%, 115% or 130% (`text-100`, `text-115`, `text-130` on the app root), applied at once
and saved. It scales font sizes only, so every `font-size` in `Everyday.uss` uses an `--fs-*` variable. Controls must
wrap or scroll instead of clipping at 960x540 and 600x720. A compact window shorter than 600 widens the rail and hides
the brand there, so the host's story fits.

Themes share one structure: the theme scene fills the window, panels are 95% opaque with a thin light edge and a 20 px
radius, and one saturated accent marks the selected section and the main action. Today is one main panel (topic, plan,
time, Start) beside a large character, with progress and the theme of the week below. The rail has a direct "Оформление"
button and Subject cards show an illustrated cover with a character and differ by cover, icon, title and progress; in
Calm they stay neutral without a cover. Text never sits on an illustration without a solid surface, and backdrop tones
are generated to keep secondary text at 4.5:1. Fonts by style: Calm and Race use Exo 2 and Inter; Anime city uses Rubik
and M PLUS Rounded; Manga uses Dela Gothic One and Fira Sans; Neon uses Tektur and Fira Sans. The companion in the rail
is 160 px, 112 px on compact widths.

The Today host (a person or the fox, never both) speaks in a bubble at the top of the scene; the bubble and the figure
show the next story. In a lesson, a mission, the result and the reading and word screens the only host stands in the
left rail with a name and a bubble above, so it stays visible while the task scrolls and controls never shift. Pressing
it shows another story. The fox props ignore the pointer. Use one accent per theme; pair semantic colors with an icon or
text. Enabled body text and control labels must meet a measured contrast ratio of at least 4.5:1 in every theme. Choice
feedback uses `✓` for the correct option and `×` for a selected incorrect option; matching uses `✓` for a found pair and
a brief `×` for a mismatch. These cues remain distinct without color. Do not cover the screen in bright red when an
answer is wrong. Typography hierarchy: headings 24–30, body text 16–20 and English dialogue 20–26 logical px; verify
actual DPI scaling and `PanelSettings`. Provide adequate touch targets and contrast, and ensure English apostrophes and
Cyrillic are legible. Optional animations may last 120–220 ms but must not delay input. Explain why disabled buttons are
unavailable instead of simply hiding them.

## Interaction rules

- The rule card shows, in order, “Образец”, “Примеры”, the explanation and “Частая ошибка” as separate labels, in the
  lesson introduction, the topic preview and the in-exercise rule. An empty part is hidden with its heading; long cards
  scroll with the screen.
- Do not require confirmation for every correct answer, but allow time to read feedback. Enter checks an answer; the
  next Enter continues without submitting twice. Esc during an active lesson opens an exit confirmation with “Остаться”
  and “Выйти”; Escape closes the confirmation, and exit is unavailable while a save is pending. Focus moves to the
  active answer or next available action and remains in the visible area of the scrollable screen.
- On Progress, Escape returns to the section it was opened from. During an active multiple-choice exercise, top-row or
  keypad 1–4 select the correspondingly numbered visible choice; a key without a matching active choice does not submit
  an answer.
- Toggle, DropdownField, Foldout and scrollable screens show a 2px theme-accent border when focused. Scrollable screens
  participate in the keyboard tab order.
- When a topic lesson ends inside a Today plan, show a short note above the next card instead of a completion screen. A
  finished plan still has its own result screen, and focus goes to the button styled as primary.
- Word blocks are the usual way to answer (rules in “Word blocks before typing” in the GDD). A tap adds a block to the
  answer row and
  a tap on a placed block returns it; dragging inserts, moves or removes it, and the row is highlighted while it can
  accept the block.
  “Ввести с клавиатуры” and “Собрать из блоков” switch the current card. “Убрать последнее” and keyboard focus keep
  working without dragging.
- English answer fields turn off autocorrection and ask for a Latin keyboard. On a touch keyboard the screen is lifted
  above it
  and the back header and secondary actions are hidden, so the question and Check stay visible.
- “Найдите ошибку” shows the faulty sentence as tiles. A tap or Enter on a tile marks it and opens a field named after
  that word;
  Check stays disabled until a word is marked. Feedback shows the learner's sentence beside the correct one.
- “Вставьте слова в текст” shows the text with numbered gaps, a row of gap buttons and the shared word bank. The marked
  gap is highlighted
  in the text and in the row. A word fills it and moves the mark to the next empty gap; pressing a gap marks it and
  frees its word. Used
  words are disabled. Focus stays in the bank and moves to Check when every gap is filled.
- After a wrong typed or assembled answer, show “Ваш ответ” above the closest authored answer and underline the
  differing words in both.
- After a multiple-choice submission, show `✓` on the correct option and `×` on the selected incorrect option. In
  matching, show `✓` on a found pair and `×` briefly on a mismatch; symbols supplement, rather than depend on, theme
  colors.
- Show one primary button per screen. Do not display all statistics and filters at once. Phrase entry must support
  paste, deletion, a standard apostrophe and keyboard input.
- Lessons and dialogue are not voiced. A transcript belongs to the Reading channel and does not count as listening.
- Reveal hints progressively: meaning → first word → word bank → exact answer model. Hints are unlimited and
  penalty-free; the current answer is marked assisted before revealing a hint, even if the learner closes it.
- For typed recall, accept only a normalized authored alternative. For a possible typo, invite the learner to compare it
  with the example without a red cross or recall/mastery credit. Route an unknown dialogue or real-world response to
  self-check with authored model examples, without changing the learning profile or assessing grammar. For the
  explicitly mapped v2 pilot, an optional “Сохранить отметку о самопроверке” action may be offered; show confirmation
  only after the save succeeds, not as an answer assessment. `SelfReported` does not change mastery or scheduling.
- After a manual micro-lesson, the learner may rate difficulty; this is a preference, not learning evidence. “Легко”
  offers typed cold recall of the last already-recorded card; only a correct independent answer adds recall. “Сложно”
  may suggest a neighbouring level after repeated ratings, but the route changes only if the learner chooses.
  “Пропустить тему” returns from manual practice to the catalog without recording the current exercise.
- The Today budget limits active lesson time, not answer time. After saving an answer or skipping the current step,
  offer to stop; continuing opens the next step, while exiting preserves the option to resume the plan.
- Result: show the topics and steps in the finite plan, confirm can-do only for independently confirmed typed recall,
  and offer one neutral suggestion. Distinct new authored vocabulary pairs from the session may be selected and added to
  My Words with one optional action; adding them is not learning evidence. Completion and skips are not mastery; the
  learner may finish the lesson or start a new five-minute plan.
- Interruption: no confirmation is needed if the save succeeds; offer “Продолжить с шага N.” If saving fails, retain the
  pending state and a clear message without resetting the session; retry only the write. On OS shutdown, restore the
  latest saved checkpoint and do not count an unsaved answer. Do not apply an incompatible plan version or unavailable
  step: show a warning, preserve the profile and offer an explicit discard of the old plan; start a new Today plan only
  after the discard saves successfully. If discard fails, keep the original save and allow retry.

The mission screen is embedded in the Today/ReviewOnly plan. It shows the goal and role in Russian, repeats the NPC role
beside each English line, keeps a scrollable history of authored lines, and offers a typed response, hint and skip. The
history never stores free-form learner text: a known response shows the matching authored example, an unknown response a
neutral self-check marker, and a skip an explicit skip marker. Only an exact normalized answer selects an intent
transition; an unknown phrase receives authored alternatives and follows the fallback without a red incorrect state.
Revealing a hint or answer example marks the current response as assisted. Learners may repeat the current short line as
often as they like; audio practice has no punitive timer. Recording is offered by one “Потренировать произношение”
action, both on a model card and in the mission; it opens the recorder with a short note that there is no score and
nothing is saved, and playback and delete appear only once a recording exists. Moving to another card or line closes the
recorder. They may optionally record a repetition and play it locally at normal or slow speed; the temporary recording
can be deleted and is only for self-check, with no automated assessment, mastery or learning evidence. Learners may also
formulate a response first, then reveal one authored example and compare it with their temporary recording. Without a
microphone, typed responses, a model to read, skip and exit remain available.

The mission has a separate Completed/Exited result with no can-do or mastery claim. A response, skip or exit is saved
before the next state is shown; on failure, retry the same checkpoint write. The result's close button clears the
checkpoint in both profile slots only after the save succeeds; if clearing fails, the result and retry remain available.

## States

Loading, Ready, Empty, Answered, Saving, SaveError, Paused, Completed, MicDenied and ContentUnavailable. Each state has
explanatory text and a clear action. Boot failures show a localized summary with retry or recovery actions; exception
details are logged and never displayed to learners. An empty personal list explains that it is optional and may remain
empty. After 14 complete days without a saved, assessable attempt, suggest five minutes as the default; keep other
options and starting without a limit available. Request microphone permission only when Record is first selected; never
require it. Do not retain a recording without an explicit user action.

## Interface verification

Check a real desktop at 1280×720 and 1920×1080 with 125–150% scaling. The app is landscape-only; if an Android phone is
in scope, check both landscape orientations and touch on a real device. Physical-device safe areas and touch remain
unverified until that check is run. All dialogue must fit or scroll without hiding the primary button; exit-confirmation
actions wrap to the next line on narrow screens. Exercises must be keyboard-accessible; focus returns to the field or
next available action, and the focused control scrolls into view. Check contrast and long Russian strings for clipped
actions. Do not create custom controls without a specific need.