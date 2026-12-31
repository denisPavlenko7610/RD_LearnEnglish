# Season plan

Decided on 29 December 2026 (LE-488). This plan covers all 145 course topics; the rules of the format stay in "Story topics" in [02_GDD.md](02_GDD.md).

## Rules of the plan

- An episode has one **main** topic, stored in `practiceUnitId`: its cards open after the episode. **Support** topics only lend words and
  phrases to the scenes; the episode does not link to them.
- A topic belongs to one season at most and never to a season below its level.
- Joining a season moves nothing. The topic keeps its ID, exercises, place in the course, progress and reviews, and stays in the plain list.
  Finishing an episode does not complete a topic.
- A plain topic has no episode. It is a full topic, not a lower tier, and is never locked behind a season.
- Four main topics are still short (8-12 exercises): `a2.ask-directions`, `a2.shop-for-items`, `a2.missing-keys` and
  `a2.neighbourhood-picnic`. They fit the plot and give a shorter practice after the episode until they grow.
- An episode title below is a plot turn for the author. A season task may change the turn, but a change of a main topic is made here first.
- The lead is the character who carries the question. Leads outside the current speaker list need an entry in `AdventureNode.Speakers` and
  `ADVENTURE_SPEAKERS`; hosts without large art appear with their existing portrait.
- A season stores its `lead` and `cover`. The cover is one of the ten city scenes in `Art/Scenes`, one per season, with the lead
  character in front. The shelf in Practice has ten places, as many as this plan has seasons.
- Season numbers are labels. Write the seasons in the order of the table, from A1 to B2.

## Seasons

| Season | Title | Task | Level | Lead | Cover | Question |
|---|---|---|---|---|---|---|
| S0 | Station Aurora | done | A1 | Nora | `midnight` | Who emptied the station, and how did the learner get here? |
| S1 | The house with one extra room | LE-489 | A1 | Vera | `ember` | Who built the room that is not on the plan, and why are its notes addressed to the learner? |
| S6 | The valley without wind | LE-494 | A1-A2 | Aravind | `meadow` | Why did the wind stop, and what do the plants repeat? |
| S2 | The train outside the timetable | LE-490 | A2 | Arsen | `dusk` | Where does the train stop, and why do the passengers know the learner? |
| S4 | The sleep laboratory | LE-492 | A2 | Jun | `lavender` | Why do five volunteers see the same dream? |
| S5 | The market of lost things | LE-493 | A2 | Mark | `sunrise` | What did the learner lose, and who is selling it? |
| S3 | First shift at mission control | LE-491 | A2-B1 | Zoya | `ocean` | Who answers from a ship that was lost forty years ago? |
| S7 | The message from next Tuesday | LE-495 | B1 | Rin | `sky` | Who sends the messages, and can the learner change what they say? |
| S8 | The unfinished film | LE-496 | B1 | Kai | `daylight` | What happens in the scene that the director left to the learner? |
| S9 | The report with two endings | LE-522 | B2 | Nora | `forest` | Which of two signed reports about a vanished invention is true? |

## Episodes

S0 is finished and keeps its links; it reuses three topics across six episodes.

