from UnitKit import Kit, WRITE


def build_general_life(units):
    build_a1_rainy_walk(units)
    build_a2_missing_keys(units)
    build_a2_picnic_plan(units)
    build_b1_surprise_party(units)
    build_b1_neighbour_project(units)
    build_b2_lunch_tradeoff(units)


def build_a1_rainy_walk(units):
    k = Kit('a1.rainy-walk', 1)
    k.choice('The sky is grey and the path is wet. What should Maya take with her?',
             'She should take an umbrella.',
             ['She should take a suitcase.', 'She should take the car keys to swim.', 'She should take breakfast to the moon.'],
             'Выберите предмет, который подходит к дождю.',
             'An umbrella protects a person from rain.')
    k.cloze('It is raining, so we need an ___.', ['umbrella'],
            'Введите предмет для защиты от дождя.',
            'Umbrella начинается с гласного звука в этом значении.')
    k.assemble('Скажите: «Я беру зонт и закрываю дверь».',
               ['I take an umbrella and lock the door.'],
               'Назовите предмет и действие с дверью.',
               'Present Simple подходит для обычного действия или инструкции.')
    k.skills[-1]['distractors'] = ['window', 'coffee']
    k.read('Maya looks at the sky. She takes a small umbrella, a hat and a light bag.\n\nWhat does she take to protect herself from rain?',
           'Answer with two words.', ['an umbrella', 'umbrella'],
           'Найдите предмет именно для дождя.',
           'The umbrella is the item for rain.')
    k.dialogue(['Sam: It is starting to rain.',
                'Maya: I have an umbrella.',
                'Sam: Good. Do you need a raincoat too?'],
               'Ответьте за Maya: зонт есть, а дождевика не нужно.',
               ['No, my umbrella is enough.', 'I have an umbrella, so I do not need a raincoat.'],
               'Ответьте коротко и назовите причину.',
               'A short reason is enough for this familiar situation.')
    k.open_response(WRITE,
                    'Sam writes: “Can we meet at the park at ten on Saturday?” Напишите короткий ответ: поблагодарите его и подтвердите время.',
                    ['Thanks, Sam. Saturday at ten works for me. See you at the park.',
                     'Hi Sam. Yes, ten on Saturday is good for me. Thank you.'],
                    'Поблагодарите Sam и подтвердите день и время.',
                    'Оба варианта подтверждают одну и ту же договорённость.')
    k.translate('Я беру зонт, потому что идёт дождь.',
                ['I am taking an umbrella because it is raining.',
                 'I take an umbrella because it is raining.'],
                'Используйте Present Continuous или Present Simple в зависимости от ситуации.',
                'Оба ответа описывают настоящее решение или обычное действие.')
    k.open_response(WRITE,
                    'Maya writes: “Can you join our walk at eleven on Sunday? Let’s meet at the main gate.” Напишите короткий ответ: подтвердите, что сможете прийти, и место встречи.',
                    ['Thanks, Maya. Yes, I can come at eleven on Sunday. See you at the main gate.',
                     'Hi Maya. Sunday at eleven works for me. I will meet you at the main gate.'],
                    'Подтвердите день, время и место встречи.',
                    'Это другая договорённость: короткий ответ подтверждает время и место.')
    k.read('Park walk notice\nMeet at the North Gate at 10:00 on Saturday. The café opens at nine.',
           'Where is the meeting point?', ['the North Gate', 'North Gate'],
           'Найдите место после Meet at.',
           'В объявлении местом встречи назван North Gate.', as_reading_source=True)
    k.read('Message to Maya: The park walk starts at 11:00 on Sunday. Please bring a light raincoat. Sam',
           'What should Maya bring?', ['a light raincoat', 'a raincoat', 'raincoat'],
           'Найдите предмет после Please bring.',
           'Sam просит Maya взять дождевик.', as_reading_source=True)
    k.open_response(WRITE,
                    'Опишите одним предложением, что вы обычно надеваете на прохладную прогулку.',
                    ['I wear a warm coat on a cool walk.', 'I wear a coat when the weather is cool.'],
                    'Назовите одежду и подходящую погоду.',
                    'Оба варианта описывают подходящую одежду для прохладной прогулки.')
    k.open_response(WRITE,
                    'Опишите одним предложением, как вы идёте по мокрой тропинке.',
                    ['I walk carefully on the wet path.', 'I walk slowly on the wet path.'],
                    'Назовите место и осторожное действие.',
                    'Оба варианта описывают безопасное действие на мокрой тропинке.')
    k.read('Community garden notice\nThe tool shed opens at 9:00 on Saturday. Return borrowed gloves to the blue box.',
           'What time does the tool shed open?', ['9:00', 'at 9:00', 'nine'],
           'Найдите время после opens at.',
           'Сарай открывается в 9:00.', as_reading_source=True)
    k.read('Library message\nThe reading group meets in Room 2 on Thursday. Bring one book to share.',
           'Where does the group meet?', ['Room 2', 'in Room 2'],
           'Найдите место после meets in.',
           'Группа встречается в Room 2.', as_reading_source=True)
    k.open_response(WRITE,
                    'Write one sentence about a place you visit after work. Say what you do there.',
                    ['I go to the library after work to read.', 'After work, I visit the library and read.'],
                    'Назовите место и простое действие после работы.',
                    'Оба варианта описывают посещение библиотеки после работы.')
    k.open_response(WRITE,
                    'Write one sentence about your morning routine and include a time.',
                    ['I have breakfast at seven in the morning.', 'I eat breakfast at seven every morning.'],
                    'Назовите обычное утреннее действие и время.',
                    'Оба варианта описывают завтрак в семь утра.')
    k.open_response(WRITE,
                    'A neighbour writes: “Can you return my library book today?” Write a short reply: say yes, name when you can return it, and thank them.',
                    ['Yes, I can return it at four. Thanks for asking.', 'I can take it back at four today. Thank you.'],
                    'Подтвердите действие, назовите время и поблагодарите.',
                    'Оба варианта подтверждают возврат книги сегодня в четыре.')
    k.open_response(WRITE,
                    'A friend writes: “Would you like to join the reading group on Friday?” Write a short reply: accept and say what time you can meet.',
                    ['Thanks, I would like to join. I can meet at six on Friday.', 'Yes, I can come to the reading group at six. Thank you.'],
                    'Примите приглашение и укажите время встречи.',
                    'Оба варианта принимают приглашение на пятницу в шесть.')
    k.create(units, 'A1', 'Зонт для дождливой прогулки',
             'Взять подходящую вещь в дождливый день и сообщить о готовности.',
             'Present Simple описывает привычку или инструкцию, а Present Continuous — происходящее сейчас или план на сегодня. Because связывает предмет с причиной.\n\n'
             'I am taking an umbrella because it is raining.',
             [], 'I have an umbrella, so I am ready for the rain.')
    unit = units[-1]
    unit['exercises'][1:1] = [
        {
            'id': 'a1.rainy-walk.light-bag-vocab',
            'prompt': 'Выберите подходящий вариант',
            'context': 'Maya takes a ___ as well as an umbrella.',
            'answers': ['light bag'],
            'options': ['light bag', 'suitcase', 'ticket', 'sandwich'],
            'hint': 'Небольшая сумка, которую удобно нести.',
            'explanation': 'Light bag — лёгкая сумка.',
            'vocabularyTerm': 'light bag',
            'vocabularyMeaning': 'лёгкая сумка',
            'vocabularyKind': 'expressions',
            'reviewContext': {
                'context': 'She carries a ___ on the walk.',
                'hint': 'Небольшая сумка.',
                'explanation': 'Light bag — лёгкая сумка, которую удобно брать на прогулку.'
            },
            'senseId': 'expressions.light-bag-rainy-walk'
        },
        {
            'id': 'a1.rainy-walk.raincoat-vocab',
            'prompt': 'Выберите подходящий вариант',
            'context': 'A ___ covers your coat and keeps it dry.',
            'answers': ['raincoat'],
            'options': ['raincoat', 'suitcase', 'sandwich', 'ticket'],
            'hint': 'Одежда, которую надевают поверх пальто.',
            'explanation': 'Raincoat — дождевик, одежда для дождя.',
            'vocabularyTerm': 'raincoat',
            'vocabularyMeaning': 'дождевик',
            'vocabularyKind': 'words',
            'reviewContext': {
                'context': 'Sam does not need a ___ because his umbrella is enough.',
                'hint': 'Одежда для дождя.',
                'explanation': 'Raincoat — дождевик; зонт уже защищает от дождя.'
            },
            'senseId': 'words.raincoat-rainy-walk'
        },
        {
            'id': 'a1.rainy-walk.wet-path-vocab',
            'prompt': 'Выберите подходящий вариант',
            'context': 'The rain has made the ___ slippery.',
            'answers': ['wet path'],
            'options': ['wet path', 'bag', 'table', 'ticket'],
            'hint': 'Дорожка после дождя.',
            'explanation': 'Wet path — мокрая тропинка.',
            'vocabularyTerm': 'wet path',
            'vocabularyMeaning': 'мокрая тропинка',
            'vocabularyKind': 'expressions',
            'reviewContext': {
                'context': 'Maya walks carefully on the ___.',
                'hint': 'Тропинка после дождя.',
                'explanation': 'Wet path — мокрая тропинка, по которой нужно идти осторожно.'
            },
            'senseId': 'expressions.wet-path-rainy-walk'
        },
        {
            'id': 'a1.rainy-walk.pairs',
            'prompt': 'Соедините слово и значение',
            'context': 'Подберите пары для дождливой прогулки.',
            'answers': ['light bag'],
            'options': [],
            'hint': 'Начните с предмета, который защищает от дождя.',
            'explanation': 'Light bag — лёгкая сумка, raincoat — дождевик, wet path — мокрая тропинка.',
            'pairs': [
                {'left': 'light bag', 'right': 'лёгкая сумка'},
                {'left': 'raincoat', 'right': 'дождевик'},
                {'left': 'wet path', 'right': 'мокрая тропинка'}
            ]
        }
    ]
    for exercise_id in ('a1.rainy-walk.05', 'a1.rainy-walk.04'):
        reading = next(exercise for exercise in unit['exercises'] if exercise['id'] == exercise_id)
        unit['exercises'].remove(reading)
        unit['exercises'].append(reading)


