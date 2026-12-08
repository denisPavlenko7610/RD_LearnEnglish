from UnitKit import Kit, RELAY


def extend_a2_skill_practice(units):
    by_id = {unit['id']: unit for unit in units}
    for topic, (first_number, rows) in PRACTICE.items():
        unit = by_id[f'a2.{topic}']
        kit = Kit(unit['id'], first_number)
        for row in rows.strip().splitlines():
            kind, *fields, hint, explanation = row.split(' | ')
            transfer = kind.endswith('*')
            kind = kind.rstrip('*')
            answer, *alternatives = fields.pop().split(' / ')
            answers = [answer, *alternatives]
            match kind:
                case 'choice':
                    kit.choice(fields[0], answer, alternatives, hint, explanation)
                case 'gap':
                    context, alternate = fields
                    kit.cloze(context, answers, hint, explanation,
                              review=(alternate, f'{explanation} {alternate.replace("___", answer)}'))
                case 'fix':
                    kit.fix(fields[0], answers, hint, explanation)
                case 'assemble':
                    kit.assemble(fields[0], answers, hint, explanation)
                case 'translate':
                    kit.translate(fields[0], answers, hint, explanation)
                case 'read':
                    kit.read(*fields, answers, hint, explanation, transfer=transfer)
                case 'write':
                    kit.write(fields[0], answers, hint, explanation, transfer=transfer)
                case 'dialogue':
                    lines, context = fields
                    kit.dialogue(lines.split(' / '), context, answers, hint, explanation, transfer=transfer)
                case 'relay':
                    kit.card(RELAY, fields[0], answers, hint, explanation, **({'transfer': True} if transfer else {}))
                case _:
                    raise ValueError(f'Unknown A2 practice kind: {kind}')
        unit['exercises'].extend(kit.skills)


