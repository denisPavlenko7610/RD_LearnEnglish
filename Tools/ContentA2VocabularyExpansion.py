from UnitKit import Kit


def extend_a2_lexical_targets(units):
    for unit in units:
        if unit['level'] != 'A2':
            continue
        kit = Kit(unit['id'], 1)
        for row in TARGETS[unit['id'].removeprefix('a2.')].strip().splitlines():
            term, meaning, first, second = row.split(' | ')
            kind = 'words'
            if term.startswith('E: '):
                kind, term = 'expressions', term[3:]
            elif term.startswith('P: '):
                kind, term = 'phrasal', term[3:]
            assert first.count('___') == second.count('___') == 1 and first != second, row
            entry = f'{term[0].upper() + term[1:]} — {meaning}.'
            first_example = first.replace('___', term)
            second_example = second.replace('___', term)
            kit.lex(term, meaning, kind, f'{first} ({meaning})', f'{second} ({meaning})',
                    f'{entry} {first_example[0].upper() + first_example[1:]}',
                    answers=SPELLINGS.get(term))
            kit.lexical[-1]['reviewContext']['explanation'] = (
                f'{entry} {second_example[0].upper() + second_example[1:]}')
        unit['exercises'].extend(kit.lexical)


SPELLINGS = {
    'organise': ['organise', 'organize'],
    'recognise': ['recognise', 'recognize'],
    'neighbourhood': ['neighbourhood', 'neighborhood'],
    'extension lead': ['extension lead', 'extension cord'],
    'stomach ache': ['stomach ache', 'stomachache'],
}

