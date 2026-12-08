from UnitKit import Kit, RELAY


def build_learning_progress(units):
    k = Kit('b1.learning-progress', 1)
    k.lex('course outline', 'план курса', 'expressions',
          'The ___ shows which topics we will cover each week. (В плане курса указано, какие темы мы будем проходить каждую неделю.)',
          'Check the ___ before choosing an optional workshop. (Проверьте план курса перед выбором дополнительного семинара.)',
          'Course outline — краткий план тем и занятий курса.')
    k.lex('learning objective', 'цель обучения', 'expressions',
          'By the end of this module, learners should meet one clear ___. (К концу модуля учащиеся должны достичь одной чёткой цели обучения.)',
          'Write a ___ before you choose a practice activity. (Запишите цель обучения перед выбором упражнения.)',
          'Learning objective — конкретный результат, которого нужно достичь в обучении.')
    k.lex('entry requirement', 'условие для поступления на курс', 'expressions',
          'A short placement check is the only ___. (Короткая проверка уровня — единственное условие для поступления на курс.)',
          'Ask the organiser whether you meet each ___. (Уточните у организатора, выполняете ли вы все условия для поступления.)',
          'Entry requirement — условие, которому нужно соответствовать, чтобы начать курс.')
    k.lex('assignment deadline', 'срок сдачи задания', 'expressions',
          'The ___ is listed in the course outline. (Срок сдачи задания указан в плане курса.)',
          'Set a reminder a day before the ___. (Поставьте напоминание за день до срока сдачи задания.)',
          'Assignment deadline — последний срок, к которому нужно сдать учебную работу.')
    k.lex('study group', 'учебная группа', 'expressions',
          'Our ___ meets online every Wednesday. (Наша учебная группа встречается онлайн каждую среду.)',
          'A small ___ can compare answers after the lesson. (Небольшая учебная группа может сравнить ответы после занятия.)',
          'Study group — несколько учащихся, которые вместе повторяют материал.')
    k.lex('feedback session', 'разбор обратной связи', 'expressions',
          'The tutor booked a ___ to discuss our first drafts. (Преподаватель назначил разбор обратной связи по первым черновикам.)',
          'Bring one question to the ___ about your writing. (Подготовьте один вопрос о своей письменной работе к разбору обратной связи.)',
          'Feedback session — занятие, на котором обсуждают комментарии к работе.')
    k.lex('catch up on a lesson', 'наверстать пропущенное занятие', 'phrasal',
          'I used the recording to ___ after missing Tuesday’s class. (Я воспользовался записью, чтобы наверстать пропущенное занятие во вторник.)',
          'The notes helped her ___ before the study group met. (Заметки помогли ей наверстать пропущенное занятие до встречи учебной группы.)',
          'Catch up on a lesson — изучить материал пропущенного занятия.')
    k.lex('keep up with the course', 'не отставать от курса', 'phrasal',
          'A weekly study plan helps me ___. (Недельный план занятий помогает мне не отставать от курса.)',
          'He reduced optional tasks so he could ___. (Он сократил дополнительные задания, чтобы не отставать от курса.)',
          'Keep up with the course — продолжать заниматься в темпе программы.')
    k.lex('learning strategy', 'учебная стратегия', 'expressions',
          'A weekly review is one useful ___. (Еженедельное повторение — одна из полезных учебных стратегий.)',
          'The tutor suggested a ___ for remembering new phrases. (Преподаватель предложил учебную стратегию для запоминания новых выражений.)',
          'Learning strategy — способ, который помогает организовать обучение и закреплять материал.')
    k.lex('revise your notes', 'повторить свои записи', 'expressions',
          'Please ___ before the short review quiz. (Повторите свои записи перед короткой проверочной работой.)',
          'You should ___ after class so that the new phrases stay clear. (После занятия стоит повторить записи, чтобы не забыть новые выражения.)',
          'Revise your notes — снова просмотреть записи, чтобы закрепить материал.')

    k.choice('You missed one class because of a work shift and have access to the lesson recording. What is the most useful first step?',
             'Watch the missed lesson and note one question',
             ['Skip the rest of the course', 'Ask another learner to do your assignment', 'Change every answer in the workbook'],
             'Use the available material to identify what you need to clarify.',
             'Reviewing the recording helps you catch up and prepare a focused question.')
    k.assemble('Спросите преподавателя: «Какую тему мне повторить перед следующим занятием?»',
               ['Which topic should I revise before class?'],
               'Начните с Which topic should I revise.',
               'После should используйте начальную форму revise.')
    k.cloze('I ___ the first two units, so I can join the study group now.', ['have completed'],
            'Недавнее действие важно для текущей ситуации.',
            'Present Perfect: have completed показывает, что первые два модуля уже завершены и теперь можно присоединиться к группе.',
            review=('She ___ the practice tasks, so she is ready for the feedback session.',
                    'Свяжите завершённые задания с готовностью к разбору: has completed.'))
    k.fix('I attend this course since September. Исправьте фразу.',
          ['I have been attending this course since September'],
          'Since указывает на момент начала, а обучение продолжается сейчас.',
          'Используйте Present Perfect Continuous: have been attending.')
    k.translate('Я пропустил занятие, поэтому посмотрю запись сегодня вечером.',
                ['I missed the class, so I will watch the recording this evening'],
                'Передайте завершённое событие и план на вечер.',
                'Past Simple сообщает о пропуске, а will watch — о плане посмотреть запись.')
    k.read('Course note: The first module introduces note-taking. The second module practises short presentations. '
           'A feedback session is scheduled for Friday at 16:00. Bring one question about your draft.',
           'When is the feedback session? Answer with the day and time.', ['Friday at 16:00', 'Friday at four'],
           'Найдите время рядом со словами feedback session.',
           'Разбор обратной связи запланирован на Friday at 16:00.')
    k.dialogue(['Mila: I understand the examples, but I am not sure how to organise my notes.',
                'Jon: The tutor is holding a feedback session after class.',
                'Mila: I will ask how to group the key phrases.'],
               'What will Mila ask the tutor about?', ['how to group the key phrases', 'grouping the key phrases'],
               'Найдите план в последней реплике.',
               'Mila спросит, как сгруппировать основные выражения.')
    k.write('Напишите преподавателю: вы закончили первый черновик и хотите узнать, когда можно обсудить обратную связь.',
            ['I have finished my first draft. Could you let me know when we can discuss the feedback?'],
            'Сообщите о завершённой работе и задайте вежливый вопрос о времени.',
            'Present Perfect связывает готовый черновик с текущей просьбой.')
    k.listen('The study group meets at six on Thursday. Bring your notes from unit four.',
             'Когда встречается учебная группа? Ответьте днём и временем.', ['Thursday at six', 'six on Thursday'],
             'Прослушайте первое предложение.',
             'Группа встречается at six on Thursday.')
    k.choice('You are falling behind because the course has two optional practice tasks each week. What is a sensible plan?',
             'Prioritise the required work and ask which optional task matters most',
             ['Stop attending without telling anyone', 'Submit unfinished work as complete', 'Try to finish every task in one evening'],
             'Keep a realistic workload and clarify priorities.',
             'A manageable plan protects the required learning goals and makes it easier to keep up.')
    k.assemble('Скажите: «Я занимаюсь на курсе уже три месяца».',
               ['I have been studying for three months.'],
               'Начните с I have been studying.',
               'For three months обозначает длительность, а Present Perfect Continuous — продолжающееся обучение.')
    k.cloze('___ I had prepared my notes, I still needed to check two examples.', ['Although'],
            'Свяжите ожидание и факт, который ему противоречит.',
            'Although вводит уступку: подготовленные записи не отменили необходимость проверить примеры.',
            review=('___ the first draft was complete, I asked a classmate to read it once more.',
                    'Although вводит факт, который не отменяет следующую просьбу.'))
    k.fix('The tutor suggested me to review unit three. Исправьте фразу.',
          ['The tutor suggested that I review unit three'],
          'После suggest не используйте конструкцию suggest someone to do.',
          'Скажите suggested that I review unit three.')
    k.read('Study plan: The learner has completed the first two modules and can attend a practice group on Monday. '
           'The next assignment is due on 18 March. The tutor recommends reviewing the listening notes before starting it.',
           'What should the learner review before starting the assignment?', ['the listening notes'],
           'Найдите рекомендацию в последнем предложении.',
           'До задания преподаватель советует повторить записи по аудированию.', transfer=True)
    k.dialogue(['Tutor: You have made steady progress with the weekly tasks.',
                'Arun: I still find the longer instructions difficult.',
                'Tutor: Try underlining the action words before you begin.'],
               'What strategy does the tutor suggest?', ['underline the action words', 'underline action words'],
               'Найдите совет в последней реплике.',
               'Преподаватель предлагает подчёркивать слова, обозначающие действия.', transfer=True)
    k.write('Напишите участнику учебной группы: вы посмотрите запись пропущенного занятия и попросите его проверить ваши записи после этого.',
            ['I will watch the recording of the class I missed. Could you check my notes afterwards?'],
            'Назовите два последовательных действия и вежливо попросите о помощи.',
            'Сообщение отделяет ваш план от просьбы коллеге.', transfer=True)
    k.card(RELAY, 'Напоминание преподавателя: “Bring one question about your assignment to Friday’s feedback session.”' + chr(10) + chr(10) +
           'Передайте напоминание участнику группы по-английски.',
           ['Bring one question about your assignment to Friday’s feedback session'],
           'Сохраните предмет вопроса и время встречи.',
           'К пятничному разбору нужно подготовить вопрос о задании.')
    k.listen('The lesson starts at half past seven. The worksheet is optional today.',
             'Во сколько начинается онлайн-занятие? Ответьте временем.', ['7:30', 'half past seven'],
             'Прослушайте первое предложение.',
             'Занятие начинается at half past seven.')
    k.choice('Your course outline lists an extra workshop, but it is not part of the required assessment. What should you do if time is limited?',
             'Complete the required task first and decide whether the workshop supports your goal',
             ['Assume the workshop replaces the assignment', 'Ignore the course outline', 'Ask someone else to attend for you'],
             'Check how the optional activity relates to your current objective.',
             'Prioritise required work, then choose optional practice based on your learning objective.')
    k.cloze('If I ___ the next module this week, I will have time to revise before the quiz.', ['finish'],
            'Это реальный план на будущее.',
            'First conditional: после if используйте Present Simple finish; в главной части — will have.',
            review=('If the group ___ early, we will compare our answers before class.',
                    'В реальном условии после if используйте Present Simple: finishes.'))
    k.translate('Я добился прогресса, но мне ещё нужно повторить записи по аудированию.',
                ['I have made progress, but I still need to revise my listening notes'],
                'Соедините результат с задачей, которая остаётся.',
                'Have made описывает результат к настоящему моменту; still need указывает на оставшуюся задачу.')
    k.read('Class update: The tutor moved the optional workshop to 21 March. The assignment deadline remains 18 March. '
           'Learners who need extra practice can join the study group on Monday.',
           'What is the assignment deadline? Answer with the date.', ['18 March'],
           'Сравните даты задания и дополнительного семинара.',
           'Срок задания остался 18 March.', transfer=True)
    k.write('Сообщите преподавателю: вы посмотрели запись, выполнили обязательное задание и попросите подсказать, какой навык стоит практиковать дальше.',
            ['I watched the recording and completed the required assignment. Could you suggest which skill I should practise next?'],
            'Кратко перечислите завершённые действия и задайте вопрос о следующем шаге.',
            'В сообщении факты о проделанной работе отделены от запроса рекомендации.', transfer=True)
    k.read('Tutor’s note: Several learners have completed the outline, but the examples section is still missing. '
           'Please add two examples before sharing the draft with the study group.',
           'What should learners add before sharing the draft?', ['two examples'],
           'Найдите инструкцию после слова Please.',
           'До отправки черновика нужно добавить два примера.', transfer=True)
    k.create(units, 'B1', 'Прогресс на учебном курсе',
             'Обсудить прогресс в обучении, объяснить затруднение и уточнить следующий практический шаг.',
             'Present Perfect связывает недавний результат с текущей задачей; Present Perfect Continuous подчёркивает '
             'продолжающееся обучение. Since указывает на начало периода, for — на его длительность. Although вводит '
             'уступку, а после suggest можно использовать that + подлежащее + начальную форму глагола.' + chr(10) + chr(10) +
             'I have completed the first module, but I still need to revise my listening notes.' + chr(10) +
             'I have been attending the course since September.',
             ['b1.interaction.learning-progress'],
             'Could you suggest which topic I should revise before the next class?')