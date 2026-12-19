VOCABULARY = 'Введите английское слово или выражение по смыслу.'
CHOICE = 'Выберите подходящий вариант'
GAP = 'Введите пропущенное слово или выражение'
TRANSLATE = 'Переведите на английский'
READ = 'Прочитайте и ответьте по-английски'
DIALOGUE = 'Прочитайте диалог и ответьте по-английски.'
ASSEMBLE = 'Соберите английскую фразу из слов.'
FIX = 'Исправьте английскую фразу целиком.'
WRITE = 'Напишите короткое сообщение по-английски'
RELAY = 'Передайте информацию по-английски'


class Kit:
    def __init__(self, unit_id, start):
        self.unit_id = unit_id
        self.number = start
        self.lexical = []
        self.skills = []

    def lex(self, term, meaning, kind, context, review, explanation, answers=None):
        hint = f'Начало ответа: {term[:max(2, len(term) // 2)].rstrip()}…'
        slug = ''.join(c if c.isalnum() else '-' for c in term.lower()).strip('-')
        self.lexical.append(dict(
            id=f'{self.unit_id}.{slug}', prompt=VOCABULARY, context=context, answers=answers or [term],
            options=[], hint=hint, explanation=explanation, vocabularyTerm=term, vocabularyMeaning=meaning,
            vocabularyKind=kind, reviewContext=dict(context=review, hint=hint, explanation=explanation)))

    def card(self, prompt, context, answers, hint, explanation, options=None, review=None, **extra):
        card = dict(id=f'{self.unit_id}.{self.number:02}', prompt=prompt, context=context, answers=list(answers),
                    options=options or [], hint=hint, explanation=explanation)
        if review:
            card['reviewContext'] = dict(context=review[0], hint=hint, explanation=review[1])
        card.update(extra)
        self.number += 1
        self.skills.append(card)

    def choice(self, context, answer, wrong, hint, explanation):
        self.card(CHOICE, context, [answer], hint, explanation, options=[answer] + list(wrong))

    def cloze(self, context, answers, hint, explanation, review=None):
        self.card(GAP, context, answers, hint, explanation, review=review)

    def assemble(self, context, answers, hint, explanation):
        self.card(ASSEMBLE, context, answers, hint, explanation, tokens=answers[0].split())

    def fix(self, context, answers, hint, explanation):
        self.card(FIX, context, answers, hint, explanation)

    def translate(self, context, answers, hint, explanation):
        self.card(TRANSLATE, context, answers, hint, explanation)

    def read(self, text, question, answers, hint, explanation, transfer=False, as_reading_source=False):
        extra = self._flag(transfer)
        if as_reading_source:
            extra['transcript'] = text
        context = question if as_reading_source else f'{text}\n\n{question}'
        self.card(READ, context, answers, hint, explanation, **extra)

    def dialogue(self, lines, context, answers, hint, explanation, transfer=False):
        self.card(DIALOGUE, context, answers, hint, explanation, dialogue='\n\n'.join(lines), **self._flag(transfer))

    def write(self, context, answers, hint, explanation, review=None, transfer=False):
        self.card(WRITE, context, answers, hint, explanation, review=review, **self._flag(transfer))

    def open_response(self, prompt, context, answers, hint, explanation):
        self.card(prompt, context, answers, hint, explanation, openResponse=True)

    def relay(self, context, answers, hint, explanation):
        self.card(RELAY, context, answers, hint, explanation)

    def listen(self, speech, context, answers, hint, explanation, transfer=False):
        self.card(READ, context, answers, hint, explanation, transcript=speech, **self._flag(transfer))

    @staticmethod
    def _flag(transfer):
        return dict(transfer=True) if transfer else {}

    def create(self, units, level, title, goal, rule, descriptors, model, lead=2):
        exercises = self.skills[:lead] + self.lexical + self.skills[lead:]
        units.append(dict(id=self.unit_id, level=level, title=title, goal=goal, rule=rule, exercises=exercises,
                          descriptors=list(descriptors), modelPhrase=model))

    def apply(self, units, goal, rule, descriptors, model):
        topic = next(u for u in units if u['id'] == self.unit_id)
        topic.update(rule=rule, descriptors=list(descriptors))
        if goal:
            topic['goal'] = goal
        if model:
            topic['modelPhrase'] = model
        topic['exercises'].extend(self.lexical)
        topic['exercises'].extend(self.skills)