def build_a2_missing_keys(units):
    k = Kit('a2.missing-keys', 1)
    k.choice('Maya cannot find her keys. Where is the practical first place to check?',
             'She should check the bag and the table.',
             ['She should call tomorrow.', 'She should repair the road.', 'She should make a cake in the car.'],
             'Выберите близкое место и обычный порядок действий.',
             'A bag and a table are plausible places to check immediately.')
    k.cloze('Maya looked for the keys, but they were ___.', ['missing', 'nowhere to be found'],
            'Введите слово или выражение, которое означает «не найти».',
            'Missing and nowhere to be found describe that the object cannot be located.')
    k.assemble('Скажите: «Он положил ключи на кухонный стол».',
               ['He put the keys on the kitchen table.'],
               'Используйте Past Simple и место действия.',
               'Put is irregular; its present and past forms are the same.')
    k.read('Maya checked the bag, the coat and the kitchen table. Leo found the keys under the cat bed.\n\nWhere were the keys?',
           'Answer with five words.', ['under the cat bed', 'under the cat bed.'],
           'Найдите точное место в конце текста.',
           'Leo found the keys under the cat bed.')
    k.dialogue(['Leo: Have you checked the kitchen table?',
                'Maya: Yes, I have.',
                'Leo: They might be under the bag.'],
               'Ответьте за Maya: предположите место ключей без уверенности.',
               ['They might be under the cat bed.', 'They could be under the bag.'],
               'Use might or could для осторожной гипотезы.',
               'Might/could expresses possibility, not certainty.')
    k.write('Напишите Лео, что вы проверили сумку и ищете ключи в прихожей.',
            ['I have checked the bag and I am looking in the hallway.',
             'I checked the bag; now I am checking the hallway.'],
            'Назовите уже проверенное место и текущее действие.',
            'Present Perfect or Past Simple may show completed checking; Present Continuous shows the current search.')
    k.translate('Ключи могли остаться на кухне.',
                ['The keys might be in the kitchen.',
                 'The keys could be in the kitchen.',
                 'We may have left the keys in the kitchen.',
                 'We might have left the keys in the kitchen.'],
                'Выберите might/could или may для возможного места.',
                'A possibility is not presented as a confirmed fact.')
    k.open_response(WRITE,
                    'Друг пишет: “I have lost my keys. Where should I look?” Ответьте коротким сообщением: предложите два места для проверки и попросите сообщить, если ключи найдутся.',
                    ['Please check your coat pocket and the kitchen table. Let me know if you find the keys.',
                     'Try the hallway bag and the table. Please message me when you find them.'],
                    'Предложите два места и попросите ответить о результате.',
                    'Оба варианта дают конкретный совет и поддерживают обмен сообщениями.')
    k.open_response(WRITE,
                    'Для своей заметки о поиске ключей напишите два коротких предложения: что уже проверили и где поищете дальше.',
                    ['I checked my coat and the kitchen table. Next, I will look in my bag.',
                     'I checked the hallway bag. I will check my coat next.'],
                    'Назовите одну проверенную вещь и следующий конкретный шаг.',
                    'Первое предложение сообщает, что проверено; второе — следующий шаг.')
    k.read('Apartment repair desk notice\nThe repair desk is open from 14:00 to 17:00 on Tuesday. Bring your receipt; no appointment is needed.',
           'What should you bring, and when is the desk open?',
           ['a receipt; from 14:00 to 17:00 on Tuesday', 'your receipt; Tuesday from two to five'],
           'Найдите предмет после Bring и часы работы.',
           'Нужно взять чек; стойка открыта во вторник с 14:00 до 17:00.', as_reading_source=True)
    k.open_response(WRITE,
                    'Write a short account about looking for a lost library card. Facts: you checked your coat on Monday, then asked at the front desk.',
                    ['I could not find my library card on Monday, so I checked my coat. Then I asked at the front desk.',
                     'I lost my library card on Monday. I checked my coat and then asked at the front desk.'],
                    'Свяжите потерю карты с двумя последовательными действиями.',
                    'Оба варианта сообщают о проверке пальто и вопросе на стойке.')
    k.open_response(WRITE,
                    'A neighbour writes: “I found a key with a blue tag near the front door. Is it yours?” Reply: confirm it is yours, ask them to leave it at the front desk, and thank them.',
                    ['Yes, that is my key. Could you leave it at the front desk, please? Thanks for finding it.',
                     'I think it is mine; it has a blue tag. Please leave it at reception. Thank you.'],
                    'Подтвердите ключ, назовите место и поблагодарите.',
                    'Оба ответа подтверждают ключ с синей меткой и просят оставить его на стойке.')
    k.create(units, 'A2', 'Ключи пропали',
             'Поискать потерянную вещь и аккуратно сообщить о возможных местах.',
             'Past Simple подходит для завершённого действия при поиске. Might, could и may показывают предположение, а не подтверждённый факт. Если место неизвестно, назовите следующий практический шаг.\n\n'
             'The keys might be under the bag.',
             [], 'The keys might be under the cat bed.')