TARGETS = {
    'past': '''
unfortunately | к сожалению | ___, the last train had already left. | I wanted to call, but ___ my phone was dead.
accidentally | случайно, нечаянно | I ___ deleted the message instead of saving it. | We ___ took the wrong suitcase.
E: last month | в прошлом месяце | We moved here ___. | The museum was closed ___ for repairs.
E: the day before yesterday | позавчера | Today is Monday. I sent it on Saturday, ___. | The shop opened two days ago, ___.
E: a long time ago | давным-давно | That photo was taken ___, when I was a child. | The old bridge fell down ___.
E: make an excuse | придумать оправдание | I did not want to ___ for being late. | She did not ___; she just said sorry.
E: forget your keys | забыть свои ключи | Did you ___ when you left the flat? | It is easy to ___ when you are late.
E: get lost | заблудиться | We managed to ___ on the way back. | Take a map so you do not ___.
E: run to catch | побежать, чтобы успеть на транспорт | I had to ___ the last train. | We watched Ben ___ the bus.
E: change your mind | передумать | Did you ___ about taking the evening train? | You can ___ before you sign.
E: get home late | вернуться домой поздно | Did you ___ after the concert? | We often ___ when the last train is delayed.
fortunately | к счастью | ___, the driver waited for us. | I lost my wallet, but ___ someone found it.
E: the next day | на следующий день | We arrived on Friday and called her ___. | The rain stopped after dinner and we left ___.
''',
    'last-weekend': '''
exhibition | выставка | We went to a photo ___ at the library. | The museum opened a new ___ about trains.
market stall | торговая палатка | We bought postcards at a small ___. | The bread ___ opens at seven on Sundays.
guidebook | путеводитель | The ___ has a map of the old town. | We used a ___ to choose a short walk.
scenery | пейзаж, виды местности | We stopped to enjoy the mountain ___. | The lake ___ looks beautiful at sunset.
crowded | переполненный людьми | The market was too ___ to walk through quickly. | The museum was ___ on the free day.
peaceful | тихий, спокойный | The beach was ___ before the first boat arrived. | We found a ___ place by the river.
outdoors | на открытом воздухе | We spent most of Sunday ___. | The band played ___ in the park.
indoors | в помещении | We stayed ___ because it rained. | The event moved ___ when the wind got stronger.
E: take a walk | прогуляться пешком | We decided to ___ around the lake. | Do you want to ___ after lunch?
E: a day out | однодневная прогулка или поездка | We went to the coast for ___. | The science museum is great for ___.
E: have a picnic | устроить пикник | We found a place to ___ by the river. | Let's ___ in the park on Saturday.
E: have a look around | осмотреть место, погуляв по нему | We had an hour to ___ the old town. | Would you like to ___ before buying a ticket?
E: stay overnight | остаться на ночь | It was too late to drive, so we decided to ___. | Can we ___ at the campsite?
''',
    'past-continuous': '''
flash | вспышка света | A bright ___ lit up the garden. | I saw a ___ from a camera by the door.
footsteps | шаги, звук шагов | I heard ___ on the stairs while I was reading. | Heavy ___ were coming down the hall.
shadow | тень | A long ___ was moving across the wall. | I saw her ___ on the ground before she turned the corner.
alarm bell | звонок сигнализации | The ___ was ringing when we left the building. | Workers were testing the ___ when I arrived.
interrupt | перебить, прервать | I did not want to ___ while she was speaking. | A phone call can ___ a meeting.
in the middle of | посреди, в разгар | The lights went out ___ dinner. | She called ___ my driving lesson.
E: all of a sudden | совершенно внезапно | We were talking when, ___, the door opened. | ___, the music stopped.
E: without warning | без предупреждения | The lift stopped ___. | The radio went quiet ___.
E: while you were out | пока вас не было | A parcel arrived ___. | Nora called ___.
E: go quiet | затихнуть | The room began to ___ as the film started. | I heard the street ___ after the parade.
P: go off | сработать, зазвонить о сигнале | Did you hear the fire alarm ___? | I heard my alarm ___ at six.
P: look around | осмотреться вокруг | We stopped to ___ when we heard a shout. | She opened the door and began to ___.
P: die down | постепенно стихнуть о шуме или ветре | We waited for the wind to ___. | The neighbours were waiting for the noise to ___.
''',
    'plans': '''
time frame | отведённый период, временные рамки | What is the ___ for the three visits? | We offered them a two-week ___ to finish the work.
deadline | крайний срок | The ___ for applications is Tuesday. | Friday is the ___ for sending the report.
available date | свободная дата | Friday is the first ___ for a tour. | Is there an ___ in July?
provisional | предварительный, ещё не окончательный | We have a ___ date for the visit. | The dates are ___ until the venue confirms.
organise | организовать | Can you ___ the meeting for Thursday? | We need someone to ___ the staff trip.
schedule | расписание, график | The new ___ gives us a free afternoon. | Check the ___ for the time of the next meeting.
E: set a date | назначить дату | Let's ___ for the team lunch. | We must ___ before we book a room.
E: make time for | выделить время для | Can you ___ a chat this week? | Try to ___ a short walk every day.
E: keep the afternoon free | оставить вторую половину дня свободной | Please ___ for the workshop. | I can ___ if we need to meet.
E: pencil in | предварительно вписать в календарь | Let's ___ a meeting for Tuesday. | Can I ___ a call for half past three?
E: have plans | иметь планы, уже быть занятым | Do you ___ for Sunday? | We already ___ for tonight.
E: leave early | уйти пораньше | I need to ___ to catch the last bus. | Can we ___ if the meeting ends before four?
E: later this week | позже на этой неделе | I will send you the details ___. | Let's talk ___ when you are free.
''',
    'invitations': '''
invitation | приглашение | Thanks for the ___ to dinner. | I got an ___ to the opening night.
gathering | встреча, небольшое собрание | We are having a small ___ at my flat. | The club had a ___ for new members.
celebration | празднование | There is a ___ after the concert. | The office ___ starts at six.
barbecue | встреча с едой, приготовленной на гриле | We are having a ___ in the garden. | Bring a salad to the ___ on Sunday.
potluck | встреча, на которую каждый приносит блюдо | Everyone is bringing a dish to the ___. | We planned a ___ and offered to bring soup.
E: bring a friend | привести с собой друга | You can ___ to the opening. | Is it all right if I ___ to the picnic?
E: save me a seat | оставьте мне место | Please ___ near the front. | If you get there first, could you ___?
E: count me in | я участвую, рассчитывайте на меня | A walk on Sunday? ___! | If there is room on the team, ___.
E: maybe next time | возможно, в следующий раз | I have to work tonight. ___? | I cannot come on Saturday, but ___.
E: are you free | вы свободны | ___ on Friday evening? | ___ for lunch tomorrow?
E: see you there | увидимся на месте | The film starts at eight. ___! | I know the café. ___ at seven.
E: take a rain check | перенести приглашение на другой раз | I am busy tonight. Can I ___? | Thanks for asking, but I will ___ this time.
E: feel free to | можете смело, не стесняйтесь | ___ bring some snacks if you like. | ___ invite a friend.
''',
    'experience': '''
beginner | новичок | I joined a course for people like me: a complete ___. | The short route is fine for a ___.
abroad | за границей, за границу | Have you ever worked ___? | They moved ___ last year.
unusual | необычный | That was an ___ place to hold a meeting. | Have you ever tried an ___ kind of sport?
memorable | запоминающийся | We had a ___ evening at the concert. | It was one of my most ___ trips.
achieve | достичь цели или результата | What do you hope to ___ this year? | We worked hard to ___ our goal.
attempt | попытка | On my first ___, I forgot the last step. | Her second ___ went much better.
success | успех, удачное завершение | The event was a great ___. | They celebrated the ___ of the new course.
E: learn by doing | учиться на практике | In this workshop, you will ___. | I had no teacher, so I had to ___.
E: try something new | попробовать что-то новое | This weekend I want to ___. | She joined the club to ___.
E: over the years | за прошедшие годы | I have collected a lot of photos ___. | The club has moved several times ___.
E: not yet | пока нет | Have you sent it? ___, I am still checking it. | Have we met? ___, but I have heard about you.
E: one of my first | один из моих первых | This was ___ attempts at making bread. | That café was ___ stops on the trip.
E: for years | годами, на протяжении нескольких лет | We have known each other ___. | She has worked at the library ___.
''',
    'word-use': '''
E: do the dishes | вымыть посуду | I will ___ after dinner. | We take turns to ___ in our flat.
E: make a list | составить список | Let's ___ before we go shopping. | Can you ___ of the rooms we need to clean?
E: take notes | делать записи | I always ___ during a lesson. | Please ___ while the guide explains the rules.
E: keep a promise | сдержать обещание | It is important to ___ once you make it. | He came on Sunday to ___ he had made.
E: tell a joke | рассказать шутку | Ben likes to ___ at the end of dinner. | Can you ___ to make us laugh?
E: say goodbye | попрощаться | We went outside to ___ to our guests. | I forgot to ___ before I left.
E: do some exercise | немного позаниматься физическими упражнениями | I try to ___ before work. | Let's ___ in the park this afternoon.
E: make a mess | устроить беспорядок | Please do not ___ in the kitchen. | Wet shoes always ___ in the hall.
E: take a seat | присесть | Please ___ while I get the form. | You can ___ by the window.
E: have a chat | поболтать | We stopped to ___ with our neighbour. | Can we ___ after the meeting?
E: pay a visit | нанести визит | Let's ___ to Aunt May this weekend. | She went north to ___ to her old teacher.
''',
    'conversation': '''
meaning | значение слова или фразы | What is the ___ of this word? | I used the rest of the sentence to guess the ___.
pronounce | произносить | How do you ___ this street name? | Could you ___ your surname for me?
spell | произнести или написать по буквам | Please ___ your name for me. | I am not sure how to ___ the street name.
example | пример | Can you give me an ___? | The teacher wrote an ___ on the board.
main point | главная мысль | I understood the ___, but I missed the details. | Can you give me the ___ in one sentence?
detail | отдельная подробность | I remember every ___ of the story. | There is one ___ I forgot to mention.
E: start again | начать заново | I missed the beginning. Could you ___? | If the instructions are confusing, we can ___.
E: say that again | повторите сказанное | Could you ___ a little more slowly? | Sorry, can you ___? I missed the last word.
E: am I right | я прав, я правильно понял | The last bus is at nine, ___? | You need two copies, ___?
E: let me think | дайте подумать | ___ for a second before I answer. | What was the name? ___.
E: I mean | я имею в виду | We met on Thursday. Sorry, ___ Friday. | Take the left door. ___ the green one.
E: one at a time | по одному за раз | Please speak ___ so I can follow. | Ask your questions ___.
E: what does it stand for | что означает это сокращение | The sign says “WC”. ___? | The form uses “ID”. ___?
''',
    'progress-update': '''
checklist | контрольный список | Tick each item on the ___ when it is done. | Use the ___ to make sure everything is ready.
workload | объём работы, нагрузка | My ___ is heavier this week. | We agreed to share the ___ more evenly.
remaining | оставшийся | We have two ___ tasks. | Please check the ___ pages before Friday.
pending | ожидающий решения или выполнения | The request is still ___ with the manager. | I closed the old tickets, but two are still ___.
finished | законченный, готовый | Is the report ___ yet? | Send me the ___ version, please.
due date | дата сдачи | The ___ for this task is Monday. | We moved the ___ to the end of the month.
progress report | отчёт о ходе работы | I sent a short ___ to my manager. | The ___ says the first stage is complete.
status update | сообщение о текущем состоянии | Please give me a ___ before lunch. | I posted a ___ in the team chat.
E: ahead of schedule | с опережением графика | We completed the checks two days ___. | If we keep this speed, we will finish ___.
E: make progress | продвигаться в работе | We can ___ once we get the files. | Did you ___ on the draft yesterday?
E: send for approval | отправить на утверждение, пометка о шаге | I marked the draft “___” for my colleague. | The last step on the checklist says “___”.
E: ready for review | готовый к проверке | The new draft is ___. | Let me know when the figures are ___.
E: keep me posted | держите меня в курсе | Please ___ if the plan changes. | Could you ___ while I am away?
''',
    'word-choice': '''
budget | бюджет, допустимая сумма расходов | Our ___ for the trip is £300. | This room is too expensive for my ___.
second-hand | подержанный, бывший в употреблении | I bought a ___ desk to save money. | The shop sells ___ bikes that have been checked.
overpriced | с завышенной ценой | I think this small bag is ___ at £80. | The room looked nice, but it was ___.
reasonable | приемлемый, умеренный о цене | £10 seems like a ___ price for lunch. | We found a room at a ___ rate.
sale price | цена со скидкой | The ___ is £40 this week. | The tag shows the old price and the ___.
total cost | общая стоимость | What is the ___ including delivery? | The ___ of the trip was £200.
extra charge | дополнительная плата | There is an ___ for breakfast. | Can I choose a seat without an ___?
E: compare prices | сравнить цены | I always ___ before I buy a phone. | We went online to ___ for the same hotel.
E: stick to a budget | придерживаться бюджета | Make a list to help you ___. | It is hard to ___ when you eat out every day.
E: pay in cash | заплатить наличными | The card reader is broken. Can you ___? | I usually ___ at the market.
E: cost less | стоить дешевле | Will it ___ if I book online? | These tickets ___ on weekdays.
''',
    'choosing-flat': '''
housing costs | расходы на жильё | Our ___ went up after we moved. | Compare the ___ before you choose a flat.
unfurnished | без мебели | The ___ flat is cheaper, but it has no bed. | We chose an ___ room because we have our own furniture.
floor plan | план этажа или помещения | The advert includes a ___ with room sizes. | The ___ shows a door from the kitchen to the hall.
rental agreement | договор аренды | Read the ___ before you sign it. | The ___ says when the rent is due.
tenant | арендатор, жилец | The ___ pays the rent on the first of each month. | The owner is looking for a new ___.
top floor | верхний этаж | The ___ has the best view of the park. | We looked at a flat on the ___ of a three-storey building.
stairwell | лестничная клетка | We could hear footsteps in the ___. | There is a light above each landing in the ___.
neighbourhood | район, окрестности | There are several cafés in this ___. | We walked around the ___ before choosing a flat.
natural light | естественный свет | The large windows give the kitchen plenty of ___. | I want a place with enough ___ to grow plants.
storage space | место для хранения | Is there enough ___ for two bikes? | The bedroom has little ___ for winter clothes.
E: within walking distance | в пешей доступности | The station is ___ of the flat. | We want a place with shops ___.
E: bills included | коммунальные платежи включены | Does the advert say “___”? | The flat costs £900 a month, ___.
P: move in | въехать в жильё | When can we ___? | The room is clean and ready. You can ___ on Friday.
''',
    'phrasal-morning': '''
P: get out of bed | вылезти из постели | I could hear the alarm but did not want to ___. | He felt more awake after he managed to ___.
P: roll up | закатать, свернуть вверх | I need to ___ my sleeves before I wash the dishes. | It is getting warm. Shall I ___ my sleeves?
P: rinse out | прополоскать изнутри | Could you ___ the cup after breakfast? | Remember to ___ your bottle before you fill it.
P: tidy up | прибраться | I need to ___ before I go to work. | We should ___ after breakfast.
P: pack up | собрать вещи перед уходом | It is time to ___ and go home. | We had five minutes to ___ after the lesson.
P: go back | вернуться туда, откуда ушли | I left my phone at home and had to ___. | Can we ___ for my umbrella?
P: rush out | выбежать в спешке | I had to ___ before I could finish my coffee. | Did you have to ___ as soon as the taxi arrived?
P: warm up | разогреться перед нагрузкой | You should ___ before you run. | We took five minutes to ___ before the match.
E: comb your hair | расчесать волосы | There is a mirror if you need to ___. | You have time to ___ before the photo.
E: grab a bite | быстро перекусить | We can ___ before the train leaves. | Can we stop to ___ on the way to work?
E: walk the dog | выгулять собаку | I need to ___ before breakfast. | Can you ___ after work?
''',
    'delivery-update': '''
sender | отправитель | The ___ wrote the wrong address on the parcel. | The label gives the name of the ___.
recipient | получатель | The driver asked for the name of the ___. | If the ___ is out, leave a card.
delivery address | адрес доставки | Is this your correct ___? | I changed the ___ to my office.
delivery window | интервал времени доставки | The ___ is from noon to three. | I need to be home during the ___.
estimated arrival | предполагаемое время прибытия | The ___ is now 4:30 p.m. | The app changed the ___ to tomorrow morning.
parcel locker | постамат | My order is in a ___ near the station. | Scan the code to open the ___.
delivery note | накладная, сопроводительный лист доставки | Check the items on the ___ before you sign. | The driver left a ___ with the boxes.
safe place | безопасное место для оставления посылки | Leave the parcel in a ___ if nobody answers. | The shed is our usual ___ for deliveries.
resend | отправить повторно | Could you ___ the delivery code? | The shop agreed to ___ the order.
missing | пропавший, недостающий | One item is ___ from the box. | Report a ___ parcel to the shop.
E: leave at the door | оставить у двери | Choose “___” if you do not want the driver to ring. | I wrote “___” in the delivery instructions.
E: deliver in person | вручить лично | Please ___ because I need to sign for it. | The driver must ___ if the parcel contains documents.
E: in transit | в пути между пунктами доставки | The parcel is still ___. | The tracking page showed the order was ___.
''',
    'change-booking': '''
booking confirmation | подтверждение брони | I got a ___ by email last night. | Bring your ___ to show the new time.
booking date | дата бронирования, указанная в записи | The ___ on the form is 12 May. | Enter the ___ shown in your email.
amend | внести изменение | Could you ___ my booking? | You can ___ the reservation online.
cancellation fee | плата за отмену | Is there a ___ if I cancel today? | We paid a ___ when we moved the date.
fully booked | все места заняты | Saturday is ___. Can you come on Sunday? | The morning tour is ___, but there are two places at noon.
free slot | свободное время для записи | Do you have a ___ on Monday? | I can wait until the next ___.
waiting list | список ожидающих свободного места | Can I join the ___ for Saturday's tour? | A place opened up, so the clinic called someone on the ___.
same day | тот же день | Can you move the booking to a later time on the ___? | We asked for a reply by the end of the ___.
E: move it to Friday | перенести это на пятницу | Thursday is difficult for me. Could we ___? | If you cannot make Tuesday, let's ___.
E: make it earlier | перенести на более раннее время | Five is too late. Can we ___? | If the room is free at two, let's ___.
E: keep the original time | оставить прежнее время | Nothing else is free, so let's ___. | I'd prefer to ___ if both of you can still come.
E: put me on the list | внесите меня в список | If all the slots are taken, please ___. | Can you ___ in case a place becomes free?
E: suit you | подойти вам о времени | Would ten on Thursday ___? | Does the new time ___?
''',
    'return-item': '''
proof of purchase | документ, подтверждающий покупку | Bring a receipt or other ___. | The shop asked me to show ___ for the lamp.
original packaging | оригинальная упаковка | Put the headphones back in their ___. | The shop asked for the ___ as well as the receipt.
label | ярлык или этикетка | The washing instructions are on the ___. | I checked the ___ for the size.
loose | свободный, неплотно сидящий | These trousers are too ___ around the waist. | The shoes feel ___ even with thick socks.
tight | тесный, плотно сидящий | The sleeves are too ___ for me. | These boots feel ___ at the toes.
scratch | царапина | There is a deep ___ on the screen. | I found a ___ on the table when I opened the box.
defect | дефект, производственный недостаток | The shop replaced the lamp because of a ___. | The ___ stops the lid from closing.
store credit | сумма на покупки в том же магазине | They offered ___ instead of cash. | You can use the ___ on your next order with us.
refund policy | правила возврата денег | Check the ___ before sending the item back. | The ___ says you have thirty days.
E: return by post | вернуть покупку по почте | Does the shop allow customers to ___? | Choose “___” if you cannot get to a shop.
E: ask for a refund | попросить вернуть деньги | If the lamp is broken, I will ___. | You can ___ at the customer service desk.
E: stop working | перестать работать | Did the heater ___ as soon as you plugged it in? | The screen may ___ if the cable is loose.
E: in good condition | в хорошем состоянии | The box is torn, but the lamp is ___. | We only accept returns that are ___.
''',
    'during-outage': '''
outage | временное отключение услуги | There was an internet ___ yesterday. | The provider posted a message about the ___.
router | роутер | The lights on the ___ are off. | Move the ___ closer to your desk.
power socket | розетка | Plug the charger into the ___ by the door. | Is there a spare ___ near your desk?
extension lead | электрический удлинитель | The cable is too short, so I need an ___. | We used an ___ to reach the wall socket.
backup copy | резервная копия | Make a ___ before you change the file. | I got the document back from a ___.
offline | без подключения к сети | The app still works when I am ___. | The printer has been ___ since the power cut.
online again | снова в сети | Tell me when the router is ___. | We were ___ ten minutes after restarting the computer.
unplug | вынуть вилку из розетки | Could you ___ the lamp before you move it? | I had to ___ the heater to free a socket.
reconnect | снова подключить или подключиться | Can you ___ to the network? | Please ___ the cable you removed.
E: lose power | остаться без электропитания | Did the house ___ during the storm? | If we ___, the lamp will go out.
E: come back on | снова включиться о свете или питании | What time did the lights ___? | We waited for the electricity to ___.
E: save a copy | сохранить копию | Please ___ before editing the file. | I always ___ of the receipt on my phone.
P: plug in | подключить к розетке | Where can I ___ the charger? | We need to ___ the router before we test it.
''',
    'packing': '''
toiletries | предметы личной гигиены | Pack your ___ in a small bag. | I bought some ___, including soap and toothpaste.
adapter | переходник | We need an ___ for the plugs in this country. | Put the travel ___ next to the charger.
water bottle | бутылка для воды | Fill your ___ before the walk. | I left my ___ in the side pocket.
hand luggage | ручная кладь | Can I take this small bag as ___? | Keep your medicine in your ___.
luggage tag | багажная бирка | Write your phone number on your ___. | The ___ makes it easy to spot my bag.
packing list | список вещей для поездки | Make a ___ before you open the suitcase. | I forgot my towel because it was not on the ___.
lightweight | лёгкий по весу | Take a ___ jacket you can fold up. | I want a ___ bag for day trips.
waterproof | непромокаемый | A ___ bag will keep the papers dry. | I bought a ___ coat for the trip.
fold | сложить, согнуть | ___ your shirts before putting them in the bag. | Can you ___ this map so it fits in the pocket?
weigh | взвесить | Please ___ the suitcase before we leave. | The airline will ___ your bag at the desk.
E: pack light | взять минимум вещей | We will walk a lot, so try to ___. | I always ___ for a weekend trip.
E: take up space | занимать место | These boots ___ in my bag. | Thick towels ___, so I bring a small one.
E: leave room for | оставить место для | ___ a coat in your suitcase. | We need to ___ the souvenirs.
''',
    'delays-luggage': '''
airline | авиакомпания | Which ___ operates this flight? | The ___ sent me a text about the delay.
baggage belt | багажная лента | Our bags have not reached the ___ yet. | The screen says to go to ___ number five.
checked bag | сумка, сданная в багаж | My jacket is in my ___. | You can take one ___ of up to twenty kilos.
cabin bag | небольшая сумка для салона самолёта | Put your ___ under the seat in front. | Does the ticket include a ___?
claim form | бланк заявления о возмещении или розыске | The agent gave me a ___ for the missing bag. | Please give the date of the flight on the ___.
overnight delay | задержка до следующего дня | The ___ meant we needed a hotel room. | We asked where we could sleep during the ___.
final call | последнее объявление о посадке | They are making the ___ for our flight. | We arrived at the gate just after the ___.
E: board the plane | сесть в самолёт | Passengers in row ten can ___ now. | Show your pass before you ___.
E: report a missing bag | заявить о пропаже сумки | Where can I ___? | I went to the airline desk to ___.
E: miss a connection | не успеть на стыковочный рейс | I will ___ if we land any later. | What should I do if I ___?
E: go through security | пройти досмотр | We need to ___ before we reach the gate. | Allow extra time to ___ at busy airports.
departure lounge | зал ожидания перед вылетом | We waited in the ___ until the gate opened. | There are shops in the ___ after security.
P: hold up | задержать, замедлить | Bad weather may ___ flights this evening. | A problem with the door could ___ our flight.
''',
    'technical-help': '''
browser | браузер | Open the link in your ___. | My ___ shows a warning when I open that page.
tab | вкладка браузера | Open the help page in a new ___. | Close the ___ with the old form.
icon | значок | Tap the bell ___ to check for messages. | The small lock ___ is beside the address.
drop-down list | раскрывающийся список | Choose your language from the ___. | Click the arrow to open the ___.
file name | имя файла | Change the ___ before you send the document. | Use today's date in the ___.
attachment | вложение к сообщению | I cannot open the ___ in your email. | The message has a photo as an ___.
checkbox | флажок для выбора пункта | Tick the ___ beside your answer. | Leave the second ___ empty.
verification code | код подтверждения | Enter the ___ from the text message. | Can I get my ___ by email instead?
reset | сбросить, восстановить исходное состояние | I need to ___ my password. | Press this button to ___ the settings.
install | установить программу | Where can I ___ the app? | You need to ___ the new version before using it.
E: open a file | открыть файл | Click here to ___ from your computer. | Which app should I use to ___ like this?
E: attach a document | прикрепить документ | Where can I ___ to this email? | Please ___ that shows your address.
P: log out | выйти из учётной записи | Remember to ___ on a shared computer. | Where do I click to ___?
''',
    'video-calls': '''
headset | гарнитура с микрофоном | My ___ has a microphone on the left. | Try using a ___ so the microphone is closer to your mouth.
webcam | веб-камера | My ___ is pointing at the ceiling. | The laptop does not have a built-in ___.
background noise | фоновый шум | I hear a lot of ___ from the street. | Can you close the door to reduce the ___?
meeting link | ссылка на встречу | Could you send me the ___ again? | Click on the ___ when you are ready to join.
screen sharing | демонстрация экрана | I will stop ___ so you can present. | Turn on ___ to show us the chart.
chat box | поле чата | Please type the address in the ___. | I put my question in the ___.
video feed | изображение с камеры в видеозвонке | Your ___ is frozen, but your voice is clear. | The app showed my ___ upside down.
E: can you hear me | вы меня слышите | I changed microphones. ___ now? | ___ at the back of the room?
E: you are on mute | у вас выключен микрофон | We can see you speaking, but ___. | Click the microphone button. ___.
E: share your screen | показать свой экран | Can you ___ so I can see the error? | It is easier to explain if you ___.
E: join the call | подключиться к звонку | Click the green button to ___. | Maya will ___ when she gets back.
E: leave the call | выйти из звонка | I need to ___ at half past three. | Click the red button to ___ when we finish.
P: cut out | пропадать на короткое время о звуке | The sound may ___ if you move away from the router. | Did my voice ___ just then?
''',
    'everyday-words': '''
allow | разрешать | Does the library ___ visitors to bring water? | They do not ___ bikes inside the hall.
consider | обдумать, рассмотреть | I will ___ your idea before I decide. | Would you ___ working on Saturday instead?
belong | принадлежать | Does this bag ___ to you? | These keys ___ to my neighbour.
depend | зависеть | The price will ___ on the day you choose. | Our plans ___ on the weather.
expect | ожидать, рассчитывать | I ___ the bus to arrive at eight. | Do you ___ many guests this evening?
manage | суметь справиться | Did you ___ to fix the shelf? | We should ___ to finish before six.
offer | предлагать | We can ___ you a room upstairs. | Did they ___ to help with the move?
promise | обещать | Can you ___ to be here at ten? | I cannot ___ that the parcel will arrive today.
recognise | узнать по внешности или звуку | I did not ___ her with short hair. | Did you ___ my voice straight away?
seem | казаться | You ___ tired today. | These instructions ___ easy to follow.
recommend | порекомендовать | Can you ___ a quiet café near the station? | I would ___ the shorter route for your first visit.
''',
    'everyday-expressions': '''
E: at least | как минимум | We need ___ six chairs. | Leave ___ an hour for the journey.
E: no wonder | неудивительно | You walked ten kilometres. ___ you are tired. | The window is open. ___ it is cold.
E: by all means | конечно, пожалуйста в ответ на просьбу | May I open the window? ___! | If you want to bring your own lunch, ___ do.
E: just in case | на всякий случай | Take an umbrella ___. | I saved a second copy ___.
E: for now | пока, на данный момент | The old table is fine ___. | We can leave the boxes here ___.
E: once in a while | время от времени | We eat out ___, but usually cook at home. | I still call my old teacher ___.
E: on second thoughts | поразмыслив, я передумал | I will have tea. No, ___, coffee please. | I was going to walk, but ___ I will take the bus.
E: never mind | ничего страшного, неважно | Did the café close? ___, we can go tomorrow. | I forgot your book. ___, I already have a copy.
E: that reminds me | это напомнило мне | You mentioned the station. ___, I need to buy a ticket. | You said Maria called? ___, I owe her a reply.
E: to be on the safe side | для верности, чтобы подстраховаться | We left half an hour early ___. | Bring your passport ___.
E: in a minute | через минуту, очень скоро | I will be with you ___. | The film starts ___. Let's go in.
''',
    'everyday-phrasal': '''
P: look up | посмотреть в справочнике или поиске | I will ___ the word in a dictionary. | Can you ___ the opening hours online?
P: hand out | раздать людям | Can you ___ the maps to everyone? | The speaker will ___ copies after the talk.
P: take out | вынести, удалить из помещения | Could you ___ the rubbish before dinner? | We had to ___ the old carpet before painting.
P: put back | положить обратно | Please ___ the map when you finish. | Can you ___ the chairs after the meeting?
P: come over | зайти к кому-то домой | Can you ___ for coffee on Sunday? | A friend will ___ to help me move the table.
P: come across | случайно найти, наткнуться | You might ___ some old photos in that drawer. | I often ___ new expressions when I read.
P: go over | повторно проверить или просмотреть | Let's ___ the figures before we send them. | Could you ___ these instructions with me?
P: put up | разместить, повесить | Can you ___ the notice on the board? | We need to ___ a sign near the door.
P: get along | ладить | Do you ___ with your new neighbour? | They work together and ___ well.
P: stay up | не ложиться спать допоздна | I want to ___ to watch the end of the match. | Do you usually ___ on Friday nights?
P: work out | тренироваться | I try to ___ three times a week. | There is a gym where guests can ___.
''',
    'health-visit': '''
clinic | клиника, амбулаторный центр | I called the ___ to book a visit. | The ___ is opposite the pharmacy.
reception desk | стойка регистрации | Give your name at the ___. | The ___ is just inside the main door.
patient | пациент | The doctor will see the next ___ now. | A nurse showed the ___ to a room.
temperature | температура тела | The nurse took my ___. | My ___ went down last night.
thermometer | термометр | Where is the ___? I want to check my temperature. | The digital ___ says 37.2.
dizziness | головокружение | I mentioned the ___ at my appointment. | The doctor asked when the ___ had started.
toothache | зубная боль | I called the dentist because of a ___. | My ___ gets worse when I drink something cold.
stomach ache | боль в животе | I went home early with a ___. | The nurse asked when the ___ had started.
swelling | отёк | There is some ___ around my ankle. | The doctor asked whether the ___ had got worse.
test results | результаты анализов или обследования | The clinic will send my ___ next week. | I made another appointment to discuss the ___.
E: see a doctor | обратиться к врачу | I need to ___ about this cough. | Is it possible to ___ this afternoon?
''',
    'health-advice': '''
energy level | уровень энергии, бодрости | My ___ is lowest after lunch. | I kept a note of my ___ at different times of day.
tiredness | усталость | I wrote down when the ___ started. | I mentioned the ___ to the doctor.
sugary drinks | напитки с большим количеством сахара | I usually choose water rather than ___. | The café has unsweetened tea as well as ___.
balanced diet | сбалансированное питание | Our class discussed what a ___ looks like. | The article gives examples of meals for a ___.
sleep routine | привычный режим сна | I am trying to get back to my usual ___. | My ___ often changes when I travel.
portion | порция еды | The menu includes a small ___ of fruit. | I put one ___ of rice on each plate.
stretch | потянуться, размять мышцы | I like to ___ after sitting for a long time. | Take a moment to ___ before you stand up.
E: a little at a time | понемногу, небольшими порциями | I am getting back to exercise ___. | Add more walking to your routine ___.
E: take it easy | поберечь себя, снизить нагрузку | After the long trip, I want to ___ for a day. | You look tired. Why not ___ this evening?
E: get enough sleep | достаточно спать | It is hard to ___ when the street is noisy. | I try to ___ before a long day at work.
E: go for a swim | сходить поплавать | Would you like to ___ after work? | I usually ___ on Saturday mornings.
E: eat regularly | питаться регулярно | When I travel, it is hard to ___. | A lunch break helps me ___.
P: cut down on | сократить количество потребляемого | I want to ___ coffee in the evenings. | We are trying to ___ sugary drinks.
''',
    'service-desk': '''
complaint | жалоба | I would like to make a ___ about the service. | The manager replied to my ___.
response | ответ на обращение | We still have not received a ___ to our email. | The ___ arrived two days later.
service counter | стойка обслуживания | Ask for help at the ___. | The ___ is next to the entrance.
opening times | часы работы | The website lists the ___ for the office. | The ___ are different on Sundays.
department | отдел организации | Which ___ deals with online orders? | The agent transferred my call to the wrong ___.
E: could you help me | не могли бы вы мне помочь | ___ with this form? | Excuse me, ___ find the right desk?
E: put me through to | соедините меня по телефону с | Could you ___ the person who handles bookings? | Please ___ the service department.
E: hold the line | оставайтесь на линии | Please ___ while I check your details. | The agent asked me to ___.
E: thank you for letting me know | спасибо, что сообщили | The room has changed? ___! | ___ about the delay. I will come later.
E: check with | уточнить у кого-то | I need to ___ my manager first. | Can you ___ the receptionist before we leave?
E: make a complaint | подать жалобу | Where can I ___ about a delivery? | We decided to ___ after the second delay.
''',
    'forms-and-changes': '''
initials | инициалы | Write your ___ at the bottom of each page. | Her full name is Anna Jones, so her ___ are A. J.
contact number | номер телефона для связи | What is the best ___ for you during the day? | Can I change the ___ on my application?
field | поле формы | The phone number goes in this ___. | This ___ is for your email address.
optional | необязательный | A second phone number is ___. | The box marked “___” can be left empty.
required | обязательный | Name and address are ___ on this form. | This field is ___, so you cannot leave it blank.
voicemail | голосовая почта или сообщение в ней | Please leave a ___ if I do not answer. | I checked my ___ after the meeting.
E: print your name | написать имя печатными буквами | Please ___ below your signature. | Do not sign here. Just ___.
E: return a call | перезвонить в ответ на звонок | I need to ___ from the booking office. | She stepped outside to ___.
E: leave blank | оставить незаполненным | If a question does not apply, you can ___ the box. | Which sections should I ___?
P: hand back | отдать обратно в руки | Please ___ the form when you finish. | The clerk will ___ your ID after checking it.
P: send back | отправить обратно | Could you ___ the signed form by email? | We will ___ any application with missing pages.
''',
    'travel-changes': '''
off-peak ticket | билет для поездки вне часов пик | The ___ is cheaper but cannot be used before 9:30. | We left after rush hour with an ___.
travel update | сообщение об изменениях в поездке | The station posted a ___ at noon. | Subscribe to get a ___ if your train is cancelled.
next available train | ближайший поезд, на который можно сесть | You can use your ticket on the ___. | The ___ is at six, so we will wait here.
through ticket | единый билет на весь маршрут с пересадками | Can I buy a ___ that covers both trains? | A ___ lets us travel to the coast on one ticket.
ticket barrier | турникет для проверки билетов | Scan your ticket at the ___. | The ___ was closed, so I asked a member of staff.
coach | междугородний автобус | We took a ___ to London instead of the train. | The ___ leaves from bay five and stops twice on the way.
railway line | железнодорожная линия | The ___ will be closed for repairs this weekend. | The village is on the ___ between York and Leeds.
route map | схема маршрута | Check the ___ to see where the bus turns. | The driver pointed out our stop on the ___.
E: change trains | пересесть с одного поезда на другой | We have to ___ at York. | Where do I ___ for Brighton?
E: get on the wrong bus | сесть не на тот автобус | It is easy to ___ when both leave from here. | Did I ___? This one is going to the airport.
E: leave from | отправляться откуда-то | Does the coach ___ the main entrance? | The replacement buses ___ the car park.
''',
}
