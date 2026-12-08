from UnitKit import Kit

DESCRIPTORS = ('a2.vocabulary.range', 'a2.reading.messages')


def extend_word_use(units):
    k = Kit('a2.word-use', 5)
    k.lex('lend', 'одолжить (дать на время)', 'words',
          'I can ___ you my umbrella. (Я могу одолжить вам зонт. Начните с l.)',
          'Could you ___ me ten pounds until Friday? (Можете одолжить мне десять фунтов до пятницы? Начните с l.)',
          'Lend — дать на время: lend someone something. Borrow — взять на время. Это одно действие с двух сторон.')
    k.lex('say', 'сказать (произнести)', 'words',
          'Please ___ that again. (Пожалуйста, скажите это ещё раз. Начните с s.)',
          'I want to ___ thank you. (Я хочу сказать спасибо. Начните с s.)',
          'Say — произнести слова: say hello, say thank you. Кому говорят, обычно не называют.')
    k.lex('tell', 'сказать, рассказать (кому-то)', 'words',
          'Can you ___ me the time? (Скажите мне, сколько времени. Начните с t.)',
          'My sister likes to ___ stories. (Моя сестра любит рассказывать истории. Начните с t.)',
          'Tell — сказать кому-то: tell me, tell Anna. Устойчивые сочетания: tell the truth, tell a story.')
    k.lex('make a mistake', 'ошибиться', 'expressions',
          'Don’t worry if you ___ in class. (Не волнуйтесь, если ошибётесь на уроке. Три слова с make.)',
          'Please check the form again. It is easy to ___. (Проверьте форму ещё раз. Ошибиться легко. Три слова с make.)',
          'Make a mistake — ошибиться. Ошибку «делают» глаголом make, а не do.')
    k.lex('take a photo', 'сфотографировать', 'expressions',
          'Can I ___ of you? (Можно вас сфотографировать? Три слова с take.)',
          'Please ___ of our group. (Пожалуйста, сфотографируйте нашу группу. Три слова с take.)',
          'Take a photo — сфотографировать. Можно сказать и take a picture.',
          answers=['take a photo', 'take a picture'])
    k.lex('have a look', 'взглянуть', 'expressions',
          'Can I ___ at your map? (Можно взглянуть на вашу карту? Три слова с have.)',
          'Let me ___ at the menu. (Дайте мне взглянуть на меню. Три слова с have.)',
          'Have a look at — взглянуть на что-то. Возможен и вариант take a look.',
          answers=['have a look', 'take a look'])
    k.lex('pay attention', 'обращать внимание', 'expressions',
          'Please ___ to the signs on the road. (Пожалуйста, обращайте внимание на знаки на дороге. Два слова с pay.)',
          'I can’t ___ when it is noisy. (Я не могу сосредоточиться, когда шумно. Два слова с pay.)',
          'Pay attention to — обращать внимание на что-то. После attention идёт to.')
    k.lex('do the shopping', 'сделать покупки', 'expressions',
          'I ___ on Saturday morning. (Я делаю покупки в субботу утром. Три слова с do.)',
          'Can you ___ for me today? (Можешь сегодня сделать за меня покупки? Три слова с do.)',
          'Do the shopping — купить продукты и нужные вещи. Go shopping — пойти по магазинам для удовольствия.')
    k.lex('do me a favour', 'сделать мне одолжение', 'expressions',
          'Can you ___? I need a lift to the station. (Можешь сделать мне одолжение? Мне нужно подвезти до вокзала. Четыре слова с do.)',
          'Hi Tom, can you ___? Please send me the file. (Привет, Том, сделаешь мне одолжение? Отправь мне файл. Четыре слова с do.)',
          'Do someone a favour — сделать кому-то одолжение. Американское написание: favor.',
          answers=['do me a favour', 'do me a favor'])
    k.lex('make a phone call', 'позвонить', 'expressions',
          'I need to ___ before the office closes. (Мне нужно позвонить до закрытия офиса. Начните с make.)',
          'Can I ___ from your office? (Можно позвонить из вашего офиса? Начните с make.)',
          'Make a phone call — позвонить. Допустим и короткий вариант make a call.',
          answers=['make a phone call', 'make a call'])
    k.lex('spend time', 'проводить время', 'expressions',
          'I like to ___ with my family at the weekend. (Я люблю проводить время с семьёй на выходных. Два слова с spend.)',
          'Where do you like to ___ with your friends? (Где вы любите проводить время с друзьями? Два слова с spend.)',
          'Spend time — проводить время. Spend также значит «тратить деньги».')
    k.lex('take part in', 'участвовать в', 'expressions',
          'Do you want to ___ the English club? (Вы хотите участвовать в английском клубе? Три слова с take.)',
          'Many students ___ the sports day. (Многие студенты участвуют в спортивном дне. Три слова с take.)',
          'Take part in — участвовать в чём-то. После part всегда идёт in.')
    k.lex('catch a cold', 'простудиться', 'expressions',
          'Wear a coat, or you will ___. (Надень пальто, иначе простудишься. Три слова с catch.)',
          'I don’t want to ___ before the trip. (Я не хочу простудиться перед поездкой. Три слова с catch.)',
          'Catch a cold — простудиться. Глагол catch здесь значит «подхватить».')
    k.lex('have a rest', 'отдохнуть', 'expressions',
          'I’m tired. I need to ___. (Я устал. Мне нужно отдохнуть. Три слова с have.)',
          'Let’s ___ before we walk to the park. (Давайте отдохнём перед прогулкой в парк. Три слова с have.)',
          'Have a rest — немного отдохнуть. Допустим и вариант take a rest.',
          answers=['have a rest', 'take a rest'])

    k.choice('Can you ___ me your pen for a minute? I will give it back.', 'lend', ['borrow', 'say', 'tell'],
             'Вы просите дать вам ручку на время.',
             'Lend me your pen — одолжите мне ручку. Borrow — взять на время: I want to borrow your pen.')
    k.choice('She wants to ___ us a story about her trip.', 'tell', ['say', 'speak', 'talk'],
             'После глагола идут слова us и a story.',
             'Tell us a story — рассказать нам историю. Tell всегда называет того, кому говорят.')
    k.fix('I did a mistake in the form. Исправьте фразу.', ['I made a mistake in the form'],
          'Ошибку «делают» другим глаголом.', 'I made a mistake in the form. Make a mistake — ошибиться, а не do.')
    k.assemble('Спросите: «Можно вас сфотографировать?»', ['Can I take a photo of you?'], 'Начните с Can I.',
               'Can I take a photo of you? Take a photo of — сфотографировать кого-то.')
    k.assemble('Скажите: «Мне нужно сделать покупки.»', ['I need to do the shopping.'], 'Начните с I need to.',
               'I need to do the shopping. Do the shopping — сделать покупки.')
    k.apply(units, None, (
        'Слова учите вместе с их окружением. Borrow — взять на время, lend — дать на время: I borrow your pen, you '
        'lend me your pen. Say — произнести слова (say hello), tell — сообщить кому-то (tell me, tell a story). У do и '
        'make свои сочетания: make a mistake, make a phone call, но do the shopping и do me a favour. Для '
        'русскоязычных: не говорите do a mistake — ошибку «делают» глаголом make.'
        '\n\nCan you lend me your pen? — Можете одолжить мне ручку?\n'
        'I made a mistake. — Я ошибся.'), DESCRIPTORS, None)


