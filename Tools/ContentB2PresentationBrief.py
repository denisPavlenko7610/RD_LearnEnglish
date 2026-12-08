from UnitKit import Kit, RELAY


def build_presentation_brief(units):
    k = Kit('b2.presentation-brief', 1)
    k.lex('presentation outline', 'план презентации', 'expressions',
          'The ___ gives each section a clear purpose. (В плане презентации каждому разделу отведена чёткая цель.)',
          'We shortened the ___ after the speaking slot was reduced. (Мы сократили план презентации, когда время выступления уменьшили.)',
          'Presentation outline — план разделов и основных мыслей выступления.')
    k.lex('opening statement', 'вступительное утверждение', 'expressions',
          'The ___ explains why the recommendation matters. (Вступительное утверждение объясняет, почему рекомендация важна.)',
          'A concise ___ helps the audience understand the topic. (Краткое вступительное утверждение помогает аудитории понять тему.)',
          'Opening statement — начальная фраза, которая обозначает тему и цель выступления.')
    k.lex('key finding', 'основной вывод', 'expressions',
          'The survey’s ___ was that response times varied by region. (Основной вывод опроса состоял в том, что время ответа различалось по регионам.)',
          'State one ___ before you explain the supporting details. (Назовите один основной вывод, прежде чем объяснять детали.)',
          'Key finding — наиболее важный результат анализа или исследования.')
    k.lex('supporting evidence', 'подтверждающие данные', 'expressions',
          'Include ___ for each major claim. (Приведите подтверждающие данные к каждому важному утверждению.)',
          'The audience asked whether the ___ came from a recent trial. (Аудитория спросила, получены ли подтверждающие данные из недавнего испытания.)',
          'Supporting evidence — факты или результаты, которые обосновывают вывод.')
    k.lex('slide deck', 'набор слайдов', 'expressions',
          'Please send the ___ to the team before the rehearsal. (Отправьте набор слайдов команде до репетиции.)',
          'The revised ___ contains a chart and a short summary. (В обновлённом наборе слайдов есть диаграмма и краткое резюме.)',
          'Slide deck — комплект слайдов, используемых во время презентации.')
    k.lex('time limit', 'ограничение по времени', 'expressions',
          'The ___ is eight minutes, including the introduction. (Ограничение по времени — восемь минут, включая вступление.)',
          'We removed one example to stay within the ___. (Мы убрали один пример, чтобы уложиться в ограничение по времени.)',
          'Time limit — максимальная продолжительность выступления или задания.')
    k.lex('audience question', 'вопрос аудитории', 'expressions',
          'Leave a moment at the end for an ___. (Оставьте в конце время для вопроса аудитории.)',
          'The first ___ asked us to explain the cost estimate. (Первый вопрос аудитории касался оценки стоимости.)',
          'Audience question — вопрос, который слушатель задаёт выступающему.')
    k.lex('transition phrase', 'переходное выражение', 'expressions',
          'Use a ___ to signal that the next point is a limitation. (Используйте переходное выражение, чтобы обозначить ограничение.)',
          'A clear ___ helps listeners follow the change of topic. (Понятное переходное выражение помогает слушателям следить за сменой темы.)',
          'Transition phrase — выражение, которое связывает части выступления.')
    k.lex('counterargument', 'контраргумент', 'words',
          'A fair ___ recognises a reasonable concern before responding. (В корректном контраргументе признают обоснованное сомнение, прежде чем ответить на него.)',
          'Mention the strongest ___ and explain how the evidence addresses it. (Назовите самый убедительный контраргумент и объясните, как на него отвечают данные.)',
          'Counterargument — довод против предлагаемой позиции, который нужно рассмотреть.')
    k.lex('follow-up question', 'уточняющий вопрос', 'expressions',
          'The chair asked a ___ about the expected cost. (Председатель задал уточняющий вопрос об ожидаемой стоимости.)',
          'Prepare for a ___ after you present the timeline. (Подготовьтесь к уточняющему вопросу после представления графика.)',
          'Follow-up question — дополнительный вопрос по уже изложенной теме.')

    k.choice('A team has time to trial only one of two scheduling options. Which opening makes a clear, evidence-led recommendation?',
             'I recommend option B because the trial showed fewer missed handovers',
             ['Option B is obviously better and needs no explanation', 'We can choose anything because both options are identical', 'I will describe the slides without stating a recommendation'],
             'State the proposal and give a relevant reason.',
             'A useful recommendation names an option and connects it to evidence from the trial.')
    k.assemble('Начните вывод: «Наш основной вывод основан на результатах испытания».',
               ['Our finding is based on trial results.'],
               'Начните с Our key finding.',
               'Based on показывает, на каких данных основан вывод.')
    k.cloze('Option A is faster, ___ option B is less expensive.', ['whereas'],
            'Сопоставьте два разных преимущества.',
            'Whereas связывает контрастные свойства двух вариантов.',
            review=('The first design is easier to maintain, ___ the second uses less storage.',
                    'Whereas противопоставляет два преимущества разных вариантов.'))
    k.fix('Could you explain why does the trial exclude remote teams? Исправьте фразу.',
          ['Could you explain why the trial excludes remote teams'],
          'После вводного вопроса why используйте прямой порядок слов.',
          'В косвенном вопросе подлежащее the trial стоит перед сказуемым excludes.')
    k.translate('Наше предложение основано на результатах двухнедельного испытания.',
                ['Our recommendation is based on the results of a two-week trial'],
                'Используйте recommendation и укажите источник данных.',
                'Is based on обозначает основание рекомендации.')
    k.read('Trial summary: Option A reduced handover delays from six per week to three. Option B had no measurable '
           'effect on delays but required less staff time. The team recommends testing Option A with one additional group.',
           'Which option does the team recommend testing next?', ['Option A', 'A'],
           'Найдите рекомендацию в последнем предложении.',
           'Команда рекомендует продолжить испытание Option A.')
    k.dialogue(['Priya: I recommend option A because the trial reduced delays.',
                'Mark: Does the result include the evening shift?',
                'Priya: Not yet. We should test that group before making a wider change.'],
               'Which group still needs to be tested?', ['the evening shift', 'evening shift'],
               'Найдите уточнение в последней реплике.',
               'Пока отдельно нужно проверить вечернюю смену.')
    k.write('Напишите команде: в приложенной презентации вы рекомендуете сначала испытать вариант B и просите прислать уточняющие вопросы до четверга.',
            ['The attached presentation recommends trialling option B first. Please send any follow-up questions by Thursday'],
            'Передайте рекомендацию и задайте срок для вопросов.',
            'Краткое сообщение сообщает решение и конкретное ожидаемое действие.')
    k.listen('The survey supports the proposal, but it excludes feedback from new users.',
             'Чьих отзывов нет в опросе? Ответьте двумя словами.', ['new users'],
             'Прослушайте часть после but.',
             'Опрос не включает отзывы новых пользователей.')
    k.choice('A listener asks about a cost that is not in the presentation. What is the most responsible reply?',
             'I do not have that figure yet; I will confirm it after checking the latest estimate',
             ['The cost is certainly zero', 'We should ignore the question', 'The figure is final even though I have not checked it'],
             'Be transparent about what is known and identify a next step.',
             'Acknowledge the information gap and offer to verify the figure rather than guessing.')
    k.assemble('Перейдите к ограничению: «Теперь рассмотрим, что испытание пока не показывает».',
               ['Now consider what the trial does not show.'],
               'Начните с Now consider.',
               'После does используйте начальную форму show.')
    k.cloze('If we ___ more time, we would test the second option with a larger group.', ['had'],
            'Это гипотетическая ситуация, а не утверждённый план.',
            'Second conditional: после if используйте Past Simple had, а в главной части — would test.',
            review=('If the audience ___ more detail, I would add a short appendix.',
                    'В гипотезе после if используйте Past Simple: needed.'))
    k.fix('The three findings supports the recommendation. Исправьте фразу.',
          ['The three findings support the recommendation'],
          'Подлежащее findings стоит во множественном числе.',
          'Используйте support без окончания -s.')
    k.read('Presentation brief: The speaker has six minutes for the recommendation and two minutes for questions. '
           'The chair will stop the session at 11:30, so the final slide should include the contact details.',
           'How long is the question period? Answer with the number of minutes.', ['two minutes', '2 minutes', 'two'],
           'Сравните время выступления и время для вопросов.',
           'На вопросы отведено two minutes.', transfer=True)
    k.dialogue(['Eli: The recommendation is to move the trial to the west office.',
                'Rosa: Would that affect the teams who work remotely?',
                'Eli: We have not checked that yet, so I will include it in the next review.'],
               'What issue will Eli include in the next review?', ['the effect on remote teams', 'remote teams'],
               'Найдите вопрос Rosa и ответ Eli.',
               'В следующем обзоре проверят влияние на удалённые команды.', transfer=True)
    k.write('Подготовьте краткий ответ аудитории: испытание проходило только в одном офисе, поэтому результат пока нельзя переносить на все команды; предложите следующий шаг.',
            ['The trial covered only one office, so we cannot apply the result to every team yet. I suggest testing it with another group'],
            'Назовите ограничение данных и предложите проверяемое действие.',
            'Ответ отделяет подтверждённый охват испытания от следующего предложения.', transfer=True)
    k.card(RELAY, 'Заметка для выступающего: “Show the cost estimate, mention that remote teams were not included, and invite questions about the next trial.”' + chr(10) + chr(10) +
           'Передайте коллеге три пункта подготовки по-английски.',
           ['Show the cost estimate, mention that remote teams were not included, and invite questions about the next trial'],
           'Сохраните все действия и ограничение по удалённым командам.',
           'В подготовке нужно показать оценку стоимости, назвать ограничение и пригласить вопросы.', transfer=True)
    k.listen('The first option costs less, whereas the second can be introduced sooner.',
             'Какой вариант можно внедрить раньше? Ответьте вариантом.', ['the second option', 'option two'],
             'Прослушайте часть после whereas.',
             'Второй вариант можно внедрить раньше.')
    k.choice('The audience raises a concern that the team has already considered. What response keeps the discussion constructive?',
             'That is an important concern; we compared it with the trial results on the next slide',
             ['That concern is not worth discussing', 'The audience should accept the recommendation without questions', 'I will change the recommendation without checking the evidence'],
             'Recognise the question and explain where the relevant evidence appears.',
             'A calm response acknowledges the concern and directs listeners to the supporting evidence.')
    k.cloze('We can recommend the wider rollout ___ the next trial confirms the same result.', ['provided that'],
            'Укажите обязательное условие для рекомендации.',
            'Provided that вводит условие, которое должно выполниться до расширения запуска.',
            review=('The team can publish the final figures ___ the finance group approves them.',
                    'Provided that вводит необходимое подтверждение перед публикацией.'))
    k.translate('Если аудитория спросит о сроках, я покажу график на следующем слайде.',
                ['If the audience asks about the timing, I will show the schedule on the next slide'],
                'Используйте реальное условие и конкретный ответ.',
                'В First Conditional после if используется Present Simple, затем will + глагол.')
    k.read('Questions from the rehearsal: One listener asked whether the estimate includes staff training. The current '
           'slide deck does not show that cost. The presenter will check with Finance and add a note before Friday.',
           'What will the presenter check before Friday?', ['whether the estimate includes staff training', 'the training cost'],
           'Найдите план после слов will check.',
           'Выступающий уточнит, включено ли обучение сотрудников в смету.', transfer=True)
    k.write('Отправьте организатору последующее сообщение: вы добавили данные о расходах на обучение и просите подтвердить, что слайд с ограничениями останется в презентации.',
            ['I have added the staff training costs. Could you confirm that the slide on limitations will remain in the presentation?'],
            'Сообщите об изменении и задайте косвенный вопрос.',
            'Вопрос просит подтвердить конкретное решение о слайде.', transfer=True)
    k.read('Final rehearsal note: The recommendation is clear, but the opening statement names the result before the '
           'audience knows the problem. Start with the problem, then show the key finding and the proposed action.',
           'What should the speaker explain before showing the key finding?', ['the problem'],
           'Следуйте порядку действий в последнем предложении.',
           'Сначала нужно обозначить проблему.', transfer=True)
    k.create(units, 'B2', 'Рабочая презентация и вопросы аудитории',
             'Представить рекомендацию на основе данных и уверенно отвечать на уточняющие вопросы аудитории.',
             'Whereas помогает сопоставить варианты, а provided that вводит обязательное условие. В косвенном вопросе '
             'сохраняется прямой порядок слов. Для гипотезы используйте if + Past Simple и would + глагол.' + chr(10) + chr(10) +
             'Option A is faster, whereas Option B costs less.' + chr(10) +
             'We can recommend the wider trial provided that the results remain consistent.',
             ['b2.speaking.presentations'],
             'The trial supports this recommendation, but remote teams still need testing.')