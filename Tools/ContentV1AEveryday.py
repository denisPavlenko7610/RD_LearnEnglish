from UnitKit import Kit


def build_v1a_everyday(units):
    build_introductions(units)
    build_shopping(units)
    build_returns(units)
    build_directions(units)
    build_phone_calls(units)
    build_household_repairs(units)


def build_introductions(units):
    k = Kit('b1.meet-new-people', 1)
    k.choice('At a community group: “I work in design, and I am ___ in local history.”',
             'interested', ['interesting', 'interest', 'interests'],
             'После be здесь нужно прилагательное.',
             'Interested in описывает интерес человека; interesting — то, что вызывает интерес.')
    k.cloze('I am new to the group, and I am ___ in learning about local history.', ['interested'],
            'После interested используйте in.',
            'Interested in learning — заинтересован в том, чтобы узнать больше.')
    k.assemble('Познакомьтесь с участниками группы: «Я здесь впервые».', ["I'm new to the group."],
               'Начните с I\'m new…',
               "I'm new to the group. — Я впервые в этой группе.")
    k.read('At a weekend history walk, Nina works in design. She joined because she wants to learn about old buildings.',
           'What is Nina’s job? Answer with two words.', ['works in design'],
           'Найдите предложение с Nina works…',
           'Nina works in design. Причина участия — интерес к старым зданиям.')
    k.dialogue(['Maya: Hi, I’m Maya. Is this your first time here?',
                'Alex: Yes, it is. I work in design.',
                'Maya: We talk about local history and visit old buildings.'],
               'Вы впервые на встрече клуба. Скажите, что вы здесь впервые, и спросите, чем группа занимается по выходным.',
               ["I'm new here. What does the group do at weekends?",
                "Yes, it's my first time. What do you do at weekends?"],
               'Сначала скажите, что вы здесь впервые; затем задайте вопрос о занятиях группы.',
               'Краткое представление и вопрос по теме помогают начать знакомство.')
    k.write('Карточка участника: вы работаете в дизайне и интересуетесь местной историей. Кратко представьтесь новому участнику.',
            ["I'm new to the group. I work in design, and I'm interested in local history.",
             "I work in design and I'm interested in local history."],
            'Соедините занятие и интерес с помощью I work… и I’m interested in…',
            'Представление сообщает два факта, которые собеседнику удобно поддержать вопросом.')
    k.translate('Я работаю в дизайне и интересуюсь местной историей.',
                ["I work in design, and I'm interested in local history.",
                 'I work in design, and I am interested in local history'],
                'Для интереса используйте be interested in.',
                'I work in design. I’m interested in local history.')
    k.write('Вы впервые пришли в группу выходных прогулок. Вы работаете в IT и любите пешие маршруты. Представьтесь и спросите о любимом маршруте собеседника.',
            ["I'm new to the group. I work in IT, and I enjoy walking. What is your favourite route?",
             "I work in IT and enjoy walking. What is your favorite route?"],
            'Назовите знакомство, занятие и интерес; задайте один вопрос.',
            'Здесь та же схема представления используется в новом контексте — группе прогулок.',
            review=('На встрече книжного клуба вы работаете в дизайне и любите историю. Представьтесь и спросите, какие книги нравятся собеседнику: ___',
                    'Можно назвать работу и интерес, затем задать простой открытый вопрос.'))
    k.create(units, 'B1', 'Познакомиться в новой группе',
             'Кратко представиться на встрече клуба и задать собеседнику вопрос по теме.',
             'Для знакомства назовите один факт о себе и интерес. Затем задайте простой открытый вопрос.\n\n'
             "I'm new to the group. — Я впервые в этой группе.\nI'm interested in local history. — Я интересуюсь местной историей.",
             [], "I'm new to the group. I'm interested in local history.")