def extend_word_choice(units):
    k = Kit('a2.word-choice', 5)
    k.lex('worth', 'стоящий', 'words',
          'This old bike is not ___ fifty pounds. (Этот старый велосипед не стоит пятидесяти фунтов. Начните с w.)',
          'Is the museum ___ a visit? (Музей стоит посещения? Начните с w.)',
          'Be worth — стоить, быть достойным: it is worth fifty pounds, it is worth visiting.')
    k.lex('discount', 'скидка', 'words',
          'Students get a ten percent ___. (Студенты получают скидку десять процентов. Начните с d.)',
          'Is there a ___ on this jacket? (Есть ли скидка на эту куртку? Начните с d.)',
          'Discount — скидка: a ten percent discount, a student discount.')
    k.lex('bargain', 'выгодная покупка', 'words',
          'At that price the coat is a ___. (По такой цене пальто — выгодная покупка. Начните с b.)',
          'I found a real ___ at the market. (Я нашёл на рынке по-настоящему выгодную покупку. Начните с b.)',
          'Bargain — вещь, которую вы купили дёшево по сравнению с её ценностью.')
    k.lex('afford', 'позволить себе', 'words',
          'I can’t ___ a new phone this month. (Я не могу позволить себе новый телефон в этом месяце. Начните с a.)',
          'Can we ___ a bigger flat? (Можем ли мы позволить себе квартиру побольше? Начните с a.)',
          'Afford — иметь достаточно денег для покупки. Обычно с can или cannot.')
    k.lex('spend', 'тратить', 'words',
          'I ___ too much money on coffee. (Я трачу слишком много денег на кофе. Начните с s.)',
          'We usually ___ about fifty pounds on food every week. (Мы обычно тратим около пятидесяти фунтов на еду в неделю. Начните с s.)',
          'Spend — тратить деньги или время: spend money on, spend time with.')
    k.lex('waste', 'тратить впустую', 'words',
          'Don’t ___ water. Turn off the tap. (Не тратьте воду зря. Закройте кран. Начните с w.)',
          'It is a ___ of money to buy two of them. (Покупать два таких — пустая трата денег. Начните с w.)',
          'Waste — тратить зря. Как существительное: a waste of money, a waste of time.')
    k.lex('charge', 'брать плату', 'words',
          'The hotel will ___ you ten pounds for breakfast. (Отель возьмёт с вас десять фунтов за завтрак. Начните с c.)',
          'Do they ___ for parking here? (Здесь берут плату за парковку? Начните с c.)',
          'Charge — брать плату: they charge ten pounds. Платит клиент, а charge делает продавец.')
    k.lex('fee', 'плата, взнос', 'words',
          'There is a small ___ to enter the museum. (За вход в музей берут небольшую плату. Начните с f.)',
          'What is the ___ for the course? (Сколько стоит курс? Начните с f.)',
          'Fee — плата за услугу или вход: a course fee, an entrance fee.')
    k.lex('value for money', 'соотношение цены и качества', 'expressions',
          'The hotel is cheap and it is good ___. (Отель недорогой, и он стоит своих денег. Три слова. Начните с v.)',
          'This phone is not great ___. (Этот телефон не очень выгоден по цене. Три слова. Начните с v.)',
          'Value for money — выгодное соотношение цены и качества: good value for money.')
    k.lex('special offer', 'специальное предложение', 'expressions',
          'Today there is a ___ on bread. (Сегодня на хлеб специальное предложение. Два слова. Начните с s.)',
          'Look! This is a ___ this week. (Смотрите! На этой неделе это по специальному предложению. Два слова. Начните с s.)',
          'Special offer — акция: on special offer — по акции.')
    k.lex('save money', 'экономить деньги', 'expressions',
          'I take the bus to ___. (Я езжу на автобусе, чтобы экономить деньги. Два слова с save.)',
          'Cooking at home helps us ___. (Готовка дома помогает нам экономить. Два слова с save.)',
          'Save money — экономить или откладывать деньги.')
    k.lex('pay for', 'заплатить за', 'expressions',
          'I will ___ the tickets. (Я заплачу за билеты. Два слова с pay.)',
          'Who is going to ___ dinner? (Кто заплатит за ужин? Два слова с pay.)',
          'Pay for — заплатить за что-то. Для русскоязычных: в английском нужен предлог for.')
    k.lex('tip', 'чаевые', 'words',
          'Do I need to leave a ___ in the café? (Нужно ли оставлять чаевые в кафе? Начните с t.)',
          'We left a ten percent ___ for the waiter. (Мы оставили официанту десять процентов чаевых. Начните с t.)',
          'Tip — чаевые: leave a tip.')
    k.lex('pay by card', 'платить картой', 'expressions',
          'Can I ___ here? (Можно оплатить здесь картой? Три слова с pay.)',
          'Sorry, you can’t ___ in this shop. (Простите, в этом магазине нельзя платить картой. Три слова с pay.)',
          'Pay by card — платить картой. Так же: pay by cash, pay by phone.')

    k.choice('This coat is a good ___. It costs only twenty pounds.', 'bargain', ['fee', 'tip', 'charge'],
             'Нужно слово «выгодная покупка».', 'A good bargain — выгодная покупка. Fee и charge — это плата.')
    k.choice('It costs a lot, but it is ___ it.', 'worth', ['price', 'cost', 'charge'],
             'После be стоит слово «стоящий».', 'It is worth it — это того стоит. Worth не бывает существительным цены.')
    k.translate('Эти туфли стоят шестьдесят фунтов. Начните с These.', ['These shoes cost sixty pounds'],
                'Нужен глагол cost без артикля перед суммой.', 'These shoes cost sixty pounds. Cost — стоить.')
    k.assemble('Скажите: «Я не могу позволить себе новый телефон.»', ['I cannot afford a new phone.'],
               'Начните с I cannot.', 'I cannot afford a new phone. Afford — позволить себе покупку.')
    k.assemble('Спросите: «Есть ли скидка для студентов?»', ['Is there a discount for students?'],
               'Начните с Is there.', 'Is there a discount for students? Discount — скидка.')
    k.read('The café has a special offer today: a coffee and a cake for five pounds. The coffee costs three pounds '
           'and the cake costs three pounds.', 'How much do you save with the special offer? Write the number in digits.',
           ['1'], 'Сложите обе цены и вычтите цену предложения.',
           'Six pounds minus five pounds is one pound — вы экономите один фунт.')
    k.apply(units, None, (
        'Price — цена, которую назначил продавец: The price is fifty pounds. Cost — стоимость или расход: How much does '
        'it cost? Worth — ценность: it is worth fifty pounds, it is worth trying. Charge — брать плату: they charge a '
        'fee. Spend — тратить деньги или время, waste — тратить зря. Для русскоязычных: платят за что-то с for — pay '
        'for dinner.'
        '\n\nThe price is fifty pounds. — Цена пятьдесят фунтов.\n'
        'It is worth trying. — Это стоит попробовать.'), DESCRIPTORS, None)