| Episode | Plot turn | Main topic | Support topics |
|---|---|---|---|
| S0.1 | Finished | `a1.ordering-food` | - |
| S0.2 | Finished | `a1.food-shopping` | - |
| S0.3 | Finished | `a1.food-shopping` | - |
| S0.4 | Finished | `a0.coffee` | - |
| S0.5 | Finished | `a1.food-shopping` | - |
| S0.6 | Finished | `a1.ordering-food` | - |
| S1.1 | A key lies where the plan shows a wall | `a0.where-things` | `a1.question-words` |
| S1.2 | The rooms are counted: one too many | `a1.room-viewing` | `a0.numbers` |
| S1.3 | A note asks for four ordinary things | `a1.home-essentials` | - |
| S1.4 | The portraits show one family, and one frame is empty | `a1.family-people` | `a0.family` |
| S1.5 | The lights are switched on in the order of the notes | `a1.everyday-phrasal` | - |
| S1.6 | The author of the notes introduces themselves | `a1.introductions` | `a0.my-name`, `a0.hello` |
| S6.1 | The forecast has been the same for a year | `a1.weather-clothes` | - |
| S6.2 | Rain falls only over the greenhouse | `a1.rainy-walk` | - |
| S6.3 | The path follows leaves that turn towards a voice | `a1.getting-around` | - |
| S6.4 | The plants repeat what the gardener liked to do | `a1.weekend-hobbies` | - |
| S6.5 | The last windy day is put back in order | `a2.past` | `a2.last-weekend` |
| S6.6 | A meal outside waits for the first gust | `a2.neighbourhood-picnic` | - |
| S2.1 | A platform is announced that the station does not have | `a2.travel-changes` | `a1.bus-vocabulary` |
| S2.2 | A packed bag with the learner's name | `a2.packing` | - |
| S2.3 | A passenger asks to be picked up at a stop that is not there | `a2.everyday-phrasal` | `a1.public-transport-actions` |
| S2.4 | One suitcase is late by thirty years | `a2.delays-luggage` | - |
| S2.5 | Directions through a town with no name | `a2.ask-directions` | `a1.bus-stop` |
| S2.6 | The learner chooses where the train goes next | `a2.everyday-words` | - |
| S4.1 | The form already has the learner's answers | `a2.health-visit` | `a1.contact-details` |
| S4.2 | Five people wake up at the same minute | `a2.phrasal-morning` | `a1.routines` |
| S4.3 | The advice on the wall comes from the dream | `a2.health-advice` | `a1.health-basics` |
| S4.4 | One volunteer asks to move the last night | `a2.change-booking` | - |
| S4.5 | What each person was doing when the sound began | `a2.past-continuous` | - |
| S4.6 | The laboratory desk gives back the recording | `a2.service-desk` | - |
| S5.1 | The first stall sells an umbrella the learner knows | `a2.shop-for-items` | `a1.numbers-money` |
| S5.2 | Keys that fit no door in the city | `a2.missing-keys` | - |
| S5.3 | A price that is paid with a memory | `a2.word-choice` | - |
| S5.4 | A coat is returned, but its pocket is not empty | `a2.return-item` | `a1.shop-size` |
| S5.5 | A parcel sent to the learner years ago | `a2.delivery-update` | - |
| S5.6 | The last stall asks for an exact description | `a2.word-use` | - |
| S3.1 | A routine status check gets an extra answer | `a2.progress-update` | `a1.workplace` |
| S3.2 | The voice is unclear and must be asked again | `a2.conversation` | `a2.ask-to-repeat` |
| S3.3 | A call to the only person who remembers the ship | `a2.forms-and-changes` | `a2.phone-calls` |
| S3.4 | The shift reports what is done and what is not | `b1.daily-standup` | - |
| S3.5 | The ship has air until midnight, by its own clock | `b1.word-deadlines` | `b1.negotiate-deadline` |
| S3.6 | The learner passes on the last message | `b1.reported-update` | `b1.messages`, `a1.work-messages` |
| S7.1 | The phone is checked and works perfectly | `b1.troubleshooting` | `a2.technical-help` |
| S7.2 | A video call shows the room a week later | `b1.video-support` | `a2.video-calls` |
| S7.3 | If the learner does nothing, the message comes true | `b1.conditions` | - |
| S7.4 | A meeting is called off before it is set up | `b1.phrasal-arrangements` | `a2.reschedule-meeting` |
| S7.5 | The sender explains the reason | `b1.explain-reasons` | - |
| S7.6 | A way to answer last Tuesday | `b1.propose-solutions` | - |
| S8.1 | An invitation to a premiere that never took place | `b1.meet-new-people` | `a2.invitations` |
| S8.2 | What the studio used to be | `b1.used-to` | - |
| S8.3 | The crew tell what they have seen | `b1.share-experience` | `a2.experience` |
| S8.4 | Two versions of the same scene | `b1.share-opinion` | - |
| S8.5 | The actors do not agree on the ending | `b1.disagree-politely` | - |
| S8.6 | The learner defends the last scene | `b1.support-a-point` | - |
| S9.1 | Two reports, one date, both signed by the learner | `b2.evidence` | `b2.word-evidence` |
| S9.2 | Witnesses are quoted, but not word for word | `b2.reporting` | - |
| S9.3 | Every report rests on one assumption | `b2.everyday-words` | - |
| S9.4 | What would have happened if the door had been locked | `b2.hypotheses` | - |
| S9.5 | The museum defends the wrong version | `b2.disagree-with-evidence` | `b2.everyday-expressions` |
| S9.6 | The learner signs a third report | `b2.decisions` | `b2.idioms` |

## All topics

85 topics join a season and 60 stay plain. Reasons for a plain topic: **work practice**, a work or technology topic whose value is a real
message, call or document rather than a plot; 
**enough coverage**, its language is close to a topic that already has an episode; **optional preview**, C1.