def build_shopping(units):
    k = Kit('a2.shop-for-items', 1)
    k.choice('A shopper wants to check whether a backpack comes in a smaller size. What should they ask?',
             'Do you have this in a smaller size?',
             ['Is this smaller size?', 'Have you got smaller?', 'Do you has a smaller size?'],
             'Используйте Do you have…? и назовите нужный размер.',
             'Do you have this in a smaller size? — естественный вопрос о наличии другого размера.')
    k.cloze('I like this bag, but I need ___ colour. (другой)', ['another'],
            'Перед существительным в единственном числе используйте another.',
            'Another colour — другой цвет.')
    k.assemble('Попросите примерить вещь: «Могу я это примерить?»', ['Could I try this on?'],
               'Начните с Could I…', 'Try this on — примерить эту вещь.')
    k.read('Shop notice: Small backpacks cost £18. Medium backpacks cost £22. A rain cover costs £4 extra.',
           'How much is a medium backpack, and is the rain cover included?',
           ['A medium backpack costs £22, and the rain cover costs an extra £4.',
            'It is £22; the rain cover is extra.'],
           'Сопоставьте цену medium backpacks с отдельной строкой о rain cover.',
           'Средний рюкзак стоит £22, а дождевой чехол оплачивается дополнительно.',
           as_reading_source=True)
    k.dialogue(['Customer: I’m looking for a small backpack for a day trip.',
                'Assistant: This one is light, and it has two side pockets.',
                'Customer: Do you have it in blue?'],
               'Ответьте за сотрудника магазина: сообщите, что синего цвета нет, но есть зелёный.',
               ["We don't have it in blue, but we have it in green.",
                'It is not available in blue, but we have a green one.'],
               'Сначала отрицательно ответьте про синий цвет, затем предложите зелёный.',
               'Ответ сохраняет обе части информации: нужного цвета нет, другой вариант есть.')
    k.write('Вы выбираете рюкзак в магазине. Спросите, есть ли эта модель в среднем размере.',
            ['Do you have this backpack in a medium?', 'Is this backpack available in a medium?'],
            'Можно начать с Do you have…?',
            'Вежливый вопрос уточняет наличие конкретной модели и размера.')
    k.translate('Эта сумка стоит дешевле?',
                ['Is this bag cheaper?', 'Does this bag cost less?'],
                'Сравните цену с другим вариантом.',
                'Is this bag cheaper? и Does this bag cost less? передают один вопрос о цене.')
    k.write('Вы выбираете дождевик для прогулки. Спросите, есть ли эта модель в среднем размере.',
            ['Do you have this jacket in a medium?', 'Is this jacket available in a medium?'],
            'Используйте тот же вопрос о наличии, назвав другую вещь.',
            'В новом контексте уточняется размер дождевика, а не рюкзака.',
            review=('Вы покупаете рабочую сумку. Спросите, есть ли эта модель в чёрном цвете: ___',
                    'Сохраните в вопросе модель вещи и нужный цвет.'))
    k.create(units, 'A2', 'Выбрать подходящую вещь',
             'Уточнить наличие, размер, цвет и цену товара перед покупкой.',
             'Для товара используйте Do you have…? или Is it available…? Чтобы уточнить примерку, спросите Could I try this on?\n\n'
             'Do you have this in a smaller size? — У вас есть это в меньшем размере?',
             [], 'Do you have this backpack in a medium?')


