def descriptor(skill, scale, statement, level='A1'):
    return dict(skill=skill, level=level, scale=scale, statement=statement, review='pending')


DESCRIPTORS = {
    'a1.listening.announcements': descriptor(
        'listening', 'Listening to announcements and instructions',
        'Pick out a key detail such as a route number or time from a short, slow, clear announcement.'),
    'a1.listening.short-statements': descriptor(
        'listening', 'Overall listening comprehension',
        'Pick out a key detail from a very short, slow, clear personal or service statement.'),
    'a1.reading.orientation': descriptor(
        'reading', 'Reading for orientation',
        'Find a specific detail on a route list, timetable, menu or short notice.'),
    'a1.reading.messages': descriptor(
        'reading', 'Reading correspondence',
        'Understand a short, simple message or card with names, jobs and places.'),
    'a1.interaction.transactions': descriptor(
        'interaction', 'Transactions to obtain goods and services',
        'Ask for and pay for a ticket, food or a drink using learned phrases.'),
    'a1.interaction.information': descriptor(
        'interaction', 'Information exchange',
        'Ask and answer simple questions about routes, times, prices and places.'),
    'a1.interaction.conversation': descriptor(
        'interaction', 'Conversation',
        'Greet someone, introduce yourself and ask where a person is from.'),
    'a1.production.self-description': descriptor(
        'speaking', 'Overall spoken production',
        'Say who you are, where you are from and what you do.'),
    'a1.production.places': descriptor(
        'speaking', 'Overall spoken production',
        'Describe a room or flat with simple there is and there are sentences.'),
    'a1.production.routines': descriptor(
        'speaking', 'Overall spoken production',
        'Describe a daily routine with simple sentences about times and habits.'),
    'a1.vocabulary.range': descriptor(
        'vocabulary', 'Vocabulary range',
        'Use a basic range of words and phrases for concrete everyday situations.'),
    'a1.writing.messages': descriptor(
        'writing', 'Notes, messages and forms',
        'Write a one-sentence message that gives a time, number or place.'),
    'a1.mediation.relay': descriptor(
        'mediation', 'Relaying specific information',
        'Pass a time, number, price or name from a notice to another person.'),
}

DESCRIPTORS.update({
    'a2.production.experience': descriptor(
        'speaking', 'Sustained monologue: Describing experience',
        'Describe past events and personal experiences in simple connected sentences.', 'A2'),
    'a2.production.plans': descriptor(
        'speaking', 'Overall spoken production',
        'Describe plans and arrangements in simple sentences.', 'A2'),
    'a2.interaction.conversation': descriptor(
        'interaction', 'Conversation',
        'Exchange news and arrangements in short everyday conversations.', 'A2'),
    'a2.listening.short-messages': descriptor(
        'listening', 'Overall listening comprehension',
        'Understand the main point of short, clear messages about familiar topics.', 'A2'),
    'a2.reading.messages': descriptor(
        'reading', 'Reading correspondence',
        'Understand short, simple personal and work messages.', 'A2'),
    'a2.writing.messages': descriptor(
        'writing', 'Notes, messages and forms',
        'Write short notes and messages about plans, past events and arrangements.', 'A2'),
    'a2.mediation.relay': descriptor(
        'mediation', 'Relaying specific information',
        'Pass on specific information from a short message to another person.', 'A2'),
    'a2.interaction.services': descriptor(
        'interaction', 'Transactions to obtain goods and services',
        'Handle simple service situations such as moving a booking or returning an item.', 'A2'),
    'a2.interaction.information': descriptor(
        'interaction', 'Information exchange',
        'Ask for and give simple information about arrivals, problems and arrangements.', 'A2'),
    'a2.vocabulary.range': descriptor(
        'vocabulary', 'Vocabulary range',
        'Use a sufficient range of words and phrases for familiar everyday situations.', 'A2'),
    'b1.interaction.digital-safety': descriptor(
        'interaction', 'Information exchange',
        'Explain a familiar privacy concern, ask for clarification and agree on a practical next step.', 'B1'),
    'b2.interaction.meetings': descriptor(
        'interaction', 'Formal discussion and meetings',
        'Summarise positions, clarify trade-offs and agree follow-up actions in a structured meeting.', 'B2'),
    'b1.interaction.troubleshooting': descriptor(
        'interaction', 'Information exchange',
        'Describe a familiar technical problem, explain steps already taken and ask for or give practical instructions.', 'B1'),
    'b2.writing.professional-correspondence': descriptor(
        'writing', 'Correspondence',
        'Write a clear, tactful professional message that explains a request, gives relevant details and asks for a specific response.', 'B2'),
    'b1.interaction.learning-progress': descriptor(
        'interaction', 'Information exchange',
        'Describe progress on a familiar course, explain a learning difficulty and ask a focused question about a next step.', 'B1'),
    'b2.speaking.presentations': descriptor(
        'speaking', 'Addressing audiences',
        'Present a reasoned recommendation to a familiar professional audience, support it with relevant points and respond to follow-up questions.', 'B2'),
})

BUS_UNIT = (
    'a1.listening.announcements',
    'a1.reading.orientation',
    'a1.interaction.transactions',
    'a1.interaction.information',
    'a1.writing.messages',
    'a1.mediation.relay',
)