| Topic | Level | Place |
|---|---|---|
| `a0.hello` | A0 | S1.6 support |
| `a0.my-name` | A0 | S1.6 support |
| `a0.coffee` | A0 | S0.4 main |
| `a0.numbers` | A0 | S1.2 support |
| `a0.family` | A0 | S1.4 support |
| `a0.days` | A0 | Plain: enough coverage |
| `a0.where-things` | A0 | S1.1 main |
| `a1.introductions` | A1 | S1.6 main |
| `a1.numbers-money` | A1 | S5.1 support |
| `a1.question-words` | A1 | S1.1 support |
| `a1.routines` | A1 | S4.2 support |
| `a1.services` | A1 | Plain: enough coverage |
| `a1.bus-stop` | A1 | S2.5 support |
| `a1.bus-vocabulary` | A1 | S2.1 support |
| `a1.public-transport-actions` | A1 | S2.3 support |
| `a1.shop-size` | A1 | S5.4 support |
| `a1.opening-hours` | A1 | Plain: enough coverage |
| `a1.dates-and-days` | A1 | Plain: enough coverage |
| `a1.room-viewing` | A1 | S1.2 main |
| `a1.contact-details` | A1 | S4.1 support |
| `a1.health-basics` | A1 | S4.3 support |
| `a1.meet-up` | A1 | Plain: enough coverage |
| `a1.weekend-hobbies` | A1 | S6.4 main |
| `a1.weather-clothes` | A1 | S6.1 main |
| `a1.everyday-words` | A1 | Plain: enough coverage |
| `a1.family-people` | A1 | S1.4 main |
| `a1.everyday-expressions` | A1 | Plain: enough coverage |
| `a1.everyday-phrasal` | A1 | S1.5 main |
| `a1.home-essentials` | A1 | S1.3 main |
| `a1.ordering-food` | A1 | S0.1, S0.6 main |
| `a1.food-shopping` | A1 | S0.2, S0.3, S0.5 main |
| `a1.getting-around` | A1 | S6.3 main |
| `a1.workplace` | A1 | S3.1 support |
| `a1.work-messages` | A1 | S3.6 support |
| `a1.classroom` | A1 | Plain: work practice |
| `a1.rainy-walk` | A1 | S6.2 main |
| `a2.past` | A2 | S6.5 main |
| `a2.last-weekend` | A2 | S6.5 support |
| `a2.past-continuous` | A2 | S4.5 main |
| `a2.plans` | A2 | Plain: enough coverage |
| `a2.invitations` | A2 | S8.1 support |
| `a2.experience` | A2 | S8.3 support |
| `a2.word-use` | A2 | S5.6 main |
| `a2.conversation` | A2 | S3.2 main |
| `a2.ask-to-repeat` | A2 | S3.2 support |
| `a2.agree-on-time` | A2 | Plain: enough coverage |
| `a2.reschedule-meeting` | A2 | S7.4 support |
| `a2.tell-what-happened` | A2 | Plain: work practice |
| `a2.explain-problem` | A2 | Plain: work practice |
| `a2.progress-update` | A2 | S3.1 main |
| `a2.word-choice` | A2 | S5.3 main |
| `a2.choosing-flat` | A2 | Plain: enough coverage |
| `a2.phrasal-morning` | A2 | S4.2 main |
| `a2.delivery-update` | A2 | S5.5 main |
| `a2.change-booking` | A2 | S4.4 main |
| `a2.return-item` | A2 | S5.4 main |
| `a2.during-outage` | A2 | Plain: work practice |
| `a2.packing` | A2 | S2.2 main |
| `a2.delays-luggage` | A2 | S2.4 main |
| `a2.technical-help` | A2 | S7.1 support |
| `a2.video-calls` | A2 | S7.2 support |
| `a2.everyday-words` | A2 | S2.6 main |
| `a2.everyday-expressions` | A2 | Plain: enough coverage |
| `a2.everyday-phrasal` | A2 | S2.3 main |
| `a2.health-visit` | A2 | S4.1 main |
| `a2.health-advice` | A2 | S4.3 main |
| `a2.service-desk` | A2 | S4.6 main |
| `a2.forms-and-changes` | A2 | S3.3 main |
| `a2.travel-changes` | A2 | S2.1 main |
| `a2.shop-for-items` | A2 | S5.1 main |
| `a2.ask-directions` | A2 | S2.5 main |
| `a2.phone-calls` | A2 | S3.3 support |
| `a2.missing-keys` | A2 | S5.2 main |
| `a2.neighbourhood-picnic` | A2 | S6.6 main |
| `b1.duration` | B1 | Plain: work practice |
| `b1.conditions` | B1 | S7.3 main |
| `b1.messages` | B1 | S3.6 support |
| `b1.phrasal-actions` | B1 | Plain: enough coverage |
| `b1.phrasal-work` | B1 | Plain: work practice |
| `b1.collocations` | B1 | Plain: work practice |
| `b1.word-deadlines` | B1 | S3.5 main |
| `b1.phrasal-arrangements` | B1 | S7.4 main |
| `b1.project-brief` | B1 | Plain: work practice |
| `b1.reported-update` | B1 | S3.6 main |
| `b1.used-to` | B1 | S8.2 main |
| `b1.travel-repair` | B1 | Plain: enough coverage |
| `b1.video-support` | B1 | S7.2 main |
| `b1.troubleshooting` | B1 | S7.1 main |
| `b1.clarify-requirements` | B1 | Plain: work practice |
| `b1.propose-solutions` | B1 | S7.6 main |
| `b1.daily-standup` | B1 | S3.4 main |
| `b1.learning-progress` | B1 | Plain: work practice |
| `b1.everyday-words` | B1 | Plain: enough coverage |
| `b1.everyday-expressions` | B1 | Plain: work practice |
| `b1.everyday-phrasal` | B1 | Plain: work practice |
| `b1.meet-new-people` | B1 | S8.1 main |
| `b1.return-refund` | B1 | Plain: enough coverage |
| `b1.household-repair` | B1 | Plain: enough coverage |
| `b1.cv-profile` | B1 | Plain: work practice |
| `b1.work-experience` | B1 | Plain: work practice |
| `b1.work-requirements` | B1 | Plain: work practice |
| `b1.negotiate-deadline` | B1 | S3.5 support |
| `b1.share-opinion` | B1 | S8.4 main |
| `b1.support-a-point` | B1 | S8.6 main |
| `b1.express-concerns` | B1 | Plain: enough coverage |
| `b1.neighbour-surprise-day` | B1 | Plain: enough coverage |
| `b1.neighbour-project` | B1 | Plain: enough coverage |
| `b2.hypotheses` | B2 | S9.4 main |
| `b2.decisions` | B2 | S9.6 main |
| `b2.reporting` | B2 | S9.2 main |
| `b2.idioms` | B2 | S9.6 support |
| `b2.proverbs` | B2 | Plain: enough coverage |
| `b2.word-evidence` | B2 | S9.1 support |
| `b2.phrasal-followup` | B2 | Plain: work practice |
| `b2.project-risk` | B2 | Plain: work practice |
| `b2.negotiation` | B2 | Plain: work practice |
| `b2.evidence` | B2 | S9.1 main |
| `b2.meeting-actions` | B2 | Plain: work practice |
| `b2.professional-correspondence` | B2 | Plain: work practice |
| `b2.presentation-brief` | B2 | Plain: work practice |
| `b2.everyday-words` | B2 | S9.3 main |
| `b2.everyday-expressions` | B2 | S9.5 support |
| `b2.everyday-phrasal` | B2 | Plain: work practice |
| `b2.bug-report` | B2 | Plain: work practice |
| `b2.architecture-options` | B2 | Plain: work practice |
| `b2.negotiate-compromise` | B2 | Plain: work practice |
| `b2.write-clear-email` | B2 | Plain: work practice |
| `b2.summarize-discussion` | B2 | Plain: work practice |
| `b2.weigh-trade-offs` | B2 | Plain: work practice |
| `b2.code-review-feedback` | B2 | Plain: work practice |
| `b2.write-procedure` | B2 | Plain: work practice |
| `b2.follow-complex-instructions` | B2 | Plain: work practice |
| `b2.meeting-follow-up` | B2 | Plain: work practice |
| `b2.disagree-with-evidence` | B2 | S9.5 main |
| `b2.lunch-space` | B2 | Plain: enough coverage |
| `c1.precision` | C1 | Plain: optional preview |
| `c1.emphasis` | C1 | Plain: optional preview |
| `c1.synthesis` | C1 | Plain: optional preview |
| `c1.everyday-words` | C1 | Plain: optional preview |
| `c1.everyday-expressions` | C1 | Plain: optional preview |
| `c1.everyday-phrasal` | C1 | Plain: optional preview |
| `b1.explain-reasons` | B1 | S7.5 main |
| `b1.share-experience` | B1 | S8.3 main |
| `b1.disagree-politely` | B1 | S8.5 main |
| `b1.meeting-summary` | B1 | Plain: work practice |
