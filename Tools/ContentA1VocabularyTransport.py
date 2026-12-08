from UnitKit import Kit

DESCRIPTORS = ('a1.vocabulary.range', 'a1.reading.orientation')


def extend_bus_vocabulary(units):
    k = Kit('a1.bus-vocabulary', 1)
    k.lex('taxi', 'такси', 'words',
          'Let’s take a ___ to the airport. (Поедем в аэропорт на такси. Начните с t.)',
          'The ___ is waiting outside. (Такси ждёт снаружи. Начните с t.)',
          'Taxi — такси. Take a taxi — поехать на такси; by taxi — на такси.')
    k.lex('train', 'поезд', 'words',
          'The ___ to London leaves at ten. (Поезд до Лондона отправляется в десять. Начните с t.)',
          'I go to work by ___. (Я езжу на работу на поезде. Начните с t.)',
          'Train — поезд. By train — на поезде, без артикля.')
    k.lex('tram', 'трамвай', 'words',
          'There is a ___ every ten minutes. (Трамвай ходит каждые десять минут. Начните с t.)',
          'I take the ___ to the market. (Я еду на рынок на трамвае. Начните с t.)',
          'Tram — трамвай.')
    k.lex('airport', 'аэропорт', 'words',
          'The bus to the ___ leaves from stop B. (Автобус в аэропорт отходит от остановки B. Начните с a.)',
          'We arrive at the ___ at six. (Мы приезжаем в аэропорт в шесть. Начните с a.)',
          'Airport — аэропорт. Arrive at the airport — прибыть в аэропорт.')
    k.lex('journey', 'поездка, путь', 'words',
          'The ___ to the city takes an hour. (Поездка до города занимает час. Начните с j.)',
          'Have a good ___! (Приятной поездки! Начните с j.)',
          'Journey — поездка из одного места в другое. Слово journey чаще описывает путь, а trip — короткую поездку.')
    k.lex('traffic', 'транспортный поток, пробки', 'words',
          'There is a lot of ___ in the morning. (Утром много транспорта на дорогах. Начните с t.)',
          'The bus is late because of the ___. (Автобус опаздывает из-за пробок. Начните с t.)',
          'Traffic — движение транспорта, пробки. Слово несчитаемое: a lot of traffic.')
    k.lex('by bus', 'на автобусе', 'expressions',
          'I go to work ___. (Я езжу на работу на автобусе. Два слова. Начните с b.)',
          'We go to the museum ___. (Мы едем в музей на автобусе. Два слова. Начните с b.)',
          'By bus — на автобусе. После by артикль не нужен.')
    k.lex('on foot', 'пешком', 'expressions',
          'The museum is near, so we go ___. (Музей близко, поэтому мы идём пешком. Два слова. Начните с o.)',
          'I get to work ___ in ten minutes. (До работы я добираюсь пешком за десять минут. Два слова. Начните с o.)',
          'On foot — пешком. Это единственный способ передвижения, где нужен on, а не by.')
    k.lex('direct', 'прямой, без пересадки', 'words',
          'There is a ___ bus to the airport. (Есть прямой автобус до аэропорта. Начните с d.)',
          'Is the train ___, or do I need to change? (Поезд прямой, или нужно пересаживаться? Начните с d.)',
          'Direct — прямой, без пересадки. A direct train — прямой поезд.')

    k.choice('I go to work ___ bus.', 'by', ['in', 'on', 'with'], 'Способ передвижения называют после by.',
             'By bus — на автобусе. Для транспорта используется by, артикль не нужен.')
    k.choice('The ___ takes two hours, so take some water.', 'journey', ['airport', 'driver', 'ticket'],
             'Нужно слово «поездка».', 'The journey takes two hours — поездка занимает два часа.')
    k.fix('I go to work by the bus. Исправьте фразу.', ['I go to work by bus'], 'После by артикль не нужен.',
          'I go to work by bus. Способ передвижения называют без артикля.')
    k.translate('Мы едем в аэропорт на такси. Начните с We go.', ['We go to the airport by taxi'],
                'Способ передвижения — by taxi.', 'We go to the airport by taxi. После by артикль не нужен.')
    k.assemble('Спросите: «Есть ли прямой автобус до вокзала?»', ['Is there a direct bus to the station?'],
               'Начните с Is there.', 'Is there a direct bus to the station? Direct — прямой, без пересадки.')
    k.assemble('Скажите: «Я хожу на работу пешком.»', ['I go to work on foot.'], 'Пешком — on foot.',
               'I go to work on foot. On foot — пешком.')
    k.read('There is a lot of traffic in the city centre, so many people go by tram. The tram is cheap and comes '
           'every five minutes.', 'How often does the tram come? Write the number of minutes in digits.', ['5'],
           'Найдите слова every … minutes.', 'The tram comes every five minutes — трамвай ходит каждые пять минут.')
    k.apply(units, None, (
        'В городе удобно различать виды транспорта: bus — автобус, tram — трамвай, train — поезд, taxi — такси. '
        'Способ передвижения называют с by и без артикля: by bus, by train; «пешком» — on foot. Stop — остановка, '
        'station — вокзал или станция, route — маршрут, journey — поездка. Для русскоязычных: не говорите by the bus, '
        'артикль здесь не нужен.'
        '\n\nI go to work by bus. — Я езжу на работу на автобусе.\n'
        'We go to the airport by taxi. — Мы едем в аэропорт на такси.'), DESCRIPTORS, None)