def build_a2_picnic_plan(units):
    k = Kit('a2.neighbourhood-picnic', 1)
    k.choice('The picnic is at 13:00. Which sentence gives the plan and a weather condition clearly?',
             'If it is sunny, we will meet in the park at 13:00.',
             ['We meet maybe park 13 sunny.', 'The picnic is perhaps tomorrow forever.', 'Everyone must choose the biggest umbrella.'],
             'Найдите условие и конкретное время.',
             'First conditional uses if + Present Simple, will + base verb.')
    k.cloze('If it rains, we ___ meet in the community room.', ['will'],
            'Введите вспомогательный глагол для второго действия.',
            'The result of a first conditional uses will.')
    k.assemble('Предложите принести бутерброды, если будет солнечно.',
               ['If it is sunny, I will bring sandwiches.'],
               'Сначала назовите условие, затем практическое действие.',
               'If + Present Simple, will + base verb.')
    k.read('The neighbours will have a picnic at 13:00. If it rains, they will use the community room. Maya will bring lemonade; Sam will bring sandwiches.\n\nWhere will the picnic happen if it rains?',
           'Answer with four words.', ['in the community room', 'at the community room'],
           'Найдите предложение после If it rains.',
           'The community room is the rain plan.')
    k.dialogue(['Maya: If it is sunny, we can meet outside.',
                'Sam: And if it rains?',
                'Maya: We can use the room. I will bring lemonade.'],
               'Ответьте за Sam: попросите каждый предложить по одной вещи.',
               ['Could everyone bring one useful item?', 'Can we decide who brings food and drinks?'],
               'Задайте практический вопрос о распределении вещей.',
               'A clear division of items makes the plan workable.')
    k.write('Напишите план пикника для соседей: время, место в хорошую погоду и запасной вариант.',
            ['We will meet in the park at 13:00 if it is sunny. If it rains, we will use the community room.',
             'If the weather is good, we will meet in the park at 13:00. If it rains, the community room is the backup plan.'],
            'Сначала назовите основное место, затем запасной вариант.',
            'A real plan has a trigger, a main action and a fallback.')
    k.translate('Если пойдёт дождь, мы встретимся в комнате.',
                ['If it rains, we will meet in the room.',
                 'We will meet in the room if it rains.',
                 'If it rains, we will use the community room.',
                 'We will use the community room if it rains.'],
                'Условие if может стоять до или после основного предложения.',
                'Keep will in the result, not in the if-clause.')
    k.open_response(WRITE,
                    'Maya пишет: “The forecast says rain later. Should we still meet in the park at one?” Ответьте коротким сообщением: подтвердите условный план и запасное место, затем попросите всех принести одну вещь.',
                    ['Let’s meet in the park at one if the weather stays fine. If it rains, we can use the community room. Could everyone bring one snack or drink?',
                     'The park is good for one if it is sunny. If it rains, we should move to the community room. Please bring a snack or drink.'],
                    'Назовите время, решение при дожде и одну просьбу.',
                    'Оба ответа подтверждают план, содержат запасной вариант и отвечают на вопрос Maya.')
    k.open_response(WRITE,
                    'Составьте две фразы для личного плана пикника: назовите основное место и запасной вариант на случай дождя.',
                    ['We will meet in the park at one. If it rains, we can use the community room.',
                     'The picnic will be in the park if the weather is good. If it rains, we can meet in the community room.'],
                    'Сначала назовите основное место, затем запасной вариант.',
                    'Оба варианта связывают место встречи с понятным планом на случай дождя.')
    k.read('Bus service update\nBus 12 stops at Market Street every twenty minutes until 18:00. After 18:00, use bus 8.',
           'Which bus should you take after 18:00?', ['bus 8', 'Bus 8'],
           'Найдите указание, которое начинается с After 18:00.',
           'После 18:00 нужно ехать на автобусе 8.', as_reading_source=True)
    k.open_response(WRITE,
                    'Write two connected sentences about a picnic changed by rain. Facts: the group moved to the community room; Maya brought lemonade.',
                    ['It rained, so we moved the picnic to the community room. Maya brought lemonade.',
                     'Because it rained, we had the picnic in the community room. Maya brought lemonade.'],
                    'Назовите причину смены места и что принесла Maya.',
                    'Оба варианта связывают дождь, запасное место и напиток Maya.')
    k.open_response(WRITE,
                    'Maya writes: “Can you bring cups and plates to the picnic on Sunday? We will meet at one.” Reply: confirm you can bring plates, offer cups too, and confirm the time.',
                    ['Yes, I can bring plates and cups on Sunday. See you at one.',
                     'I will bring the plates and some cups. I will meet you at one on Sunday.'],
                    'Подтвердите две вещи и время встречи.',
                    'Оба ответа подтверждают принадлежности и воскресную встречу в час.')
    k.create(units, 'A2', 'План пикника с запасным вариантом',
             'Договориться о пикнике и понятном плане на случай дождя.',
             'First Conditional описывает реальное условие в будущем: if + Present Simple, will + base verb. Хороший план называет основное место, погодное условие и запасной вариант.\n\n'
             'If it rains, we will use the community room.',
             [], 'We will meet in the park if the weather is good.')