def build_returns(units):
    k = Kit('b1.return-refund', 1)
    k.choice('A jacket has a broken zip. Which is a polite way to ask for help?',
             'Could I return it for a refund, please?',
             ['Give me the money now.', 'I want money because broken.', 'You must pay me.'],
             'Назовите действие с вещью и вежливую просьбу.',
             'Could I return it for a refund, please? — вежливая просьба о возврате денег.')
    k.cloze('I still have the ___. I bought the jacket last week.', ['receipt'],
            'Нужен документ, подтверждающий покупку.',
            'A receipt — чек.')
    k.assemble('Попросите вернуть деньги: «Можно мне оформить возврат, пожалуйста?»',
               ['Could I get a refund, please?'], 'Начните с Could I…',
               'Could I get a refund, please? — вежливая просьба о возврате денег.')
    k.read('Return policy: Bring the item and receipt within 14 days. Refunds go to the original payment method.',
           'Where does the refund go? Use three words.', ['the original payment method'],
           'Найдите предложение со словом Refunds.',
           'По правилам деньги возвращают на первоначальный способ оплаты.')
    k.dialogue(['Customer: I bought this kettle on Monday, but it does not switch on.',
                'Assistant: I’m sorry about that. Do you have the receipt?',
                'Customer: Yes, I do. Could I return it for a refund?'],
               'Ответьте за сотрудника: подтвердите, что чек подходит, и попросите показать его.',
               ['Yes, that is fine. Could I see the receipt, please?',
                'Yes, the receipt is fine. May I see it, please?'],
               'Подтвердите возможность возврата, затем попросите показать чек.',
               'Короткая вежливая просьба помогает перейти к проверке покупки.')
    k.write('Роль: куртка куплена на прошлой неделе, молния сломана, чек у вас. Попросите вернуть вещь и получить refund.',
            ['The jacket has a broken zip. Could I return it for a refund?',
             'I bought this jacket last week, but the zip is broken. Could I get a refund?'],
            'Кратко назовите проблему и задайте вежливый вопрос с Could I…?',
            'Сообщите наблюдаемую проблему и отдельно попросите о возврате денег.')
    k.translate('Я купил это на прошлой неделе, но молния сломана.',
                ['I bought it last week, but the zip is broken.',
                 'I bought it last week, but the zipper is broken.'],
                'Для покупки укажите завершённое время: last week.',
                'Past Simple сообщает, когда вы купили вещь; zip/zipper называет поломку.')
    k.write('Онлайн-заказ: кружка приехала треснутой. Напишите продавцу, что случилось, и попросите возврат денег.',
            ['The mug arrived cracked. Could I get a refund, please?',
             'My mug arrived with a crack. Could you refund the cost, please?'],
            'Опишите состояние при получении и задайте вежливый вопрос о возврате.',
            'Тот же навык применяется к повреждённой посылке, а не к покупке в магазине.',
            review=('Вы получили повреждённую настольную лампу по почте. Кратко опишите проблему и попросите вернуть деньги: ___',
                    'Укажите, что повреждение было при получении, затем вежливо попросите refund.'))
    k.create(units, 'B1', 'Попросить обмен или возврат денег',
             'Объяснить причину возврата покупки и вежливо попросить о подходящем решении.',
             'Сначала назовите проверяемую проблему и факт покупки, затем попросите обмен или возврат.\n\n'
             'Could I return it for a refund? — Можно вернуть это и получить деньги обратно?',
             [], 'Could I return this jacket for a refund? The zip is broken.')


def build_directions(units):
    k = Kit('a2.ask-directions', 1)
    k.choice('A visitor needs directions to the library. Which question is clear and polite?',
             'Could you tell me how to get to the library?',
             ['Could you say me where library?', 'How I get library to?', 'Tell me the library.'],
             'Начните с Could you tell me…?',
             'Could you tell me how to get to…? — вежливый вопрос о маршруте.')
    k.cloze('The post office is ___ the bank and the café.', ['between'],
            'Нужен предлог для места между двумя объектами.',
            'Between the bank and the café — между банком и кафе.')
    k.assemble('Спросите, как пройти к музею: «Как мне дойти до музея?»',
               ['How do I get to the museum?'], 'Начните с How do I get…?',
               'How do I get to…? — простой вопрос о маршруте.')
    k.read('From the station, walk straight to the bridge. Cross it and turn left. The library is beside the post office.',
           'Which way should you turn at the bridge, and where is the library?',
           ['Turn left at the bridge; the library is beside the post office.',
            'At the bridge, turn left. The library is next to the post office.'],
           'Найдите действие после Cross it и ориентир в предложении о библиотеке.',
           'После моста нужно повернуть налево; библиотека находится рядом с почтой.',
           as_reading_source=True)
    k.dialogue(['Visitor: Excuse me, how do I get to the community centre?',
                'Local resident: Go straight ahead and turn right at the bridge.',
                'Visitor: Is it next to the park?'],
               'Ответьте за местного жителя: подтвердите, что центр находится рядом с парком.',
               ['Yes, it is next to the park.', 'Yes, the centre is beside the park.'],
               'Подтвердите место с помощью Yes, it is…',
               'Next to и beside обозначают, что объекты находятся рядом.')
    k.write('Вы не расслышали название улицы. Попросите собеседника повторить его.',
            ['Could you say the street name again, please?',
             'Could you repeat the name of the street, please?'],
            'Начните с Could you…? и попросите повторить.',
            'Вежливое уточнение помогает продолжить маршрут, если название не расслышали.')
    k.translate('Пройдите мимо банка и поверните направо.',
                ['Go past the bank and turn right.', 'Walk past the bank and turn right.'],
                'Сначала назовите ориентир, затем направление поворота.',
                'Go past the bank — пройдите мимо банка; turn right — поверните направо.')
    k.write('Вы стоите у автобусной станции и ищете городской музей. Спросите у прохожего, как туда пройти.',
            ['Could you tell me how to get to the city museum?',
             'How do I get to the city museum, please?'],
            'Используйте вежливый вопрос о маршруте.',
            'Новый маршрут начинается от автобусной станции и ведёт в городской музей.',
            review=('Вы у входа в парк и ищете остановку. Спросите, как до неё дойти: ___',
                    'Назовите нужное место и попросите объяснить маршрут.'))
    k.create(units, 'A2', 'Спросить дорогу в городе',
             'Вежливо спросить маршрут, понять ориентиры и уточнить непонятное название.',
             'Вежливый вопрос можно начать с Could you tell me…? Для маршрута полезны go straight, turn left/right и go past.\n\n'
             'Could you tell me how to get to the library? — Не подскажете, как пройти к библиотеке?',
             [], 'Could you tell me how to get to the library?')


