from UnitKit import Kit, RELAY


def build_video_support(units):
    k = Kit('b1.video-support', 1)
    k.lex('permission', 'разрешение на доступ', 'words',
          'The app needs your ___ before it can use the camera. (Приложению нужно разрешение перед использованием камеры.)',
          'You can change this ___ in your account settings. (Это разрешение можно изменить в настройках аккаунта.)',
          'Permission — разрешение. Camera permission — разрешение на использование камеры.')
    k.lex('personal data', 'персональные данные', 'expressions',
          'Do not enter your ___ on a public page. (Не вводите персональные данные на открытой странице.)',
          'The service should protect your ___. (Сервис должен защищать ваши персональные данные.)',
          'Personal data — сведения, по которым можно определить человека.')
    k.lex('suspicious link', 'подозрительная ссылка', 'expressions',
          'The message contains a ___ that asks for your password. (В сообщении есть подозрительная ссылка с просьбой ввести пароль.)',
          'Check with the sender before you open a ___. (Уточните у отправителя, прежде чем открывать подозрительную ссылку.)',
          'Suspicious link — ссылка, которая может вести на небезопасную страницу.')
    k.lex('privacy notice', 'уведомление о конфиденциальности', 'expressions',
          'Read the ___ to see how the app uses your information. (Прочитайте уведомление о конфиденциальности, чтобы узнать, как приложение использует ваши данные.)',
          'The ___ explains how long the service keeps account details. (В уведомлении о конфиденциальности объясняется, как долго сервис хранит данные аккаунта.)',
          'Privacy notice — текст о сборе и использовании личной информации.')
    k.lex('public Wi-Fi', 'общедоступная сеть Wi-Fi', 'expressions',
          'Avoid entering account details over ___. (Не вводите данные аккаунта через общедоступную сеть Wi-Fi.)',
          'I use mobile data instead of ___ for work accounts. (Для рабочих аккаунтов я использую мобильный интернет вместо общедоступной сети Wi-Fi.)',
          'Public Wi-Fi — сеть, доступная многим посетителям, например в кафе или аэропорту.')
    k.lex('two-step verification', 'двухэтапная проверка', 'expressions',
          'With ___, you need a code as well as a password. (При двухэтапной проверке нужен и пароль, и код.)',
          'The account uses ___ to confirm a new sign-in. (В аккаунте используют двухэтапную проверку при новом входе.)',
          'Two-step verification — дополнительная проверка при входе в аккаунт.')
    k.lex('data breach', 'утечка данных', 'expressions',
          'The company informed its users about a ___ last week. (На прошлой неделе компания сообщила пользователям об утечке данных.)',
          'A ___ can expose customers’ private information. (При утечке данных личная информация клиентов может стать доступной посторонним.)',
          'Data breach — случай, когда защищённые данные становятся доступны без разрешения.')
    k.lex('share your location', 'делиться своим местоположением', 'expressions',
          'You do not need to ___ to join the video call. (Чтобы присоединиться к видеозвонку, не нужно сообщать своё местоположение.)',
          'The app asks whether you want to ___ with other participants. (Приложение спрашивает, хотите ли вы сообщить местоположение другим участникам.)',
          'Share your location — сообщить приложению или людям, где вы находитесь.')
    k.lex('report a message', 'пожаловаться на сообщение', 'expressions',
          'If a stranger sends a suspicious link, ___ and block the sender. (Если незнакомец прислал подозрительную ссылку, пожалуйтесь на сообщение и заблокируйте отправителя.)',
          'You can ___ that asks for your account password. (Можно пожаловаться на сообщение с просьбой сообщить пароль.)',
          'Report a message — сообщить сервису о сообщении, которое кажется небезопасным.')
    k.lex('meeting passcode', 'код доступа к встрече', 'expressions',
          'The invitation includes a ___ for the private session. (В приглашении есть код доступа к закрытой встрече.)',
          'Send the ___ only to people who were invited. (Отправляйте код доступа к встрече только приглашённым.)',
          'Meeting passcode — код, который помогает ограничить доступ к онлайн-встрече.')

    k.choice('A video app asks to use your location, although you only need to join a call. What is the safest first step?',
             'Check whether location access is necessary',
             ['Send the host your password', 'Post the invitation in a public chat', 'Accept every request'],
             'The request is unrelated to joining the call.',
             'Check the purpose of a permission before allowing it. Location access is not needed for every call.')
    k.assemble('Спросите: «Зачем приложению нужен доступ к камере?»',
               ['Why does the app need camera access?'],
               'Начните с Why does the app need.',
               'В вопросе с does используйте начальную форму need.')
    k.cloze('You can join the call ___ you enter the meeting passcode.', ['if'],
            'Назовите условие, которое должно выполниться.',
            'If вводит условие: сначала нужно ввести код доступа.',
            review=('The recording can start ___ all participants give permission.',
                    'If вводит условие, при котором можно начать запись.'))
    k.fix('The invitation link look suspicious, so I did not open it. Исправьте фразу.',
          ['The invitation link looks suspicious, so I did not open it'],
          'Подлежащее link стоит в единственном числе.',
          'В Present Simple после link нужен looks.')
    k.translate('Не отправляйте персональные данные в открытый чат.',
                ['Do not send personal data in a public chat', "Don’t send personal data in a public chat",
                 "Don't send personal data in a public chat"],
                'Используйте отрицательный повелительный оборот.',
                'Do not send personal data — не отправляйте персональные данные.')
    k.read('Meeting app notice: Camera and microphone access are used during a call. Location access is optional. '
           'The host can admit people from the waiting room. Read the privacy notice before changing account settings.',
           'Which permission is described as optional? Answer with two words.', ['location access'],
           'Найдите предложение со словом optional.',
           'В уведомлении сказано, что location access is optional.')
    k.dialogue(['Kai: The app asks to use my contacts.',
                'Noor: Do you need to share contacts for this meeting?',
                'Kai: No. The host said that permission is optional.'],
               'Why can Kai refuse the request? Answer with a short phrase.',
               ['The permission is optional', 'Because the permission is optional'],
               'Найдите причину в последней реплике.',
               'Kai говорит, что разрешение optional — необязательное.')
    k.write('Попросите ведущего отправить код доступа к встрече лично вам. Начните с Could you.',
            ['Could you send me the meeting passcode privately'],
            'После send me укажите, что именно нужно отправить.',
            'Could you send me the meeting passcode privately? — вежливая просьба отправить код лично.')
    k.listen('The passcode is on the invitation. Do not post the link publicly.',
             'Что не следует публиковать в открытом чате? Ответьте двумя словами.', ['the link'],
             'Прослушайте второе предложение.',
             'Говорящий просит не публиковать the link — ссылку.')
    k.choice('A message says your account will close unless you enter your password on an unfamiliar page. What should you do?',
             'Check with the service using a known contact method',
             ['Enter the password to avoid a delay', 'Forward the link to all colleagues', 'Share the password with the sender'],
             'Do not rely on contact details supplied in a suspicious message.',
             'Verify an unexpected request through a contact method you already trust.')
    k.assemble('Скажите: «Я пожалуюсь на сообщение и заблокирую отправителя».',
               ['I will report it and block the sender.'],
               'Начните с I will.',
               'Report it и block the sender называют два последовательных действия.')
    k.cloze('We should not share personal data ___ we know who will receive it.', ['unless'],
            'Нужен союз со значением «если не».',
            'Unless означает «если не»: не делитесь данными, если не знаете получателя.',
            review=('Do not approve the request ___ the host confirms that it is needed.',
                    'Unless вводит условие, без которого запрос не следует одобрять.'))
    k.fix('They did not checked the privacy notice before joining. Исправьте фразу.',
          ['They did not check the privacy notice before joining'],
          'После did not используйте начальную форму глагола.',
          'После did not нужен check, а не checked.')
    k.read('Online class access: The host enabled a waiting room. Only invited participants may join. '
           'If an unfamiliar name requests access, do not admit the person; send the name to the organiser.',
           'What should the host do first when an unfamiliar name requests access?',
           ['Do not admit the person', 'Do not admit them'],
           'Следуйте инструкции после условия If an unfamiliar name requests access.',
           'Инструкция прямо говорит не допускать незнакомого участника.', transfer=True)
    k.dialogue(['Nora: Should we allow the app to use our contacts?',
                'Ben: The meeting only needs audio and video.',
                'Nora: Then I will deny that permission.'],
               'What will Nora do? Answer with a short phrase.', ['deny that permission', 'deny the permission'],
               'Найдите решение в последней реплике.',
               'Nora says she will deny — отклонить — запрос.', transfer=False)
    k.write('Сообщите коллеге: «Для этого звонка доступ к местоположению необязателен».',
            ['Location access is optional for this call'],
            'Начните с Location access.',
            'Optional означает «необязательный».')
    k.card(RELAY, 'Сообщение ведущего: “Send the new meeting passcode only to invited participants.”\n\n'
           'Передайте правило коллеге по-английски. Начните с Send.',
           ['Send the new meeting passcode only to invited participants'],
           'Сохраните ограничение для invited participants.',
           'Код нужно отправлять только тем, кого пригласили.')
    k.listen('For an unexpected link, ask the host before opening it.',
             'Что следует сделать перед открытием неожиданной ссылки?',
             ['Ask the meeting host', 'Check with the meeting host'],
             'Прослушайте условие с If.',
             'Сначала нужно спросить meeting host — ведущего встречи.')
    k.choice('The app requests permission to send notifications. You can still join the meeting without them. What is a reasonable choice?',
             'Decline the request if you do not need notifications',
             ['Share your location instead', 'Send the passcode to a stranger', 'Give the app your account password'],
             'A non-essential permission can be declined.',
             'The notice says notifications are not required to join the meeting.')
    k.cloze('The call needs camera access, ___ it does not need access to your contacts.', ['whereas'],
            'Сопоставьте две противоположные потребности.',
            'Whereas противопоставляет доступ к камере и ненужный доступ к контактам.',
            review=('The host can see the invited users, ___ the app does not need your location.',
                    'Whereas связывает две сопоставленные части.'))
    k.translate('Ведущий отправит ссылку только приглашённым участникам.',
                ['The host will send the link only to invited participants'],
                'Для будущего действия используйте will.',
                'Only invited participants ограничивает круг получателей ссылки.')
    k.read('Work device guidance: If you entered your password after opening an unexpected link, disconnect the device '
           'from the network and contact IT using the number in the staff directory. Keep the message for review.',
           'What should you do first after entering the password? Answer with a short action.',
           ['Disconnect the device from the network'],
           'Найдите первое действие после If you entered your password.',
           'Первым пунктом указано disconnect the device from the network.', transfer=True)
    k.write('Вы не уверены, действительно ли ведущему нужны ваши личные данные. Попросите его подтвердить запрос. '
            'Начните с Could you confirm.',
            ['Could you confirm whether you need my personal data'],
            'Задайте уточняющий вопрос, прежде чем отправлять данные.',
            'Could you confirm whether you need my personal data? — просьба подтвердить необходимость данных.',
            transfer=True)
    k.read('Permission summary: Camera and microphone access are used during calls. Location access is optional and '
           'only sets the time zone. Contacts are not used. You can change permissions in Settings.',
           'Which access can you decline without affecting the call? Answer with two words.', ['location access'],
           'Найдите permission, которое названо optional.',
           'Location access is optional, а камера и микрофон используются во время звонка.', transfer=True)
    k.create(units, 'B1', 'Безопасность видеовстреч',
             'Проверить запросы приложения и выбрать безопасный способ участия во встрече.',
             'Проверяйте, зачем приложению нужны личные данные и разрешения. Unless означает «если не» и вводит '
             'исключение; whereas сопоставляет два факта. Вежливый вопрос помогает уточнить цель запроса.\n\n'
             'Do not share personal data unless you know who will receive it.\n'
             'The call needs camera access, whereas it does not need your location.',
             ['b1.interaction.digital-safety'],
             'Could you explain why the app needs camera access?')