def build_b1_surprise_party(units):
    k = Kit('b1.neighbour-surprise-day', 1)
    k.choice('Maya wants to organise a quiet surprise for Sam. Which answer is considerate and practical?',
             'We could meet in the garden and keep the plan small.',
             ['We should make him guess every detail all day.', 'The surprise will be better if nobody tells him what he likes.', 'People should not be invited if they prefer quiet plans.'],
             'Выберите небольшой план и учтите предпочтения человека.',
             'Could suggests a practical option without pretending to know Sam’s preference.')
    k.cloze('We ___ get Sam to help with the decorations; it should be a surprise.', ['should not', 'shouldn’t'],
            'Выберите форму, обозначающую нежелательное действие.',
            'Should not expresses advice in a practical plan.')
    k.assemble('Предложите встретиться в саду перед обедом.',
               ['We could meet in the garden before lunch.'],
               'Используйте Could и конкретное время.',
               'Could предлагает вариант и makes the plan easy to discuss.')
    k.read('The neighbours agreed on a simple plan. Sam believed they were meeting for tea. Maya prepared sandwiches, and Leo brought two folding chairs. Everyone hid the chairs behind the garden shed until Sam arrived.\n\nWhy were the chairs hidden?',
           'Answer with four words.', ['to keep the surprise'],
           'Найдите цель действия с chairs.',
           'The chairs were hidden to keep Sam from seeing the plan.')
    k.dialogue(['Maya: Sam likes small gatherings.',
                'Leo: A big surprise may be too much.',
                'Maya: I agree. What could we organise instead?'],
               'Предложите небольшой вариант сюрприза для спокойного человека.',
               ['We could organise a quiet lunch with a few neighbours.',
                'A small lunch in the garden would fit his preference.'],
               'Назовите размер и место встречи.',
               'The answer links the plan to Sam’s preference without insulting anyone.')
    k.write('Напишите Maya план праздника: место, количество гостей и один способ сохранить сюрприз.',
            ['We could keep the party small and meet in the garden. Please keep the plan quiet until Saturday.',
             'A small lunch in the garden would fit Sam’s preference. Let us not tell him the details before Saturday.'],
            'Укажите место, размер группы и ограничение для сюрприза.',
            'A calm plan describes the number of people and the information that should stay private.')
    k.translate('Давайте сохраним мероприятие небольшим и встретимся в саду.',
                ['Let’s keep the event small and meet in the garden.',
                 'We could keep the event small and meet in the garden.',
                 'Let us keep the event small and meet in the garden.'],
                'Let’s или could оба подходят для предложения.',
                'Small and specific plans are easier to arrange.')
    k.open_response(WRITE,
                    'Вы организуете тихое собрание для соседки. Напишите короткий план: место, примерное число участников и один способ сообщить приглашение без испорченного сюрприза.',
                    ['We could meet in the garden with five or six neighbours. Let us send the invitations privately and tell everyone not to mention the plan.'],
                    'Используйте Could для предложения и назовите практическую меру конфиденциальности.',
                    'Модель учитывает предпочтение человека и не превращает сюрприз в наказание.')
    k.create(units, 'B1', 'Небольшой сюрприз для соседа',
             'Спланировать тихое спокойное мероприятие с понятными ограничениями.',
             'Could и would помогают предлагать варианты. Past Simple сообщает о завершённой подготовке; при изменении плана укажите причину. Учитывайте предпочтения человека и не предполагайте, что ему понравится любой сюрприз.\n\n'
             'We could keep the event small and meet in the garden.',
             [], 'A small lunch in the garden would fit Sam’s preference.')