PRACTICE = {
    'word-use': (10, '''
choice | I need to ___ a list before we go shopping. | make / do / take / say | Какой глагол сочетается с a list? | Make a list — составить список.
gap | The guide speaks quickly, so I always ___ during the tour. (Делаю записи, два слова.) | Please ___ while we discuss the dates. (Делайте записи, два слова.) | take notes | После take нужно существительное во множественном числе. | Take notes — делать записи во время рассказа или обсуждения.
fix | Our guide said us a funny story. Замените только said. | Our guide told us a funny story | Нужна прошедшая форма tell. | Told us a story — рассказал нам историю. Tell может сразу вводить адресата.
translate | Можете одолжить мне зонт? Используйте lend и an umbrella. | Can you lend me an umbrella / Could you lend me an umbrella | Кто отдаёт вещь на время? Ваш собеседник. | При lend порядок такой: lend + кому + что.
read | Notice for volunteers: Please take notes during the safety talk. During the walk, do not take photos of other groups. | What should volunteers do during the talk? Use two words. | take notes | Ищите действие после Please. | Во время инструктажа нужно делать записи. Ограничение на фотографии относится к прогулке.
read | Nina borrowed a ladder from Rob. She used it on Monday and will give it back on Tuesday. | Who lent the ladder? Write the name. | Rob | From показывает, у кого взяли лестницу. | Nina borrowed the ladder from Rob. Значит, её дал Rob.
read | Please do the shopping after work. I made a list and left it by the kettle. We already have rice. | Where is the list? Use three words. | by the kettle | После left it указано место. | By the kettle — рядом с чайником. За рисом идти не нужно.
read | The speaker asked us to have a look at page three first. Then she told us to close the books and listen. | Which page should the group look at first? Write the page number. | 3 / three | Ищите page рядом с first. | Page three — третья страница. Книги закрывают после этого.
read* | At the repair class, a neighbour lent me a screwdriver, but the instructor asked me to bring my own gloves. | What did the neighbour lend? Use two words. | a screwdriver | Разделите то, что дали, и то, что нужно принести. | A screwdriver — отвёртка. Перчатки нужно принести самостоятельно.
write | Напишите одну просьбу к соседу: «Сделай мне одолжение, пожалуйста». Начните с Please и используйте британское favour или американское favor. | Please do me a favour / Please do me a favor | С favour употребляется do. | Do me a favour — сделай мне одолжение. Please смягчает просьбу.
write | Сообщите организатору встречи: «Мне нужно позвонить». Начните с I need to и используйте a phone call. | I need to make a phone call | После need to нужен глагол. | Make a phone call — позвонить. Do с a phone call не употребляется.
write* | Вы впервые в клубе настольных игр. Напишите организатору: «Можно мне принять участие?» Начните с Can I. | Can I take part | Take part — участвовать. | Can I take part? — просьба присоединиться. Дополнение с in нужно, только если вы называете занятие.
write* | На кулинарном мастер-классе вы перепутали две миски. Напишите: «Я допустил ошибку». Начните с I. | I made a mistake | Make в прошедшем времени — made. | I made a mistake — я допустил ошибку. Make сочетается с a mistake.
dialogue | Alex: I forgot my notebook. / Eva: I have a spare one. / Alex: Can I borrow it until lunch? | Ответьте за Еву: «Да, я могу одолжить его тебе». Используйте Yes и lend it to you. | Yes, I can lend it to you / Yes I can lend it to you | Ева даёт блокнот, поэтому нужен lend. | С местоимением it естествен порядок lend it to you.
relay* | Сообщение экскурсовода: “Please take a seat before I show the first slide.” Передайте другу действие по-английски. Начните с We need to. | We need to take a seat | Take a seat — присесть. | We need to take a seat передаёт просьбу экскурсовода без деталей о слайде.
'''),
    'word-choice': (11, '''
choice | The workshop is free, but they ___ five pounds for materials. | charge / afford / spend / waste | Здесь организаторы берут деньги. | Charge five pounds for materials — брать пять фунтов за материалы.
gap | The printer works well. It is ___ keeping. (Стоит оставить.) | The second-hand bike is ___ buying at this price. (Стоит купить.) | worth | Смотрите на форму с -ing после пропуска. | Worth + форма с -ing означает, что действие имеет смысл.
fix | We paid the tickets at the desk. Добавьте for между глаголом и предметом оплаты. | We paid for the tickets at the desk | Pay for отвечает на вопрос «за что». | Pay for the tickets — заплатить за билеты.
read | Bike shop: Used helmets £12, new helmets £20. All used helmets are checked before sale. | What is the price of a used helmet? Write the number only. | 12 | Used означает «бывший в употреблении». | Подержанный шлем стоит 12 фунтов. 20 — цена нового.
read | Art class: The workshop costs £15. Materials cost another £4. Please pay for both when you book. | What is the total cost? Write the number only. | 19 | Сложите цену занятия и материалов. | 15 + 4 = 19. Another £4 — ещё четыре фунта.
read | Café note: You can pay by card at the counter. At the garden table, please pay in cash. | How should customers in the garden pay? Use two words. | in cash | Правило для сада стоит во втором предложении. | In cash — наличными. На кассе можно платить картой.
read | Park pass: One visit costs £6. A weekly pass costs £10 and covers as many visits as you want. | Which option is cheaper for three visits? Write three words. | a weekly pass / the weekly pass | Сравните 10 фунтов с тремя отдельными билетами. | Три разовых билета стоят 18 фунтов. Недельный абонемент стоит 10.
read* | Boat hire: £18 for one hour. Life jackets are included. A waterproof bag costs £3 extra. | What costs extra? Use three words. | a waterproof bag / the waterproof bag | Included означает «уже включено в цену». | Дополнительно оплачивается только непромокаемая сумка.
write | Напишите в мастерскую: «Сколько стоит ремонт?» Начните с How much, используйте the repair и cost. | How much does the repair cost | The repair — единственное число. | После does нужен cost без -s.
write | Спросите продавца: «Могу я заплатить наличными?» Начните с Can I. | Can I pay in cash | Наличными — in cash. | Can I pay in cash? — вопрос о способе оплаты.
write* | В веломастерской вам предлагают новый велосипед. Ответьте: «Это превышает мой бюджет». Используйте over и начните с That is. | That is over my budget | Over здесь значит «выше допустимой суммы». | That is over my budget — цена выше выделенной суммы.
write* | Вы нашли дорогую парковку при гостинице. Напишите другу: «Парковка стоит дополнительно». Начните с Parking. | Parking costs extra | Parking — подлежащее в единственном числе. | Costs extra — оплачивается дополнительно.
dialogue | Mina: This desk is forty pounds. / Leo: Does delivery cost extra? / Mina: No, delivery is included. | Спросите от лица Лео: «Могу я заплатить картой?» Начните с Can I. | Can I pay by card | Картой — by card. | Способы оплаты: by card и in cash.
relay* | На прачечной висит объявление “Drying costs an extra pound.” Передайте стоимость другу. Начните с Drying. | Drying costs an extra pound / Drying costs one pound extra | An extra pound — ещё один фунт. | Drying costs an extra pound — за сушку берут дополнительно фунт.
'''),
    'phrasal-morning': (11, '''
choice | My alarm did not ring and I missed the bus. I ___. | overslept / slept in on purpose / warmed up / locked up | Человек проспал случайно. | Overslept — проспал. Sleep in обычно означает поспать подольше по своему желанию.
gap | We are leaving now. Remember to ___ before you go. (Запереть помещение, два слова.) | The last person to leave the office must ___. (Запереть помещение, два слова.) | lock up | Lock + частица со значением завершённого действия. | Lock up — запереть помещение перед уходом.
fix | I need to get dress before breakfast. Замените dress. | I need to get dressed before breakfast | После get нужна форма dressed. | Get dressed — одеться. Dress здесь меняется на dressed.
read | Jo sets her alarm for 6:15 but stays in bed until 6:30. At 6:40 she takes the dog out. | When does Jo get up? Write the time in digits. | 6:30 / 06:30 | Get up — встать с кровати. | Она встаёт в 6:30. Будильник звонит раньше.
read | Lift share note: I drop Kim off at the library before I drive to work. I pick her up at six. | Where do I drop Kim off? Use two words. | the library | Drop off — подвезти и высадить. | Утром Ким высаживают у библиотеки, а в шесть забирают.
read | Mark planned to grab a bite before leaving. He packed his bag first, then noticed it was already eight. He left without breakfast. | What did Mark pack? Use two words. | his bag | Ищите packed. | He packed his bag — он собрал сумку. Позавтракать он не успел.
read | Pool notice: Please warm up before you enter the water. Leave your outdoor shoes in the changing room. | What should you do before entering the water? Use two words. | warm up | Ищите действие в первом предложении. | Warm up — размяться перед нагрузкой.
read* | Pottery workshop: Pack up at 5:45. The caretaker will lock up at six. The front door will close then. | When will the caretaker lock up? Write the time in digits. | 6:00 / 06:00 / 18:00 | Не перепутайте сбор вещей и закрытие здания. | Посетители собирают вещи в 5:45. Здание закрывают в шесть.
write | Сообщите соседу: «Я выхожу на работу в восемь». Используйте leave for и eight. | I leave for work at eight | Leave for показывает, куда вы направляетесь. | At eight — время отправления. Leave for work — выйти на работу.
write | Напишите себе напоминание: «Поставь будильник на семь». Начните с Set. | Set an alarm for seven / Set the alarm for seven | Для времени, на которое ставят будильник, нужен for. | Set an alarm for seven — поставить будильник на семь.
write* | По пути на тренировку вы забыли ключи. Напишите другу: «Мне нужно вернуться». Используйте go back. | I need to go back | После need to нужна начальная форма глагола. | Go back — вернуться туда, откуда вы вышли.
write* | После утренней уборки вы уходите из общей мастерской. Напишите: «Я запру помещение». Используйте lock up и полную форму I will. | I will lock up | Lock up употребляется без дополнения, если помещение уже понятно. | I will lock up — я запру помещение перед уходом.
dialogue | Pat: The taxi is outside. / Sam: My bag is still upstairs. / Pat: We have two minutes. | Ответьте за Сэма: «Мне нужно собрать вещи». Начните с I need to, используйте pack up. | I need to pack up | Pack up — собрать вещи перед уходом. | I need to pack up сообщает, почему Сэм ещё не готов.
relay* | На групповом выезде организатор пишет: “Please be ready by 7:20.” Передайте группе крайнее время готовности. Используйте We need to be ready и 7:20. | We need to be ready by 7:20 | By означает «не позднее». | We need to be ready by 7:20 — нам надо быть готовыми к 7:20.
'''),
    'everyday-words': (8, '''
choice | Does this key ___ to anyone here? | belong / own / depend / keep | Как спрашивают, кому принадлежит вещь? | Belong to — принадлежать кому-либо.
choice | She ___ to sign because the form was blank. | refused / avoided / stopped / noticed | Отказаться что-то сделать — глагол с to. | Refuse to sign — отказаться подписывать.
gap | We did not ___ to reach the office before it closed. (Не успели.) | They did not ___ to catch the last ferry. (Не сумели.) | manage | В обоих предложениях to уже стоит после пропуска. | Manage to + глагол — суметь что-то сделать.
fix | The colour depends of the light. Замените of. | The colour depends on the light | Нужен предлог on. | Depend on — зависеть от.
assemble | Соберите фразу «Я предпочитаю поезд автобусу». | I prefer the train to the bus. | После предпочитаемого варианта поставьте to. | Prefer A to B — предпочитать A варианту B.
translate | Я не узнал его голос. Начните с I и используйте recognise или recognize. | I did not recognise his voice / I didn't recognise his voice / I did not recognize his voice / I didn't recognize his voice | После did not нужна начальная форма. | Recognise his voice — узнать его по голосу.
read | Repair shop: We received your clock on Tuesday. We expect the new part on Friday. Please wait for our message before you come. | What did the shop receive on Tuesday? Use one word. | clock | Ищите дополнение к received. | В мастерскую принесли часы. Деталь ожидают в пятницу.
read | Café: To reserve a table, call before 4 p.m. Groups of more than six should speak to the manager. | What is the largest group that does not need to speak to the manager? Write the number only. | 6 / six | More than six — больше шести. | Группе ровно из шести человек к управляющему обращаться не требуется.
read | A friend lent me a blue toolbox. There is also a green one in my hall, but that one belongs to my aunt. | Which toolbox belongs to my aunt? Write its colour. | green | That one указывает на второй ящик. | Зелёный ящик принадлежит тёте. Синий одолжил друг.
read | Club message: We usually have a class on Thursday. It will not take place this week, but the classes will continue next Thursday. | When will classes continue? Use two words. | next Thursday | Ищите will continue. | Next Thursday — в следующий четверг. На этой неделе занятия не будет.
read* | Kayak hire: Choose a red paddle for short trips and a yellow one for longer trips. Please return both types to the same rack. | Which colour should you choose for a long trip? Write one word. | yellow | Longer trips — более длинные поездки. | Для длинной поездки подходит жёлтое весло. Цвет не меняет место возврата.
write | Напишите коллеге: «Я ожидаю гостей в шесть». Используйте expect и guests. | I expect guests at six | Для точного времени используйте at. | Expect guests — ожидать гостей.
write | Напишите другу: «Я рекомендую этот маршрут». Используйте recommend и this route. | I recommend this route | После recommend может стоять прямое дополнение. | Recommend this route — рекомендовать этот маршрут.
write* | На выставке вы нашли чужую сумку. Спросите стоящего рядом человека: «Эта сумка принадлежит вам?» Используйте belong. | Does this bag belong to you | This bag — единственное число. | После does ставьте belong без -s, затем to you.
write* | Вы набираете команду на новое мероприятие. Напишите: «Это зависит от погоды». Начните с It и используйте depend. | It depends on the weather | С it добавьте -s. | It depends on the weather — решение зависит от погоды.
dialogue | Zoe: I did not get the file. / Eli: I sent it this morning. / Zoe: Could you send it again? | От лица Элая скажите: «Я могу отправить его снова». Используйте send it again. | I can send it again | После can нужен глагол без to. | I can send it again — предложение повторить отправку.
relay* | Заметка от библиотеки: “We will repair the lift on Monday.” Объясните коллеге, что и когда отремонтируют. Начните с They will. | They will repair the lift on Monday | После will нужен repair. | They will repair the lift on Monday сохраняет действие и день из сообщения.
'''),
    'everyday-expressions': (8, '''
choice | I said the tour lasts an hour. ___, it lasts two. | In fact / On time / Just in case / At least | Второе предложение уточняет, как обстоит дело. | In fact вводит уточнение: на самом деле экскурсия длится два часа.
choice | We should take an extra key ___ we lose the first one. | just in case / in a hurry / by the way / as usual | Возьмите ключ на случай возможной проблемы. | Just in case we lose the first one — на случай, если потеряем первый ключ.
gap | I have a little time, so I can wait ___. (Какое-то время.) | The door is locked. Let's sit here ___. (Какое-то время.) | for a while | For обозначает продолжительность. | For a while — какое-то время.
fix | We reached the station at time. Замените at на предлог из выражения «вовремя». | We reached the station on time | Нужен предлог on. | On time означает, что никто не опоздал.
assemble | Соберите «На самом деле мы живём рядом». Используйте In fact. | In fact, we live nearby. / In fact we live nearby. | Начните с In fact. | In fact ставится перед сообщением, которое уточняет действительность.
translate | Мы встречаемся время от времени. Используйте once in a while. | We meet once in a while | Поставьте выражение после meet. | Once in a while — время от времени.
read | I was going to drive, but on second thoughts I will take the train. The station is a short walk from the hotel. | How will the writer travel? Use two words. | by train | On second thoughts показывает, что решение изменилось. | Сначала автор собирался ехать на машине, а потом выбрал поезд.
read | Please bring at least two towels. You can borrow a third one at the pool if you need it. | What is the minimum number of towels to bring? Write the number only. | 2 / two | At least задаёт нижнюю границу. | Нужно принести минимум два полотенца.
read | Visitors: The back door is closed for now. Please use the side door until the repairs are complete. | Which door should visitors use today? Use three words. | the side door | For now — временно. | Сейчас посетители пользуются боковой дверью.
read | I tried my new boots on a short walk, just in case they were uncomfortable. They were fine, so I will wear them tomorrow. | Did the boots feel uncomfortable? Write yes or no. | no | They were fine описывает результат проверки. | Нет, опасение не подтвердилось. Just in case объясняет, почему прогулка была короткой.
read* | The birdwatching group reached the lake an hour early to be on the safe side. At first it was empty; later the paths became crowded. | Why did the group arrive early? Copy the six-word expression. | to be on the safe side | Ищите причину в конце первого предложения. | To be on the safe side — прибыть с запасом, чтобы подстраховаться.
write | Напишите коллеге: «Кстати, я нашёл ключи». Используйте by the way и the keys. | By the way, I found the keys / By the way I found the keys | Новую тему можно ввести с By the way. | By the way — «кстати». Found — прошедшая форма find.
write | Успокойте друга: «Ничего страшного, у меня есть копия». Используйте Never mind и a copy. | Never mind, I have a copy / Never mind I have a copy | Сначала реакция, потом объяснение. | Never mind снимает беспокойство собеседника.
write* | На мастер-классе ведущий просит помочь через минуту. Напишите: «Я буду там через минуту». Используйте I will be there. | I will be there in a minute | «Очень скоро» в этой фразе — in a minute. | I will be there in a minute сообщает, что вы скоро подойдёте.
write* | В библиотеке вы взяли чужой зонт. Сообщите: «Я взял его по ошибке». Начните с I took it. | I took it by mistake | По ошибке — by mistake. | By mistake объясняет, что действие было случайным.
dialogue | Lina: Do you mind if I open the window? / Amir: I am fine with that. / Lina: Shall I open it now? | Дайте согласие за Амира одним выражением: «Конечно, пожалуйста». Используйте by. | By all means | В ответ на просьбу by + all + means. | By all means — охотное согласие.
relay* | Надпись у входа на выставку: “Use the small lift for now.” Передайте другу временное правило. Начните с We should. | We should use the small lift for now | For now показывает, что правило временное. | Сообщение сохраняет действие, нужный лифт и временный характер правила.
'''),
    'everyday-phrasal': (8, '''
choice | I do not know this word. I will look ___ in the dictionary. | it up / up it / it after / after it | Местоимение обычно вставляют между look и up. | Look it up — посмотреть его значение в словаре.
choice | Who will ___ your plants while you are away? | look after / look up / put up / hand out | Здесь нужен глагол со значением «присматривать». | Look after your plants — присматривать за растениями.
gap | Please ___ the cups after they dry. (Уберите на место, используйте put.) | Could you ___ the board games before dinner? (Уберите на место, используйте put.) | put away | Значение away здесь — убрать из видимого места. | Put away — убрать вещь на место после использования.
fix | This receipt is old. Throw away it. Переставьте слова во втором предложении. | This receipt is old. Throw it away | Местоимение it ставится между throw и away. | Throw it away — выбросьте это.
assemble | Соберите «Давайте ещё раз проверим цифры». Используйте go over и the figures. | Let's go over the figures. / Let us go over the figures. | Go over стоит после Let's. | Go over the figures — ещё раз просмотреть цифры.
translate | Он случайно нашёл старую карту. Используйте came across. | He came across an old map | Перед old нужен an. | Came across — случайно наткнулся, прошедшая форма come across.
read | Class note: Hand out one map to each visitor. Keep the last two maps on the desk for late arrivals. | Where should you leave the last two maps? Use three words. | on the desk | Keep указывает, где оставить запас. | Последние две карты остаются на столе, остальные раздают.
read | Eva looked after her neighbour's cat for a week. She put its toys away every evening, but she left its food bowl by the door. | What did she leave by the door? Use three words. | its food bowl / the food bowl | Ищите предмет после left. | У двери стояла миска. Игрушки она убирала.
read | Ollie did not give up when the first shelf fell. He asked for help and worked on it again after lunch. | Did Ollie stop trying? Write yes or no. | no | Did not give up — не сдался. | Он продолжил работу после обеда.
read | At the sports centre, leave your name at the desk when you show up. You can work out until nine, when the gym closes. | Where should you leave your name? Use three words. | at the desk | Show up здесь означает прийти в центр. | Имя записывают на стойке. Время закрытия указано отдельно.
read* | The theatre group came across an old poster. They decided to put it up in the entrance rather than throw it away. | Which expression means they will display the poster? Copy three words. | put it up | Сравните значение put up и throw away. | Put it up — повесить плакат. Throw it away — выбросить его.
write | Попросите друга прийти к вам домой на чай. Начните с Can you, используйте come over и for tea. | Can you come over for tea | Come over — зайти к вам. | Come over for tea — зайти в гости на чай.
write | Напишите напоминание: «Положи карту обратно». Используйте put back и the map. | Put the map back / Put back the map | С существительным допустимы оба положения частицы. | Put the map back и put back the map означают одно и то же.
write* | На выставке нужно раздать брошюры. Предложите помощь фразой «Я могу их раздать», используя hand out. | I can hand them out | Them ставится между hand и out. | Hand them out — раздать их посетителям.
write* | Вы не знаете времени отправления парома. Напишите: «Я посмотрю это в справочнике», используя полную форму I will и look up с it. | I will look it up | It ставится перед up. | Look it up — найти нужную информацию в справочнике.
dialogue | Beth: The sink is still full of water. / Dev: I will check the pipe. / Beth: Can we fix this today? | Ответьте за Дева: «Мы можем разобраться с этим». Начните с We can, используйте sort out с it. | We can sort it out | С it частица out идёт после местоимения. | Sort it out — найти решение проблемы.
relay* | Инструкция из пункта проката: “Fill up the tank before you return the van.” Передайте водителю, что нужно сделать. Начните с We have to. | We have to fill up the tank / We have to fill the tank up | Fill up — наполнить полностью. | Сообщите о заправке бака. С существительным tank частица может стоять до или после него.
'''),
    'health-visit': (8, '''
choice | I called to ___ my appointment from Tuesday to Thursday. | move / take / give / bring | Встречу переносят на другой день. | Move an appointment from Tuesday to Thursday — перенести запись со вторника на четверг.
choice | I have had a cough ___ three days. | for / since / at / in | Three days — длительность состояния. | For указывает длительность. Since указывает начальный момент, например since Monday.
gap | The nurse took ___ temperature before I saw the doctor. (Мою.) | At the clinic, the receptionist checked ___ name against the list. (Моё.) | my | Нужна форма, отвечающая на вопрос «чей?». | My — притяжательная форма перед существительным.
fix | I have an toothache. Замените an на правильный артикль. | I have a toothache | Toothache начинается с согласного звука. | A toothache — зубная боль. В этом примере употребляется a.
assemble | Соберите «Мне нужно поговорить с администратором». Используйте receptionist. | I need to speak to the receptionist. | После speak поставьте to перед собеседником. | Speak to the receptionist — поговорить с администратором.
translate | Я записался на осмотр. Начните с I booked и используйте check-up или checkup. | I booked a check-up / I booked a checkup | Перед осмотром нужен a. | Book a check-up — записаться на профилактический осмотр.
read | Clinic text: Your visit is on Tuesday at 8:40. Please arrive ten minutes early with your ID. Go directly to reception. | What time should you arrive? Write the time in digits. | 8:30 / 08:30 | Вычтите десять минут из времени приёма. | Приём начинается в 8:40. Прийти нужно в 8:30.
read | Our clinic moved. The old entrance on King Street is closed. Use the entrance on Park Road this week. | Which road should patients use this week? Write the name. | Park Road | Найдите указание после Use. | На этой неделе пользуются входом с Park Road.
read | The nurse took a sample on Wednesday. Your test results will be ready on Friday. Call after noon that day. | Which day should you call? Use one word. | Friday | That day отсылает к дню готовности результатов. | Звонить нужно в пятницу после полудня.
read | Your check-up is confirmed. Bring a list of the medicines you take and show it to the doctor. You do not need to bring the boxes. | What should you bring? Use two words. | a list | Перечень и упаковки упомянуты отдельно. | Нужно принести список лекарств. Упаковки не требуются.
read* | The travel clinic offers walk-in visits in the morning. After lunch, only patients with an appointment can see a nurse. | When can you go without an appointment? Use three words. | in the morning | Walk-in означает, что предварительная запись не нужна. | Без записи можно прийти утром. После обеда нужна запись.
write | Составьте сообщение: «Я хотел бы записаться на четверг». Начните с I would like, используйте an appointment. | I would like an appointment on Thursday / I would like an appointment for Thursday | С днём приёма можно употребить on или for. | An appointment on Thursday — приём в четверг; for Thursday подчёркивает, на какой день вы записываетесь.
write | Напишите в регистратуру: «Где я могу подождать?» Начните с Where. | Where can I wait | Can стоит перед I в вопросе. | Where can I wait? — вопрос о месте ожидания.
write* | В стоматологии вы описываете жалобу: «У меня болит зуб с понедельника». Начните с I have had, используйте toothache. | I have had a toothache since Monday | Since указывает, с какого дня сохраняется состояние. | I have had a toothache since Monday связывает прошлое начало с настоящим.
write* | Вы переносите профилактический осмотр в новой клинике. Спросите: «Можно перенести мой осмотр на пятницу?» Начните с Can I, используйте move и check-up. | Can I move my check-up to Friday / Can I move my checkup to Friday | Для новой даты после move используйте to. | Move my check-up to Friday — перенести мой осмотр на пятницу.
dialogue | Receptionist: The doctor is running ten minutes late. / Patient: I have not been here before. / Receptionist: Please take a seat. | Спросите от лица пациента: «Здесь зал ожидания?» Используйте Is this и waiting room. | Is this the waiting room | Вопрос про конкретное помещение, поэтому нужен the. | Is this the waiting room? уточняет, можно ли ждать здесь.
relay* | Сообщение стоматологии: “Please call us if the swelling gets worse.” Передайте его человеку, которому адресовано сообщение. Начните с Please call the clinic. | Please call the clinic if the swelling gets worse | В части после if здесь используйте настоящее время. | Условие звонка — усиление отёка. Gets worse — становится хуже.
'''),
    'service-desk': (8, '''
choice | Please reply ___ Friday. We need your answer by then. | by / from / since / across | Здесь указан крайний срок. | By Friday означает «не позднее пятницы».
choice | Would you mind ___ your order number? | repeating / repeat / to repeat / repeated | После mind ставится форма с -ing. | Would you mind repeating …? — вежливая просьба повторить.
gap | I will get back ___ you after I speak to the manager. | Could you get back ___ me when the office opens? | to | Нужен предлог перед адресатом ответа. | Get back to someone — связаться с человеком позже.
fix | Is it possible change the time? Добавьте to. | Is it possible to change the time | To ставится после possible. | Is it possible to + глагол — вопрос о возможности.
assemble | Соберите «Пожалуйста, оставайтесь на линии». | Please hold the line. | После Please идёт действие. | Hold the line — не кладите трубку, подождите на линии.
translate | Мы ответим в течение двух дней. Используйте полную форму We will, глагол reply и выражение within two days. | We will reply within two days | Within значит «в пределах», то есть до истечения срока. | Within two days — ответ может прийти и раньше двух дней.
read | Customer service: Call for delivery questions. For a refund, send an email with your receipt. The phone line cannot process refunds. | How should you request a refund? Use two words. | by email | Найдите инструкцию после For a refund. | Запрос на возврат денег отправляют по электронной почте.
read | We received your request on Monday. We will reply within two working days. Our office is open Monday to Friday. | What is the latest day for a reply? Use one word. | Wednesday | Отсчитайте два рабочих дня после понедельника. | Вторник — первый рабочий день после понедельника, среда — второй.
read | Self-service desk: For lost cards, call extension 12. For a new card, use extension 18. For a PIN, speak to any member of staff. | Which extension handles lost cards? Write the number. | 12 | Lost cards — потерянные карты. | Добавочный номер 12 предназначен для этой ситуации.
read | Please pay in advance for group visits. If you come alone, you can pay when you arrive. We accept both cards and cash. | What type of visit requires advance payment? Use two words from the notice. | group visits | In advance означает «заранее». | Предоплата требуется для групповых визитов.
read* | Equipment hire: If a paddle is missing, tell the person at the hire desk before you leave. If your boat is damaged, call the number on your ticket. | Who should you tell about a missing paddle? Use three words to name the place. | the hire desk | Правило о весле стоит в первом предложении. | Об отсутствии весла нужно сообщить на стойке проката.
write | Напишите в поддержку: «Не могли бы вы подтвердить цену письменно?» Используйте Could you и confirm the price in writing. | Could you confirm the price in writing | Confirm отвечает на вопрос «что подтвердить?». | In writing означает «письменно», например по электронной почте.
write | Закончите короткое сообщение: «Сообщите мне, пожалуйста, если номер освободится». Начните с Please let me know и используйте the room becomes free. | Please let me know if the room becomes free | После if здесь настоящее время. | If the room becomes free передаёт условие, при котором нужно сообщить.
write* | Вы звоните в библиотеку, чтобы поговорить с заведующим. Попросите: «Не могли бы вы соединить меня с заведующим?» Используйте Could you и the manager. | Could you put me through to the manager | Put me through to — соединить меня по телефону с кем-либо. | После through to назовите человека, с которым нужно связаться.
write* | Ваш запрос в мастерской задерживается. Поблагодарите клиента за терпение. Начните с Thank you. | Thank you for your patience | После thank you используйте for. | Thank you for your patience — спасибо за то, что вы ждёте.
dialogue | Agent: I can see your booking. / Maya: Is the new date confirmed? / Agent: Yes, it is now the 15th. | Ответьте за Майю: «Спасибо, что сообщили». Используйте letting me know. | Thank you for letting me know / Thanks for letting me know | После for поставьте letting. | Thank you for letting me know благодарит за полученную информацию.
relay* | У проката спортивного инвентаря автоответчик: “Return your bikes by six at the latest.” Передайте группе срок. Начните с We need to, используйте return the bikes и by six. | We need to return the bikes by six at the latest / We need to return the bikes by six | By six уже задаёт крайний срок. | Велосипеды нужно вернуть не позднее шести.
'''),
    'forms-and-changes': (8, '''
choice | This question does not apply to you, so you can leave it ___. | blank / open / missing / clear | Поле можно оставить незаполненным. | Leave it blank — оставить поле пустым.
choice | I cannot hear the line clearly. Can I ___ in ten minutes? | call back / fill in / cross out / check out | Собеседник предлагает позже перезвонить. | Call back — перезвонить.
gap | Use black ink to ___ this form. (Заполните, используйте fill.) | You need to ___ a new form if your address changes. (Заполнить, используйте fill.) | fill in / fill out | Fill in и fill out допустимы с form. | Fill in или fill out a form — заполнить бланк.
fix | Please cross out it and write the new number. Переставьте it. | Please cross it out and write the new number | It ставится перед out. | Cross it out — зачеркните это.
assemble | Соберите «Запишите мой номер для связи, пожалуйста». Начните с Please. | Please write down my contact number. / Please write my contact number down. | После Please нужен глагол write. | Write down my contact number — запишите мой контактный номер. С существительным допустимы оба положения частицы.
translate | Они отменили занятие. Используйте call off в прошедшем времени и the class. | They called off the class / They called the class off | В прошедшем времени меняется call. | Called off или called the class off — отменили занятие.
read | Update form: The first phone number is required. The second is optional. Tick the box if we can call you at work. | Which phone number can you leave blank? Use two words. | the second | Optional значит «необязательный». | Заполнять второй телефон не обязательно.
read | Please print your name in the top field. Sign at the bottom. If you make a mistake, cross it out and write the correct details beside it. | Where should you sign? Use three words. | at the bottom | Не перепутайте print и sign. | Имя печатными буквами пишут вверху, подпись ставят внизу.
read | Voicemail: This is Helen from the library. Call me back after three. I will be in a meeting from one until three. | Who left the message? Write the name. | Helen | Имя стоит в начале голосового сообщения. | Фраза This is Helen называет того, кто звонит.
read | Booking office: We have called off the morning tours. The afternoon tours will run as planned. If you had a morning booking, use the change form. | Which tours were cancelled? Use three words. | the morning tours | Called off означает cancelled. | Отменены утренние экскурсии. Дневные идут по плану.
read* | Art studio application: Mark the Saturday box if you can come every week. If you can come only once a month, tick the Sunday box instead. | Which day should a monthly visitor tick? Use one word. | Sunday | Ищите once a month. | Для редких посещений отмечают воскресенье.
write | Оставьте записку коллеге: «Пожалуйста, перезвоните мне после обеда». Используйте call me back и after lunch. | Please call me back after lunch | Me идёт между call и back. | Call me back after lunch — перезвоните мне после обеда.
write | Сообщите администратору: «Я не могу дозвониться». Начните с I cannot, используйте get through. | I cannot get through | После cannot нужен глагол без to. | I cannot get through — попытка связаться по телефону не удалась.
write* | При заполнении заявки на велопрокат вы не знаете второй номер. Спросите: «Можно оставить это поле пустым?» Используйте Can I и this field. | Can I leave this field blank | Leave + предмет + blank. | Leave this field blank — оставить это поле пустым.
write* | Вы просите организатора выставки вернуть подписанный бланк. Используйте Please, send back и the signed form. | Please send back the signed form / Please send the signed form back | С существительным допустимо поставить back до или после дополнения. | Обе формы выражают просьбу отправить подписанный бланк обратно.
dialogue | Agent: I am sorry, Kim is not at her desk. / Bo: I need to tell her about Friday. / Agent: She will be back at noon. | Попросите за Бо: «Можете записать мой номер?» Используйте Could you и write down my number. | Could you write down my number / Could you write my number down | Write down — записать. | Could you write down my number? оставляет способ связаться с Бо.
relay* | Инструкция галереи: “Write your initials at the bottom of each page.” Передайте другу действие. Начните с You need to и используйте your initials. | You need to write your initials at the bottom of each page | Initials — инициалы. | Инициалы нужны на каждой странице, внизу.
'''),
    'travel-changes': (8, '''
choice | We have to ___ trains at York to get to Leeds. | change / replace / return / leave | Нужно пересесть на другой поезд. | Change trains at York — пересесть в Йорке.
choice | The 09:40 train will leave thirty minutes late. It is ___. | delayed / cancelled / included / reserved | Поезд отправится позже, но рейс состоится. | Delayed — с задержкой. Cancelled — рейс отменён.
gap | The coach to Leeds leaves ___ bay ten. | Replacement buses leave ___ the station car park. | from | Нужен предлог, обозначающий место отправления. | Leave from + место — отправляться откуда-либо.
fix | Where does the replacement bus leaves from? Замените leaves. | Where does the replacement bus leave from | После does глагол идёт без -s. | В вопросе does уже выражает грамматическое согласование, поэтому leave.
assemble | Соберите «Где мне пересесть на другой поезд?» Используйте change trains. | Where do I change trains? | После Where поставьте do. | Where do I change trains? — вопрос о месте пересадки.
translate | Автобус отправляется от главного входа. Используйте The bus и leaves from. | The bus leaves from the main entrance | Для конкретного главного входа нужен the. | Leaves from the main entrance — отправляется от главного входа.
read | Rail notice: The 10:15 to York is delayed by twenty minutes. It will still leave from platform 4. The 10:40 is cancelled. | When is the York train now expected to leave? Write the time in digits. | 10:35 | Прибавьте двадцать минут к первоначальному времени. | Ожидаемое отправление — 10:35.
read | Engineering work: The train from Bristol ends at Bath. Passengers for Chippenham should take the bus outside Bath station. | At which station should you change to a bus? Write the name. | Bath | Ищите конечную остановку поезда. | Поезд заканчивает маршрут в Бате. Там нужно пересесть на автобус.
read | Seat notice: Seats 10–14 are reserved from Leeds. You can sit in seat 12 before Leeds, but move when the passenger arrives. | Is seat 12 available before Leeds? Write yes or no. | yes | From Leeds означает «начиная с Лидса». | До Лидса место 12 свободно, потом действует бронь.
read | Your off-peak ticket is valid after 9:30 on weekdays. At weekends, you can use it at any time. | Can you use it at 8:45 on Saturday? Write yes or no. | yes | Saturday — выходной. | Ограничение по времени действует только в будние дни.
read* | Ferry notice: The 14:00 ferry will depart from pier 2. Pier 1 is closed. For the next available ferry after 14:00, check the board. | Which pier does the 14:00 ferry leave from? Write the number. | 2 / two | Ищите pier сразу после depart from. | Паром в 14:00 отправляется от причала 2.
write | Спросите у сотрудника станции: «Этот билет действителен на следующий поезд?» Начните с Is this ticket, используйте valid и the next train. | Is this ticket valid on the next train / Is this ticket valid for the next train | Valid означает «действительный». | Valid on или valid for the next train — можно ли воспользоваться билетом на следующем поезде.
write | Напишите другу: «Моё место — 12A». Используйте My seat is и номер в исходном виде. | My seat is 12A | После is поставьте номер с буквой. | My seat is 12A сообщает номер места, а не платформы.
write* | У входа на паром вы обнаружили ошибку. Спросите друга: «Мы сели не на тот паром?» Начните с Did we и используйте get on и ferry. | Did we get on the wrong ferry | После did используйте get, а не got. | Get on the wrong ferry — сесть не на тот паром.
write* | На междугороднем автобусе спросите водителя: «Это конечная остановка?» Используйте Is this и final stop. | Is this the final stop | Перед final stop нужен the. | Is this the final stop? — вопрос о конце маршрута.
dialogue | Lena: The board says platform six. / Rob: Our ticket says platform three. / Lena: Let's ask someone. | Спросите за Лену: «Поезд отправляется с шестой платформы?» Используйте Does the train и platform six. | Does the train leave from platform six | После does пишите leave. | В названии platform six артикль не нужен.
relay* | Дневное объявление в порту: “The next ferry to the island leaves at half past four.” Передайте время по-английски, начав с The next ferry leaves at. | The next ferry leaves at half past four / The next ferry leaves at 4:30 / The next ferry leaves at 4:30 pm / The next ferry leaves at 16:30 | Half past four — половина пятого. | Следующий паром отправляется в 16:30. Half past four — половина пятого.
'''),
}