def extend_phrasal_morning(units):
    k = Kit('a2.phrasal-morning', 5)
    k.lex('head out', 'выйти из дома', 'phrasal',
          'It is eight o’clock. We should ___. (Уже восемь. Нам пора выходить. Два слова с head.)',
          'I usually ___ at half past seven. (Обычно я выхожу в полвосьмого. Два слова с head.)',
          'Head out — выйти из дома, отправиться куда-то. Звучит разговорно и нейтрально.')
    k.lex('get dressed', 'одеться', 'expressions',
          'I take a shower and then I ___. (Я принимаю душ, потом одеваюсь. Два слова с get.)',
          'The children need to ___ before breakfast. (Детям нужно одеться до завтрака. Два слова с get.)',
          'Get dressed — одеться. Не путайте с put on — надеть одну вещь.')
    k.lex('get ready', 'собраться, приготовиться', 'expressions',
          'I need half an hour to ___ for work. (Мне нужно полчаса, чтобы собраться на работу. Два слова с get.)',
          'Please ___ for school. The bus comes soon. (Собирайтесь в школу. Скоро придёт автобус. Два слова с get.)',
          'Get ready — собраться, приготовиться: get ready for work.')
    k.lex('turn on', 'включить', 'phrasal',
          'Please ___ the lights. It is dark. (Включите свет. Темно. Два слова с turn.)',
          'I ___ the radio when I get up. (Я включаю радио, когда встаю. Два слова с turn.)',
          'Turn on — включить. Противоположное: turn off.')
    k.lex('sleep in', 'поспать подольше', 'phrasal',
          'On Sundays I ___ until nine. (По воскресеньям я сплю до девяти. Два слова с sleep.)',
          'It is a holiday, so we can ___. (Сегодня выходной, поэтому мы можем поспать подольше. Два слова с sleep.)',
          'Sleep in — поспать дольше обычного.')
    k.lex('set an alarm', 'поставить будильник', 'expressions',
          'I always ___ for six o’clock. (Я всегда завожу будильник на шесть. Три слова с set.)',
          'Don’t forget to ___ for tomorrow. (Не забудь поставить будильник на завтра. Три слова с set.)',
          'Set an alarm — поставить будильник. Допустимы также set the alarm и set my alarm.',
          answers=['set an alarm', 'set the alarm', 'set my alarm'])
    k.lex('make the bed', 'заправить постель', 'expressions',
          'I get up and ___ every morning. (Я встаю и застилаю постель каждое утро. Три слова с make.)',
          'Can you ___ before we leave? (Можешь заправить постель до того, как мы уйдём? Три слова с make.)',
          'Make the bed — заправить постель. Здесь тоже нужен глагол make.')
    k.lex('brush your teeth', 'чистить зубы', 'expressions',
          'Don’t forget to ___ before bed. (Не забудьте почистить зубы перед сном. Три слова с brush.)',
          'Please ___ and go to bed. (Пожалуйста, почистите зубы и ложитесь спать. Три слова с brush.)',
          'Brush your teeth — чистить зубы. Вместо your говорят my, his, her по подлежащему.')
    k.lex('have a shower', 'принять душ', 'expressions',
          'I ___ before work. (Я принимаю душ перед работой. Три слова с have.)',
          'The hot water is off, so I can’t ___. (Горячей воды нет, поэтому я не могу принять душ. Три слова с have.)',
          'Have a shower — принять душ. Допустим и вариант take a shower.',
          answers=['have a shower', 'take a shower'])
    k.lex('lock up', 'запереть всё', 'phrasal',
          'Please ___ when you leave the office. (Пожалуйста, заприте всё, когда будете уходить из офиса. Два слова с lock.)',
          'I am the last one here, so I must ___. (Я здесь последний, поэтому я должен всё запереть. Два слова с lock.)',
          'Lock up — запереть здание или помещение перед уходом.')
    k.lex('drop off', 'отвезти, подбросить', 'phrasal',
          'I ___ my daughter at school at eight. (Я отвожу дочь в школу в восемь. Два слова с drop.)',
          'Can you ___ the keys at the desk? (Можешь оставить ключи на стойке? Два слова с drop.)',
          'Drop off — отвезти человека или оставить вещь на месте.')
    k.lex('run late', 'опаздывать', 'expressions',
          'If you ___, please send me a message. (Если вы опаздываете, напишите мне. Два слова с run.)',
          'I don’t want to ___ for my first lesson. (Я не хочу опоздать на первый урок. Два слова с run.)',
          'Run late — опаздывать, выбиваться из графика. Чаще звучит как I am running late.')
    k.lex('leave for', 'отправиться в (место)', 'expressions',
          'We ___ the airport at five. (Мы выезжаем в аэропорт в пять. Два слова с leave.)',
          'What time do you ___ work? (Во сколько вы уходите на работу? Два слова с leave.)',
          'Leave for — отправиться в какое-то место: leave for work, leave for the airport.')
    k.lex('oversleep', 'проспать', 'words',
          'I am afraid I will ___ tomorrow. (Боюсь, что я просплю завтра. Начните с o.)',
          'Please wake me up. I don’t want to ___. (Пожалуйста, разбудите меня. Я не хочу проспать. Начните с o.)',
          'Oversleep — спать дольше, чем нужно. Прошедшая форма: overslept.')

    k.choice('On Sunday I do not have to get up early. I can ___.', 'sleep in', ['head out', 'lock up', 'drop off'],
             'Нужно выражение «поспать подольше».', 'Sleep in — поспать подольше. Это единственный из вариантов про сон.')
    k.choice('It is time to go. Let’s ___.', 'head out', ['wake up', 'get dressed', 'sleep in'],
             'Нужно выражение «выходим».', 'Head out — выйти из дома. Остальные варианты относятся к утру дома.')
    k.translate('По воскресеньям я сплю подольше. Начните с On Sundays.', ['On Sundays I sleep in'],
                'Нужен фразовый глагол sleep in.', 'On Sundays I sleep in. Sleep in — поспать подольше.')
    k.assemble('Скажите: «Мне нужно полчаса, чтобы собраться.»', ['I need half an hour to get ready.'],
               'Начните с I need.', 'I need half an hour to get ready. Get ready — собраться.')
    k.assemble('Скажите: «Я заправляю постель каждое утро.»', ['I make the bed every morning.'],
               'Начните с I make.', 'I make the bed every morning. Make the bed — заправить постель.')
    k.read('Anna wakes up at six, but she does not get up until half past six. She gets dressed, has breakfast and heads '
           'out at seven thirty.', 'What time does Anna head out? Write the time in digits, for example 7:30.',
           ['7:30', '7.30'], 'Найдите слова heads out.', 'Anna heads out at seven thirty — Анна выходит в 7:30.')
    k.apply(units, None, (
        'Wake up — проснуться, get up — встать с кровати: I wake up at six, but I get up at seven. Get dressed — '
        'одеться, get ready — собраться, have a shower — принять душ. Head out — выйти из дома, leave for — '
        'отправиться куда-то: we leave for work at eight. Sleep in — поспать подольше, oversleep — проспать. Для '
        'русскоязычных: wake up и get up — разные действия, не смешивайте их.'
        '\n\nI get up at seven and have a shower. — Я встаю в семь и принимаю душ.\n'
        'We head out at eight. — Мы выходим в восемь.'), DESCRIPTORS, None)