def build_b1_neighbour_project(units):
    k = Kit('b1.neighbour-project', 1)
    k.choice('The group wants to improve the community garden. Which answer states a concern and a practical next step?',
             'I am a little concerned that we may not have enough tools. Could we check the shed first?',
             ['Nobody knows how to garden.', 'The project is a bad idea.', 'We should start without checking anything.'],
             'Назовите конкретное опасение и предложите проверку.',
             'I am concerned that expresses caution without blaming people.')
    k.cloze('I am concerned ___ the shed may not contain enough tools.', ['that'],
            'Введите союз перед целым предложением.',
            'That introduces the reason for concern.')
    k.assemble('Предложите сначала проверить сарай на наличие инструментов.',
               ['Could we check the shed for tools first?'],
               'Используйте Could we и конкретное место.',
               'Could we check… is a polite practical question.')
    k.read('Community garden plan\n1. Check the shed at 09:00.\n2. Count the gloves and watering cans.\n3. If more tools are needed, ask the library about a small loan.\n4. Start at 10:00.',
           'Which step comes after checking the shed? Answer with a noun phrase.', ['count the gloves and watering cans'],
           'Найдите пункт сразу после 09:00.',
           'After the shed check, the team counts the gloves and watering cans.')
    k.dialogue(['Maya: We could start planting at nine.',
                'Sam: I am concerned that the tools are still in the library.',
                'Maya: Could we check the shed and call the library first?'],
               'Ответьте за Sam: обозначьте риск и предложите две проверки.',
               ['I am concerned that we may not have enough gloves. Could we count the tools first?',
                'Could we check the shed because we may not have enough watering cans?'],
               'Свяжите сомнение с конкретной проверкой.',
               'This kind of answer separates a possibility from a confirmed fact.')
    k.open_response(WRITE,
                    'В чате сада Maya пишет: “We should start planting before ten so we can finish early.” Ответьте в двух-трёх предложениях: признайте пользу раннего старта, объясните возможный риск с инструментами и предложите следующий шаг.',
                    ['Starting early would help us finish on time, but I am concerned that we may not have enough tools. Could we count them in the shed at nine and ask the library for more if needed?',
                     'I see why you want to start early. Let’s check the tools in the shed first, then contact the library if anything is missing.'],
                    'Укажите пользу предложения, возможное ограничение и конкретный следующий шаг.',
                    'Модель отвечает на чужое предложение и связывает опасение с практическим действием.')
    k.translate('Я беспокоюсь, что инструментов может не хватить. Можем сначала проверить сарай?',
                ['I am concerned that we may not have enough tools. Could we check the shed first?',
                 'I’m a little concerned that we may not have enough tools. Could we check the shed first?'],
                'May передаёт возможность, Could we задаёт проверку.',
                'The concern is cautious, not a claim that no tools exist.')
    k.open_response(WRITE,
                    'В переписке о книжном обмене Robin пишет: “The small room is easier to manage.” Ответьте в двух-трёх предложениях: признайте преимущество, укажите, что места может не хватить, и предложите проверить вместимость.',
                    ['The smaller room would be easier to manage, but it may not have enough space. Could we check its capacity before we confirm the room?',
                     'I understand. We should also check how many people the room can hold before we make the booking.'],
                    'Отреагируйте на мнение и предложите проверку до окончательного решения.',
                    'Варианты сохраняют чужую точку зрения и добавляют проверяемый следующий шаг.')
    k.read('Community repair session\nThe group will use the library workshop on Tuesday because the community room is being painted. The library has one worktable for six people. Volunteers should ask the coordinator before bringing larger items.',
           'Why will the group meet at the library, and what should volunteers check before bringing?',
           ['the community room is being painted; ask the coordinator about larger items',
            'because the community room is being painted; whether larger items are allowed'],
           'Соедините причину смены места с ограничением для больших предметов.',
           'Комнату красят; перед тем как принести крупные предметы, нужно спросить координатора.',
           as_reading_source=True)
    k.read('Garden project update\nThe team cleared the path and labelled the seed boxes on Saturday. The water supply check is scheduled for Friday. The coordinator will confirm the planting day after the check.',
           'Which part of the plan is still unconfirmed, and what will the coordinator wait for?',
           ['the planting day; the water supply check',
            'when planting will happen; the Friday water supply check'],
           'Найдите, что будет подтверждено после проверки в пятницу.',
           'День посадки объявят после проверки водоснабжения.', as_reading_source=True)
    k.open_response(WRITE,
                    'Write a connected two- or three-sentence update for garden volunteers. Facts: the compost delivery is delayed until Friday; volunteers can prepare the beds on Thursday; the coordinator will confirm the planting time after delivery.',
                    ['The compost will arrive on Friday, so we can prepare the beds on Thursday. The coordinator will confirm the planting time after the delivery.',
                     'The compost delivery is delayed until Friday. We can prepare the beds on Thursday, and the coordinator will confirm when planting can start.'],
                    'Сохраните перенос доставки, подготовку грядок и порядок подтверждения времени.',
                    'Оба варианта используют только заданные факты и называют следующий шаг.')
    k.open_response(WRITE,
                    'Write a short connected notice for a community book swap. Facts: the room holds twenty people; register before Thursday; each visitor may bring up to five books. Explain why registration helps.',
                    ['The room can hold twenty people, so please register by Thursday. Each visitor may bring up to five books, which will help us plan the tables.',
                     'Please register before Thursday because the room has space for twenty people. You can bring up to five books, and registration will help us prepare the tables.'],
                    'Укажите вместимость, срок регистрации, лимит книг и практическую причину.',
                    'Оба варианта связывают регистрацию с планированием помещения.')
    k.open_response(WRITE,
                    'Alex writes in the garden chat: “Could we plant on Thursday morning?” Reply in two or three sentences: acknowledge the idea, explain that the compost arrives Friday, and suggest preparing the beds on Thursday before confirming planting.',
                    ['That sounds like a good plan. The compost arrives on Friday, so we could prepare the beds on Thursday and confirm the planting time after delivery.',
                     'Thursday morning could work for bed preparation. Since the compost arrives on Friday, let’s confirm the planting time after it gets here.'],
                    'Признайте предложение, сообщите о доставке и предложите последовательный следующий шаг.',
                    'Оба ответа реагируют на идею и не назначают посадку до доставки компоста.')
    k.open_response(WRITE,
                    'The community workshop coordinator asks: “Which volunteers can help with Friday setup?” Reply that you can help after six, ask to start setup at 18:30, and thank the coordinator.',
                    ['I can help after six on Friday. Could we start setting up at 18:30? Thanks for organising this.',
                     'I am free after 18:00 on Friday. Would 18:30 work for setup? Thank you for arranging it.'],
                    'Сообщите доступность, предложите время и поблагодарите.',
                    'Оба ответа сообщают о доступности после шести и предлагают начать в 18:30.')
    k.create(units, 'B1', 'План общего сада',
             'Обозначить ограничение и предложить проверку для общего проекта.',
             'I am concerned that мягко обозначает опасение. May, might и could говорят о возможной, а не подтверждённой проблеме. Практичный план включает проверку, запасной вариант и время начала.\n\n'
             'I am concerned that we may not have enough tools. Could we check the shed first?',
             [], 'We can count the tools at nine and start at ten.')