def extend_public_transport_actions(units):
    k = Kit('a1.public-transport-actions', 1)
    k.lex('get out', 'выйти (из машины)', 'phrasal',
          'Please ___ of the taxi at the corner. (Выйдите из такси на углу. Два слова с get.)',
          'We can ___ of the car here. (Здесь можно выйти из машины. Два слова с get.)',
          'Get out of — выйти из машины или такси. Из автобуса и поезда выходят: get off.')
    k.lex('set off', 'отправиться в путь', 'phrasal',
          'We ___ at six in the morning. (Мы отправляемся в путь в шесть утра. Два слова с set.)',
          'What time do you ___ for the airport? (Во сколько вы отправляетесь в аэропорт? Два слова с set.)',
          'Set off — отправиться в путь, начать поездку.')
    k.lex('slow down', 'снизить скорость', 'phrasal',
          'Please ___ near the school. (Пожалуйста, снизьте скорость у школы. Два слова с slow.)',
          'The bus must ___ at the corner. (Автобус должен сбавить скорость на повороте. Два слова с slow.)',
          'Slow down — снизить скорость, ехать медленнее.')
    k.lex('speed up', 'ускориться', 'phrasal',
          'The road is empty, so you can ___. (Дорога пустая, можно ехать быстрее. Два слова с speed.)',
          'The train starts to ___ after the station. (После станции поезд начинает набирать скорость. Два слова с speed.)',
          'Speed up — ускориться, ехать быстрее. Противоположное выражение: slow down.')
    k.lex('look out', 'осторожно, остерегаться', 'phrasal',
          '___! There is a car! (Осторожно! Там машина! Два слова с look.)',
          '___ for cars when you cross the road. (Следите за машинами, когда переходите дорогу. Два слова с look.)',
          'Look out — осторожно! Look out for … — следить, остерегаться.')
    k.lex('take off', 'взлететь', 'phrasal',
          'The plane will ___ in ten minutes. (Самолёт взлетит через десять минут. Два слова с take.)',
          'Please sit down before the plane starts to ___. (Сядьте до того, как самолёт взлетит. Два слова с take.)',
          'Take off — взлетать (о самолёте). Тот же глагол означает и «снять одежду».')
    k.lex('break down', 'сломаться', 'phrasal',
          'Our car will ___ if we do not fix it. (Наша машина сломается, если мы её не починим. Два слова с break.)',
          'The bus can ___ on a long journey. (Автобус может сломаться в долгой поездке. Два слова с break.)',
          'Break down — сломаться (о машине, автобусе). Не путайте с break — разбить.')
    k.lex('turn around', 'развернуться', 'phrasal',
          'We are lost. Let’s ___ and go back. (Мы заблудились. Давайте развернёмся и поедем назад. Два слова с turn.)',
          'Please ___ at the next corner. (Развернитесь на следующем углу. Два слова с turn.)',
          'Turn around — развернуться. Британский вариант: turn round.', answers=['turn around', 'turn round'])
    k.lex('stay on', 'остаться в транспорте', 'phrasal',
          'Please ___ the bus until the station. (Оставайтесь в автобусе до вокзала. Два слова с stay.)',
          'You can ___ the train for two more stops. (Можно остаться в поезде ещё на две остановки. Два слова с stay.)',
          'Stay on — остаться в транспорте, не выходить.')

    k.choice('Please ___ the bus at the next stop.', 'get off', ['get out', 'get in', 'get on'],
             'Из автобуса выходят.', 'Get off — выйти из автобуса или поезда. Get out of — из машины или такси.')
    k.choice('The taxi is here. Please ___ the taxi.', 'get in', ['get on', 'get off', 'get up'],
             'Такси — машина.', 'Get in — сесть в машину или такси. Get on — в автобус или поезд.')
    k.fix('Please get on of the taxi. Исправьте фразу.', ['Please get out of the taxi'], 'Из такси — get out of.',
          'Please get out of the taxi. Из машины и такси выходят: get out of.')
    k.translate('Мы отправляемся в шесть. Начните с We.', ['We set off at six'], 'Отправиться в путь — set off.',
                'We set off at six. Set off — отправиться в путь.')
    k.assemble('Скажите: «Автобус сломался.»', ['The bus broke down.'], 'Break down в прошедшем: broke down.',
               'The bus broke down. Broke down — прошедшее время от break down.')
    k.assemble('Попросите: «Пожалуйста, сбавьте скорость.»', ['Please slow down.'], 'Начните с Please.',
               'Please slow down. Slow down — снизить скорость.')
    k.read('The bus broke down near the bridge. All passengers got off and waited for a taxi.',
           'What happened to the bus? Write two words.', ['broke down'], 'Найдите слова near the bridge.',
           'The bus broke down — автобус сломался.')
    k.apply(units, None, (
        'Фразовый глагол — это глагол с частицей, и его значение часто нельзя угадать. Get on и get off — сесть в '
        'автобус или поезд и выйти из них; get in и get out of — сесть в машину или такси и выйти из них. Come back — '
        'вернуться, set off — отправиться в путь, slow down — снизить скорость. Для русскоязычных: частица зависит от '
        'транспорта — get on the bus, но get in the taxi.'
        '\n\nGet on the bus here. — Садитесь на автобус здесь.\n'
        'Please get out of the taxi. — Пожалуйста, выйдите из такси.'), DESCRIPTORS, None)


