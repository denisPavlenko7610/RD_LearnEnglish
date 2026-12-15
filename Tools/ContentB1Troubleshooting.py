from UnitKit import Kit, RELAY


def build_troubleshooting(units):
    k = Kit('b1.troubleshooting', 1)
    k.lex('error message', 'сообщение об ошибке', 'expressions',
          'The ___ appeared after the update. (После обновления появилось сообщение об ошибке.)',
          'The ___ includes a code that support can check. (В сообщении об ошибке есть код, который может проверить поддержка.)',
          'Error message — текст, который сообщает о проблеме в программе или устройстве.')
    k.lex('service interruption', 'перебой в работе сервиса', 'expressions',
          'The ___ lasted for about ten minutes. (Перебой в работе сервиса длился около десяти минут.)',
          'The provider reported a brief ___ overnight. (Провайдер сообщил о коротком ночном перебое в работе.)',
          'Service interruption — временная остановка работы сервиса.')
    k.lex('connection timeout', 'превышение времени ожидания соединения', 'expressions',
          'The upload stopped after a ___. (Загрузка остановилась после превышения времени ожидания соединения.)',
          'A ___ can occur when a server takes too long to respond. (Превышение времени ожидания соединения может произойти, если сервер отвечает слишком долго.)',
          'Connection timeout — ситуация, когда соединение не устанавливается за отведённое время.')
    k.lex('sync status', 'статус синхронизации', 'expressions',
          'Check the ___ before editing the shared copy. (Проверьте статус синхронизации перед редактированием общей копии.)',
          'The ___ changed from paused to complete. (Статус синхронизации изменился с «приостановлено» на «завершено».)',
          'Sync status — состояние обмена изменениями между копиями данных.')
    k.lex('diagnostic check', 'диагностическая проверка', 'expressions',
          'The technician ran a ___ before changing any settings. (Техник провёл диагностическую проверку до изменения настроек.)',
          'A basic ___ confirmed that the device could reach the service. (Базовая диагностическая проверка подтвердила, что устройство подключается к сервису.)',
          'Diagnostic check — проверка, помогающая определить источник неполадки.')
    k.lex('reproduce the fault', 'повторить сбой', 'expressions',
          'We could not ___ on the test device. (Нам не удалось повторить сбой на тестовом устройстве.)',
          'Please ___ and note which step causes it. (Повторите сбой и отметьте, на каком шаге он возникает.)',
          'Reproduce the fault — повторить действия, чтобы снова увидеть ту же неполадку.')
    k.lex('temporary workaround', 'временный обходной способ', 'expressions',
          'Using the desktop version is a ___ until the mobile issue is fixed. (Использование настольной версии — временный обходной способ, пока проблему в мобильной версии не исправят.)',
          'The team shared a ___ while support investigated the cause. (Команда поделилась временным обходным способом, пока поддержка выясняла причину.)',
          'Temporary workaround — временный способ продолжить работу, не устраняя основную причину.')
    k.lex('restore a file', 'восстановить файл', 'expressions',
          'You can ___ from the version history. (Файл можно восстановить из истории версий.)',
          'Before you ___, save a copy of the current version. (Перед восстановлением файла сохраните копию текущей версии.)',
          'Restore a file — вернуть файл к одной из сохранённых версий.')
    k.lex('support request', 'обращение в службу поддержки', 'expressions',
          'Include the error code in your ___. (Укажите код ошибки в обращении в службу поддержки.)',
          'The ___ describes the steps that led to the problem. (В обращении в службу поддержки описаны действия, после которых возникла проблема.)',
          'Support request — сообщение в службу поддержки с описанием проблемы и нужной помощью.')
    k.lex('version history', 'история версий', 'expressions',
          'The ___ shows who changed the shared file and when. (В истории версий видно, кто и когда изменил общий файл.)',
          'Check the ___ before restoring an earlier copy. (Проверьте историю версий перед восстановлением предыдущей копии.)',
          'Version history — список сохранённых вариантов файла и изменений между ними.')

    k.choice('A shared file looks out of date, but the connection is working. What should you check first?',
             'The sync status', ['The screen brightness', 'The keyboard language', 'The device wallpaper'],
             'Look for information about whether recent changes have synced.',
             'The sync status shows whether the latest changes reached the shared copy.')
    k.assemble('Спросите: «Когда начался перебой в работе сервиса?»',
               ['When did the service interruption begin?'],
               'Начните с When did the service interruption.',
               'После did используйте начальную форму begin.')
    k.cloze('We have ___ the service twice, but the error message remains.', ['restarted'],
            'Соедините действие с результатом, который актуален сейчас.',
            'Present Perfect: have + третья форма restarted; сообщение всё ещё отображается.',
            review=('The technician has ___ the service again, but the error still appears.',
                    'После has используйте третью форму restarted.'))
    k.fix('I have sent the support request yesterday. Исправьте фразу.',
          ['I sent the support request yesterday'],
          'Указано завершённое время yesterday.',
          'С конкретным завершённым временем используйте Past Simple: sent.')
    k.translate('Запишите текст сообщения об ошибке перед повторным запуском приложения.',
                ['Record the error message before restarting the app'],
                'Используйте повелительную форму и before + глагол с -ing.',
                'Record the error message before restarting the app — запишите сообщение до перезапуска.')
    k.read('Support note: The shared file stopped updating at 10:15. The sync status is paused. The connection test '
           'passed, and the original copy is still available in version history.',
           'Which check has already passed? Answer with two words.', ['the connection test'],
           'Найдите предложение с passed.',
           'В заметке сказано: the connection test passed.')
    k.dialogue(['Leah: The upload stops after a connection timeout.',
                'Sam: Have you checked the sync status?',
                'Leah: Yes. It says paused, so I will contact support.'],
               'What did Sam ask Leah to check? Answer with a short phrase.', ['the sync status'],
               'Найдите вопрос во второй реплике.',
               'Sam спросил о статусе синхронизации.')
    k.write('Опишите проблему поддержке: после перезапуска появляется сообщение об ошибке. Попросите проверить статус синхронизации.',
            ['The error message appears after every restart. Could you check the sync status?'],
            'Укажите повторяющийся симптом и задайте конкретный вопрос.',
            'Краткое обращение сообщает, что происходит, и просит о проверке.')
    k.listen('The upload stopped at ten fifteen. I checked the connection and restarted.',
             'Во сколько остановилась загрузка? Ответьте временем.', ['10:15', 'ten fifteen'],
             'Прослушайте первое предложение.',
             'Загрузка остановилась at ten fifteen — в 10:15.')
    k.choice('The latest shared file may be incomplete. What is a sensible step before restoring an older version?',
             'Save a separate copy of the current file',
             ['Delete the version history', 'Change several settings at once', 'Rename the only copy and close it'],
             'Keep the current work available while checking earlier versions.',
             'Saving a separate copy protects current work while you inspect version history.')
    k.assemble('Спросите: «Можете ли вы повторить сбой на другом устройстве?»',
               ['Could you reproduce the fault on another device?'],
               'Начните с Could you reproduce the fault.',
               'После could используйте начальную форму reproduce.')
    k.cloze('If the issue happens again, ___ the exact time.', ['record'],
            'После условия дайте короткую инструкцию.',
            'В главной части условного предложения используйте повелительную форму record.',
            review=('If the upload pauses again, ___ the error code before restarting.',
                    'Сначала сохраните код ошибки: record.'))
    k.fix('Вчерашняя проверка уже закончена. Исправьте фразу: The technician has checked the connection yesterday.',
          ['The technician checked the connection yesterday',
           'Yesterday, the technician checked the connection',
           'Yesterday the technician checked the connection'],
          'Yesterday указывает на завершённое время. Исправьте только форму времени.',
          'Для завершённого времени yesterday используйте Past Simple. Без такого указания Present Perfect может описывать актуальный результат: The technician has checked the connection.')
    k.read('Recovery note: Make a separate copy before changing the shared file. Check version history and choose the '
           'latest complete version. If the sync status is paused, contact the team before editing again.',
           'What should you do before changing the shared file?', ['Make a separate copy', 'Save a separate copy'],
           'Найдите инструкцию в первом предложении.',
           'Сначала нужно сделать отдельную копию.', transfer=True)
    k.dialogue(['Ivo: The last section is missing from the shared file.',
                'Marta: Could we check version history before restoring a copy?',
                'Ivo: Yes. The latest complete version is from 11:20.'],
               'What do they plan to check before restoring a copy?', ['version history', 'the version history'],
               'Найдите предложение с Could we check.',
               'Сначала они проверят историю версий.', transfer=True)
    k.write('Передайте поддержке: сбой повторяется только после подключения к гостевой сети; попросите подсказать следующий диагностический шаг.',
            ['The fault happens only after I connect to the guest network. Could you suggest the next diagnostic check?'],
            'Опишите условие повторения и задайте один конкретный вопрос.',
            'Сообщение отделяет наблюдаемый факт от просьбы о следующем шаге.', transfer=True)
    k.card(RELAY, 'Заметка для команды: “Keep the current file, check version history and restore only the latest complete copy.”\n\n'
           'Передайте порядок действий коллеге по-английски.',
           ['Keep the current file, check version history and restore only the latest complete copy'],
           'Сохраните все три действия и слово only.',
           'Сначала оставьте текущий файл, затем проверьте историю и восстановите полную версию.')
    k.listen('The fault appears when two copies are open. I have not changed the file.',
             'Что говорящий пока не делал? Ответьте коротко.', ['changed the file', 'changed the original file'],
             'Прослушайте второе предложение.',
             'Говорящий ещё не менял файл.')
    k.choice('A temporary workaround has restored access, but the cause is unknown. What should the update say?',
             'Access is restored for now; the cause is still being checked',
             ['The issue can never happen again', 'The service has permanently changed', 'No further checks are needed'],
             'Separate the temporary result from the unresolved cause.',
             'A workaround can restore access without proving that the underlying cause is fixed.')
    k.cloze('We could restore a file ___ the version history shows the correct copy.', ['if'],
            'Введите условие для восстановления.',
            'If вводит условие: сначала убедитесь, что история показывает нужную копию.',
            review=('The team can close the support request ___ the sync status stays complete.',
                    'If вводит проверяемое условие для закрытия обращения.'))
    k.translate('Поддержка попросила нас повторить сбой после обновления.',
                ['Support asked us to reproduce the fault after the update'],
                'Передайте просьбу с asked us to.',
                'Reproduce the fault — повторить сбой в тех же условиях.')
    k.read('Incident update: The interruption began at 09:40 and affected shared uploads. The connection is stable '
           'again, but one file still shows a paused sync status. The support request includes the error code.',
           'What is still paused? Answer with two words.', ['sync status'],
           'Найдите, что именно показывает paused.',
           'В заметке сказано, что paused отображается у статуса синхронизации.', transfer=True)
    k.write('Напишите коллеге: вы сохранили копию, проверили историю версий и восстановите файл только после подтверждения нужной версии.',
            ['I saved a copy and checked the version history. I will restore the file only after confirming the correct version'],
            'Передайте выполненные действия и условие будущего восстановления.',
            'Сообщение отличает завершённые проверки от следующего условного действия.', transfer=True)
    k.read('Ticket update: The diagnostic check passed on the office network. The same account showed a connection '
           'timeout on the guest network. The team has not changed the account settings.',
           'On which network did the timeout occur? Answer with two words.', ['guest network'],
           'Сопоставьте timeout с сетью в последнем предложении.',
           'Превышение времени ожидания соединения было в гостевой сети.', transfer=True)
    k.open_response('Напишите короткое обновление по тикету на английском.',
                    'Тикет: после перезапуска приложения ошибка синхронизации появилась снова. Проверка соединения '
                    'прошла успешно, но причина пока неизвестна. Intent rubric: сообщите текущий статус, назовите '
                    'уже выполненную проверку и попросите предложить следующий диагностический шаг.',
                    ['The sync error returned after I restarted the app. The connection test passed, but I haven\'t '
                     'found the cause. Could you suggest the next check?',
                     'I restarted the app, and the sync error is still there. The connection test passed. What '
                     'should I check next?'],
                    'Проверьте, что ответ сообщает статус, выполненную проверку и следующий шаг.',
                    'Сравните смысл ответа с тремя пунктами rubric. Модель — пример, а свободная формулировка '
                    'не оценивается автоматически по грамматике.')
    k.create(units, 'B1', 'Рабочая техническая неполадка',
             'Описать знакомый технический сбой, перечислить уже выполненные проверки и запросить следующий шаг.',
             'При описании неполадки отделяйте наблюдаемые факты от предположений: укажите, когда возникла ошибка, '
             'какие шаги уже выполнены и что показывает статус. Present Perfect связывает недавнее действие с текущим '
             'результатом; Past Simple используйте с завершённым временем. Сохраните копию перед восстановлением файла.\n\n'
             'We have restarted the app, but the sync status is still paused.\n'
             'The connection test passed yesterday, and the upload is working now.',
             ['b1.interaction.troubleshooting'],
             'Could you check the sync status and suggest the next diagnostic step?')