def build_b2_lunch_tradeoff(units):
    k = Kit('b2.lunch-space', 1)
    k.choice('A community lunch needs a quiet corner and enough seats. Which recommendation balances both needs?',
             'We could use the back room for quiet conversation and keep the first five seats in the main hall.',
             ['The quietest room is always the correct room for everyone.', 'There is no reason to think that seating matters.', 'We should remove every chair and continue.'],
             'Найдите решение, которое учитывает оба требования.',
             'A split arrangement can balance a quiet area and sufficient seating.')
    k.cloze('The back room would be quieter, ___ it may not hold the whole group.', ['but', 'whereas'],
            'Введите союз сопоставления преимуществ и ограничения.',
            'Whereas or but can contrast quietness with capacity.')
    k.assemble('Кратко сопоставьте тишину комнаты и её вместимость.',
               ['The back room is quiet but small.'],
               'Назовите преимущество и ограничение комнаты.',
               'But contrasts a quiet benefit with the room’s limited capacity.')
    k.read('Lunch layout\nThe back room is quiet and holds 12 people. The main hall holds 30 and is close to the kitchen. The organiser can reserve both, but the back room needs to remain accessible.\n\nWhy might the group divide the lunch between both rooms?',
           'Answer in three words.', ['noise and capacity', 'capacity and noise'],
           'Сопоставьте основное ограничение и преимущество комнаты.',
           'The rooms differ in noise level and capacity.')
    k.dialogue(['Maya: The back room is quiet.',
                'Sam: It may be too small for all 30 people.',
                'Maya: We could use a mixed layout.'],
               'Предложите два способа разместить гостей без универсального решения.',
               ['We could keep small conversations in the back room and use the hall for the rest.',
                'A mixed layout could give quiet space to a few people while keeping the larger group in the hall.'],
               'Разделите группы по их непосредственной потребности.',
               'A mixed layout addresses both quietness and capacity.')
    k.write('Напишите рекомендацию по размещению обеда: тихая зона на 12 человек и общий зал для остальных.',
            ['We could reserve the back room for twelve quiet seats and use the main hall for the rest. This would balance noise and capacity.',
             'The back room could provide a quiet area, while the main hall could accommodate the larger group.'],
            'Сравните преимущества и назовите число человек.',
            'A recommendation should explain which need each space serves.')
    k.translate('Закрытая комната тихая, однако она может не вместить всех гостей.',
                ['The back room is quiet, but it may not hold all the guests.',
                 'The back room is quiet; however, it may not hold all the guests.',
                 'The back room is quiet, whereas it may not hold all the guests.'],
                'Сохраните преимущество и осторожное ограничение.',
                'May or may not marks uncertainty instead of a claim of fact.')
    k.open_response(WRITE,
                    'Организатор обеда выбирает между тихой комнатой на 12 мест и общим залом на 30 мест. Напишите рекомендацию в четырёх предложениях: учтите тишину, вместимость, доступ к кухне и предложите проверяемое решение.',
                    ['We could reserve the back room for quiet conversation and use the main hall for the larger group. The back room would be quieter, but it may not hold everyone; the hall is larger and closer to the kitchen. We can ask twelve people who prefer a quiet space to use the smaller room and confirm the layout before lunch.'],
                    'Сопоставьте преимущества двух зон и назовите конкретную проверку.',
                    'Модель treats space as a constrained choice and invites confirmation rather than assumption.')
    k.create(units, 'B2', 'Обед в двух залах',
             'Сопоставить тишину, вместимость и доступность и предложить проверяемое решение.',
             'Whereas и while помогают сопоставить варианты, may и might отмечают неопределённость. Рекомендация B2 называет критерии, признаёт ограничение и предлагает проверку вместо уверенного универсального решения.\n\n'
             'The back room is quieter, but it may not hold the whole group.',
             [], 'A mixed layout could balance quiet space and capacity.')