def build_phone_calls(units):
    k = Kit('a2.phone-calls', 1)
    k.choice('You are calling a class organiser. What is a clear way to state your purpose?',
             'I’m calling to ask about the Saturday class.',
             ['I call for asking class Saturday.', 'I am call about Saturday class.', 'I calling to class.'],
             'Используйте I’m calling to… и назовите тему звонка.',
             'I’m calling to ask about… ясно объясняет причину звонка.')
    k.cloze('Could you ___ the start time, please? I did not hear it.', ['repeat'],
            'Нужно попросить собеседника сказать время ещё раз.',
            'Could you repeat…? — вежливая просьба повторить информацию.')
    k.assemble('Спросите: «Можно поговорить с организатором занятия?»',
               ['Could I speak to the class organiser?'], 'Начните с Could I speak…?',
               'Could I speak to…? — вежливая просьба соединить с человеком.')
    k.read('Message from the community centre: The Saturday class now starts at 6:30 p.m. Please call if you cannot attend.',
           'What time does the class start now? Write the time in digits.', ['6:30', '6.30', '18:30'],
           'Найдите время после starts at.',
           'Занятие начинается в 6:30 вечера; раньше время было другим.')
    k.dialogue(['Organiser: Good afternoon, community centre.',
                'Caller: Hello. I’m calling to ask about the Saturday class.',
                'Organiser: Of course. What would you like to know?'],
               'Спросите, осталось ли место в субботней группе.',
               ['Is there still a place in the Saturday group?',
                'Do you still have a place in the Saturday class?'],
               'Спросите о наличии свободного места в группе.',
               'Is there still a place…? подходит для уточнения свободных мест.')
    k.write('Вы звоните в общественный центр узнать о занятии в субботу. Кратко объясните причину звонка.',
            ['I’m calling to ask about the Saturday class.',
             'I am calling to ask about the class on Saturday.'],
            'Начните с I’m calling to ask about…',
            'В первой фразе звонка кратко назовите его цель.')
    k.translate('Не могли бы вы перезвонить после пяти?',
                ['Could you call me back after five?', 'Could you call me back after 5?'],
                'Для просьбы используйте Could you…?',
                'Call me back — перезвонить мне.')
    k.write('Вы звоните в библиотеку узнать время закрытия сегодня. Попросите назвать время.',
            ['Could you tell me what time the library closes today?',
             'What time does the library close today, please?'],
            'Задайте вежливый вопрос с Could you tell me…?',
            'По телефону уточняется время работы библиотеки, а не расписание занятия.',
            review=('Вы звоните в мастерскую узнать, открыта ли она в субботу. Спросите об этом: ___',
                    'Кратко назовите день и задайте вопрос о часах работы.'))
    k.create(units, 'A2', 'Позвонить и уточнить информацию',
             'Начать короткий звонок, назвать его цель и переспросить важную деталь.',
             'В начале звонка назовите его цель: I’m calling to ask about… Если информацию не расслышали, вежливо попросите повторить.\n\n'
             'I’m calling to ask about the Saturday class. — Я звоню узнать о субботнем занятии.',
             [], 'I’m calling to ask about the Saturday class.')


