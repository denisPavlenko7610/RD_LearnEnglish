from UnitKit import LISTEN

VOICES = ('af_heart', 'am_michael', 'bf_emma', 'bm_george')


def add_a2_recordings(units):
    by_id = {card['id']: card for unit in units if unit['level'] == 'A2' for card in unit['exercises']}
    for index, row in enumerate(CONTEXTS.strip().splitlines()):
        suffix, extra = row.split(' | ', 1)
        card = by_id[f'a2.{suffix}']
        if 'speechText' in card:
            transcript = card['speechText']
        else:
            transcript, card['context'] = card['context'].split('\n\n', 1)
            card['prompt'] = LISTEN
        card['speechText'] = f'{transcript} {extra}'
        card['recordingVoice'] = VOICES[index % len(VOICES)]


CONTEXTS = '''
past.18 | It was raining when I left the house, and I did not want to wait in the rain. I got to the office just before the meeting started, so I had time to make a coffee.
past.21 | The room was ready when we got here. We left our coats upstairs and went out for a walk. Now we are back in the room, and we are going to have dinner soon.
last-weekend.18 | The museum had a room full of old trains. We stayed there longer than we planned. In the afternoon we walked by the river and bought a postcard before we went home.
last-weekend.21 | It was too cold to swim that morning, but the sky was clear. Later we found a café near the water and sat outside. We met our friends there before going home.
past-continuous.18 | My sister was calling from the station. She wanted to know where to meet me. I went to the window, checked the weather, and told her I would be there in ten minutes.
past-continuous.21 | We were still a long way from the car. My friend had an umbrella, so we shared it. We stopped under a tree to check the map and found a shorter way back.
plans.18 | I have already booked a room near the coast. I want to spend a few days by the sea and take the train to a small town nearby. My cousin might come with me.
plans.20 | I will wait beside the main doors so you can find me easily. The café there opens early. If you get there before me, buy your ticket and I will see you outside.
invitations.18 | We are meeting in the park near my flat. You do not need to bring food, but please bring something to drink. If the weather is bad, we can have lunch at my place.
invitations.21 | It will be a small group, mostly people from our class. We will start at seven, but you can come later if you are working. I can send you the address this afternoon.
experience.18 | I started early this morning and took a break at noon. It took longer than I thought. I am free now, so I am going to meet a friend for a walk in the park.
experience.21 | Her train was a little late. She took a taxi from the station and left her bag in her room. She is going to call us before she goes out for dinner.
conversation.18 | I heard the wrong day when we spoke on the phone. I have checked the message now. The room and the time are the same as before. Please tell the rest of the group.
conversation.20 | The number on the old notice is wrong. Follow the signs down the stairs and turn left. Please have your ticket ready before you get on. The doors will close shortly before departure.
progress-update.18 | I need to check two names and add the correct date. After that I can email it to our manager. The meeting is tomorrow, so there is still time for her to read it.
progress-update.21 | We have all the information for the report. I am checking the figures this morning. We should have time to finish the last few pages before lunch and look at the whole report together.
choosing-flat.18 | The bigger place has room for a large table, and the smaller one has a nice view. Both places are near a bus stop. We can visit them again if you want to compare.
choosing-flat.21 | It looks away from the main road and has thick windows. The first place has a better kitchen, but you can hear the traffic there. The third place is next to a busy café.
delivery-update.19 | The driver left our office this morning and will be in your area after lunch. If nobody answers the door, we will leave a note. You can use the number on the note to contact us.
delivery-update.21 | The driver waited for a few minutes and then left a card near the door. Please use the number on the card to arrange a new time. We can come back when someone is there.
change-booking.19 | The room is not free at our old time, and I need to finish a call first. If the new time works for you, I will reserve the room and tell the rest of the team.
change-booking.21 | I have to take my car to the garage at the old time. I am free in the morning or after lunch on the new day. Please let me know which time is better for you.
return-item.19 | I bought it last week, but the sleeves are too short. I have the receipt here, and I have not worn it outside. Could you tell me whether I need to take it to another desk?
return-item.21 | Please bring the receipt with you. You can show it on your phone if you do not have a paper copy. The service desk can check your order and explain how the money will be paid back.
during-outage.19 | I was on my way home and could not stop right away. I stopped at the next petrol station and tried again. The second call worked, so we were able to finish talking there.
during-outage.21 | I could still hear my colleague, but the picture did not move. I waited a minute and then closed the app. When I joined the meeting again, both the sound and the picture were clear.
packing.19 | The back of the car is already full. We can put the coats and shoes together in one bag. That should make it easier to carry everything from the car to the room when we arrive.
packing.21 | Put them in your small bag so you can reach them easily. We are leaving early, and the shops near the station may still be closed. I will check that the tickets are on my phone.
delays-luggage.18 | The departure board will show the new time when it is ready. Please stay in this part of the terminal. You can buy food nearby, but make sure you can still hear the announcements.
delays-luggage.21 | Boarding will begin in a few minutes. Please have your documents ready and wait until your group is called. If you need help getting to the plane, speak to a member of staff by the doors.
technical-help.19 | Before you try, close the page you used earlier. Open a new page and enter your usual email address. If the problem continues, send a short message to the help desk and say what you see.
technical-help.21 | A small window will ask if you want to continue. Choose yes and wait for the app to finish. Do not close it during the update. Once it is ready, you can open your files again.
video-calls.18 | I could hear the question, but I was using the wrong button. Let me answer it now. I can show the group a picture after that if it helps explain what I mean.
video-calls.21 | We will take a quick picture of the whole group before the session starts. There will be time to ask questions at the end. You can also type a question in the chat at any time.
health-advice.18 | It may help to have a quiet evening at home. Write down how you feel during the day. If you are worried about anything before your next visit, call the clinic and ask to speak to a nurse.
health-advice.21 | Call your manager if you need someone to cover your evening shift. You can check how you feel in the morning before making any plans. The clinic can give you a note if you need one.
word-use.14 | You will meet your group by the front gate afterwards. Bring a bottle of water and something warm to wear. If you have a question, ask the guide before the group leaves.
word-use.15 | She needed it to reach a high shelf at home. There was a little room near her front door, so she left it there until it was time to carry it back.
word-choice.16 | The tables by the window are free all afternoon. If you want to sit outside, ask at the door first. We will bring the menu to you when you are ready to order.
word-choice.17 | You can buy your ticket at the main entrance. Keep it with you when you leave, because staff may ask to see it when you come back another day.
phrasal-morning.15 | We both live near the station, so it is easy to share a lift in the morning. On Friday we will leave a little earlier because there is work on the road.
phrasal-morning.16 | On his way to the bus stop, he called his friend to say he might be late. He had time to buy a sandwich when he reached the station.
everyday-words.14 | The shop is open until six every day this week. If you need to speak to someone about another repair, you can call the number on your ticket.
everyday-words.17 | Please keep your notes from the last class. We will use them when we look at the new topic. Let the teacher know if you need another copy.
everyday-expressions.14 | It looks easy to find on the map. I have not been to this part of town before, so I will keep the map open on my phone until I get there.
everyday-expressions.16 | There are signs in the hall to help you. If you are meeting a friend, it is best to wait outside. Please leave enough room for people to pass.
everyday-phrasal.14 | If more people arrive than we expect, let the guide know. The guide can explain the route before the group sets off. It takes about twenty minutes to walk around.
everyday-phrasal.16 | This time he used a different piece of wood. When it was ready, his friend helped him carry it upstairs. They decided to paint it the following day.
health-visit.14 | The desk is just inside the main door. If you cannot make it that morning, call our office when you get this message and we will look for another time.
health-visit.16 | Have your reference number ready when you call. It is at the top of the letter we gave you. You can speak to the nurse if you have any questions.
service-desk.14 | Include the date of your order and your contact number. We will send you a message when we receive it. If something is missing, we will ask you for it.
service-desk.16 | If you are calling from outside the building, dial the main number first. You will hear a short message. Then you can enter the extension and wait for someone to answer.
forms-and-changes.15 | Use a black pen so we can read the form clearly. Make sure you give us your current address. Hand the completed form to the person at reception before you go.
forms-and-changes.16 | I have found the book you asked about, and I can keep it at the desk for you. If you come in tomorrow, bring your library card with you.
travel-changes.15 | Please allow extra time to walk from the platform to the bus stop. Staff will be near the doors to point the way. You can use your train ticket on the bus.
travel-changes.17 | Keep the ticket until the end of your journey. There may be a ticket check before you leave the station. Ask a member of staff if you are unsure which train to take.
'''