def extend_getting_around(units):
    k = Kit('a1.getting-around', 1)
    k.lex('turn right', 'повернуть направо', 'expressions',
          '___ at the traffic lights. (Поверните направо у светофора. Два слова с turn.)',
          'Go straight, then ___ at the bank. (Идите прямо, потом поверните направо у банка. Два слова с turn.)',
          'Turn right — повернуть направо. Turn left — повернуть налево.')
    k.lex('on the left', 'слева', 'expressions',
          'The post office is ___. (Почта слева. Три слова с left.)',
          'You can see the park ___ after the bridge. (Парк виден слева после моста. Три слова с left.)',
          'On the left — слева. On the right — справа.')
    k.lex('go past', 'пройти мимо', 'expressions',
          '___ the bank and turn left. (Пройдите мимо банка и поверните налево. Два слова с go.)',
          'You will ___ a small shop. (Вы пройдёте мимо маленького магазина. Два слова с go.)',
          'Go past — пройти или проехать мимо.')
    k.lex('cross the road', 'перейти дорогу', 'expressions',
          'Be careful when you ___. (Будьте осторожны, когда переходите дорогу. Три слова с cross.)',
          'Please ___ at the traffic lights. (Переходите дорогу у светофора. Три слова с cross.)',
          'Cross the road — перейти дорогу (британский английский); в американском: cross the street.',
          answers=['cross the road', 'cross the street'])
    k.lex('traffic lights', 'светофор', 'expressions',
          'Turn left at the ___. (Поверните налево у светофора. Два слова с traffic.)',
          'There are ___ at the corner. (На углу стоит светофор. Два слова с traffic.)',
          'Traffic lights — светофор. Слово lights всегда во множественном числе.')
    k.lex('at the end of', 'в конце', 'expressions',
          'The bank is ___ the street. (Банк в конце улицы. Три слова. Начните с a.)',
          'The station is ___ this road. (Вокзал в конце этой дороги. Три слова. Начните с a.)',
          'At the end of — в конце: at the end of the street.')
    k.lex('map', 'карта, план', 'words',
          'I can show you on the ___. (Я могу показать вам на карте. Начните с m.)',
          'Do you have a ___ of the city? (У вас есть карта города? Начните с m.)',
          'Map — карта, план.')
    k.lex('far', 'далеко', 'words',
          'Is the station ___? (Вокзал далеко? Начните с f.)',
          'No, it is not ___. Five minutes on foot. (Нет, недалеко. Пять минут пешком. Начните с f.)',
          'Far — далеко. Обычно в вопросах и отрицаниях: Is it far? It is not far.')
    k.lex('lost', 'потерявшийся, заблудившийся', 'words',
          'Excuse me, I am ___. Where is the station? (Простите, я заблудился. Где вокзал? Начните с l.)',
          'We are ___. Let’s look at the map. (Мы заблудились. Посмотрим на карту. Начните с l.)',
          'Lost — потерявшийся, заблудившийся. Be lost — заблудиться.')

    k.choice('Go straight and ___ left at the bank.', 'turn', ['turns', 'turning', 'to turn'],
             'Команда строится с глаголом без -s.', 'Turn left at the bank. В указании пути глагол стоит в начальной форме.')
    k.choice('The bank is ___ the end of the street.', 'at', ['in', 'on', 'to'], 'Устойчивое выражение at the end of.',
             'At the end of the street — в конце улицы.')
    k.fix('Turn left in the bank. Исправьте предлог.', ['Turn left at the bank'], 'У банка — at.',
          'Turn left at the bank. Место поворота называют с at.')
    k.translate('Вокзал далеко? Начните с Is.', ['Is the station far'], 'Нужны be и far.',
                'Is the station far? В вопросе с be глагол стоит перед подлежащим.')
    k.assemble('Скажите: «Мы заблудились.»', ['We are lost.'], 'Нужны be и lost.',
               'We are lost. Lost — заблудившиеся, be lost — заблудиться.')
    k.assemble('Скажите: «Идите прямо до светофора.»', ['Go straight to the traffic lights.'], 'Начните с Go straight.',
               'Go straight to the traffic lights. Go straight — идти прямо.')
    k.read('Go straight. Go past the bank. Turn right at the traffic lights. The station is on the left.',
           'Where do you turn right? Write the place.',
           ['traffic lights', 'the traffic lights', 'at the traffic lights'], 'Найдите слова turn right.',
           'Turn right at the traffic lights — поверните направо у светофора.')
    k.apply(units, None, (
        'Дорогу объясняют короткими командами: go straight, turn left, turn right. Слева и справа — on the left и on '
        'the right. Go past — пройти мимо, cross the road — перейти дорогу, at the end of the street — в конце улицы. '
        'Для русскоязычных: место поворота называют с at: turn left at the bank, а не in the bank.'
        '\n\nGo straight, then turn left at the bank. — Идите прямо, потом поверните налево у банка.\n'
        'The station is on the right. — Вокзал справа.'), DESCRIPTORS, None)