def build_household_repairs(units):
    k = Kit('b1.household-repair', 1)
    k.choice('The tap leaks only when it is running. Which report states an observation, not an unconfirmed cause?',
             'Water appears under the sink when the tap is running.',
             ['The pipe is definitely broken inside the wall.', 'The whole kitchen needs new plumbing.', 'The building has a serious fault.'],
             'Опишите то, что вы действительно наблюдаете.',
             'Нейтральное описание отделяет наблюдаемый факт от предположения о причине.')
    k.cloze('The kitchen tap has been ___ since this morning.', ['leaking'],
            'Нужно слово для небольшого постоянного вытекания воды.',
            'Leaking описывает, что вода постепенно вытекает.')
    k.assemble('Попросите осмотреть неисправность на этой неделе.',
               ['Could someone look at it this week?'], 'Начните с Could someone…?',
               'Look at it — осмотреть проблему; this week задаёт удобный срок.')
    k.read('Building notice: Please report water leaks to the caretaker. For a visit, give a time when someone can open the door.',
           'What should residents give the caretaker? Use two words.', ['a time', 'time available'],
           'Найдите, какую информацию просят назвать для визита.',
           'Для визита нужно сообщить удобное время, когда кто-то сможет открыть дверь.')
    k.dialogue(['Caretaker: Oak Street Repairs. How can I help?',
                'Resident: The kitchen tap has been leaking since this morning.',
                'Caretaker: I can arrange a visit. When will someone be home?'],
               'Ответьте за жильца: в пятницу вы будете дома после четырёх.',
               ['Someone will be home on Friday after four.',
                'I will be home after four on Friday.'],
               'Назовите день и время, когда сможете открыть дверь.',
               'Ответ сообщает только доступное время и не утверждает, что ремонт уже выполнен.')
    k.write('Сообщение управляющему: кухонный кран подтекает с утра. Опишите наблюдение и попросите осмотр на этой неделе.',
            ['The kitchen tap has been leaking since this morning. Could someone look at it this week?',
             'There has been a leak from the kitchen tap since this morning. Could someone check it this week?'],
            'Сначала сообщите, что именно происходит и когда это началось; затем попросите осмотр.',
            'Сообщите факт без догадки о причине и назовите подходящий следующий шаг.')
    k.translate('Вода появляется под раковиной, когда работает стиральная машина.',
                ['Water appears under the sink when the washing machine is running.',
                 'There is water under the sink when the washing machine is running.'],
                'Опишите наблюдение и условие, при котором оно происходит.',
                'When the washing machine is running задаёт условие наблюдения.')
    k.write('Стиральная машина останавливается во время полоскания. Напишите мастеру, что происходит, и попросите проверить её на этой неделе.',
            ['The washing machine stops during the rinse cycle. Could someone check it this week?',
             'My washing machine stops during the rinse cycle. Could you look at it this week?'],
            'Назовите момент остановки и попросите проверить машину.',
            'Перенесите описание проблемы с крана на другой бытовой прибор.',
            review=('Радиатор в гостиной не нагревается после включения отопления. Опишите это и попросите о визите мастера: ___',
                    'Укажите наблюдаемую проблему и попросите о конкретном следующем шаге.'))
    k.create(units, 'B1', 'Описать бытовую неисправность',
             'Сообщить наблюдаемые признаки домашней проблемы и договориться о проверке.',
             'Отделяйте наблюдение от предположения о причине: укажите, что происходит и когда. Затем попросите осмотр или назовите удобное время визита.\n\n'
             'The tap has been leaking since this morning. — Кран подтекает с утра.',
             [], 'The tap has been leaking since this morning.')