def extend_a2_everyday_words(units):
    k = Kit('a2.everyday-words', 1)
    k.lex('choose', 'выбрать', 'words',
          'Please ___ a seat near the window. (Пожалуйста, выберите место у окна. Начните с c.)',
          'It is hard to ___ between two jackets. (Трудно выбрать между двумя куртками. Начните с c.)',
          'Choose — выбрать. Прошедшая форма: chose.')
    k.lex('prefer', 'предпочитать', 'words',
          'I ___ tea to coffee. (Я предпочитаю чай кофе. Начните с p.)',
          'Do you ___ the window or the aisle? (Вы предпочитаете место у окна или у прохода? Начните с p.)',
          'Prefer — предпочитать. Для русскоязычных: после prefer используют to: prefer tea to coffee.')
    k.lex('receive', 'получить', 'words',
          'I did not ___ your email yesterday. (Я не получил ваше письмо вчера. Начните с r.)',
          'You will ___ a text message when the parcel arrives. (Вы получите сообщение, когда посылка придёт. Начните с r.)',
          'Receive — получить письмо, посылку, сообщение. Звучит чуть формальнее, чем get.')
    k.lex('reserve', 'забронировать', 'words',
          'I would like to ___ a table for four. (Я хотел бы заказать столик на четверых. Начните с r.)',
          'You can ___ a seat on the train online. (Место в поезде можно забронировать онлайн. Начните с r.)',
          'Reserve — заранее закрепить место, столик, номер. Близкое слово: book.')
    k.lex('notice', 'заметить', 'words',
          'Did you ___ the new sign? (Вы заметили новый знак? Начните с n.)',
          'I didn’t ___ the error in the bill. (Я не заметил ошибку в счёте. Начните с n.)',
          'Notice — заметить, обратить внимание. Не путайте с know.')
    k.lex('refuse', 'отказаться', 'words',
          'The shop will ___ to take the shoes back. (Магазин откажется принять туфли обратно. Начните с r.)',
          'I ___ to pay for the broken cup. (Я отказываюсь платить за разбитую чашку. Начните с r.)',
          'Refuse — отказаться. После refuse обычно стоит to и глагол.')
    k.lex('continue', 'продолжать', 'words',
          'Please ___ walking to the end of the road. (Пожалуйста, продолжайте идти до конца дороги. Начните с c.)',
          'We can ___ the lesson after the break. (Мы можем продолжить урок после перерыва. Начните с c.)',
          'Continue — продолжать: continue walking, continue the lesson.')
    k.lex('increase', 'расти, повышаться', 'words',
          'The price will ___ in January. (Цена вырастет в январе. Начните с i.)',
          'Rents ___ every year in this city. (Аренда дорожает каждый год в этом городе. Начните с i.)',
          'Increase — расти или повышать. Противоположное по смыслу слово: decrease.')
    k.lex('repair', 'починить', 'words',
          'Can you ___ my bike by Friday? (Можете починить мой велосипед к пятнице? Начните с r.)',
          'We must ___ the window before winter. (Нужно починить окно до зимы. Начните с r.)',
          'Repair — починить сломанную вещь. Как существительное: a repair.')

    k.choice('Can I ___ a table for tonight? I want to eat at eight.', 'reserve', ['receive', 'refuse', 'repair'],
             'Столик заказывают заранее.', 'Reserve a table — забронировать столик.')
    k.choice('I did not ___ the message. Can you send it again?', 'receive', ['reserve', 'refuse', 'repair'],
             'Сообщение не пришло.', 'Receive a message — получить сообщение.')
    k.fix('I prefer tea than coffee. Исправьте фразу.', ['I prefer tea to coffee'], 'После prefer сравнение идёт с to.',
          'I prefer tea to coffee. Prefer … to … — предпочитать одно другому.')
    k.translate('Я не получил ваше сообщение. Начните с I.',
                ['I did not receive your message', 'I didn’t receive your message', "I didn't receive your message"],
                'Нужны did not и receive.', 'I did not receive your message. После did not глагол стоит в начальной форме.')
    k.assemble('Скажите: «Мы продолжим урок после перерыва.»', ['We will continue the lesson after the break.'],
               'Начните с We will.', 'We will continue the lesson after the break. Continue — продолжать.')
    k.assemble('Спросите: «Можно мне забронировать столик на двоих?»', ['Can I reserve a table for two?'],
               'Начните с Can I.', 'Can I reserve a table for two? Reserve — забронировать.')
    k.read('The train company will increase ticket prices in March. A single ticket will cost ten pounds, not nine. '
           'You can buy a season ticket before March at the old price.',
           'How much will a single ticket cost in March? Write the number in digits.', ['10'],
           'Найдите слова will cost ten pounds.', 'A single ticket will cost ten pounds — билет будет стоить десять фунтов.')
    k.apply(units, None, (
        'Эти слова часто встречаются в расписаниях, сообщениях и разговорах о планах. Choose — выбрать, prefer — '
        'предпочитать: I prefer tea to coffee. Reserve — забронировать, receive — получить: I received your message. '
        'Notice — заметить, refuse — отказаться, continue — продолжать, increase — расти, repair — чинить. Для '
        'русскоязычных: после prefer используйте to: prefer tea to coffee, а не than.'
        '\n\nI would like to reserve a table. — Я хотел бы забронировать столик.\n'
        'Prices will increase in March. — Цены вырастут в марте.'), DESCRIPTORS, None)
