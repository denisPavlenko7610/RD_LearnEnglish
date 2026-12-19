package com.rdragon.learnenglish.speech;

import android.content.Context;
import android.speech.tts.TextToSpeech;
import android.speech.tts.Voice;
import java.util.Locale;
import java.util.Set;

public final class OfflineWordSpeech
{
	private static final int INITIALIZING = 0;
	private static final int AVAILABLE = 1;
	private static final int UNAVAILABLE = -1;
	private final TextToSpeech engine;
	private volatile Integer initializationResult;
	private int availability = INITIALIZING;

	public OfflineWordSpeech(Context context)
	{
		engine = new TextToSpeech(context.getApplicationContext(), result -> initializationResult = result);
	}

	public int getAvailability()
	{
		if (availability != INITIALIZING || initializationResult == null)
			return availability;

		availability = UNAVAILABLE;
		if (initializationResult != TextToSpeech.SUCCESS)
			return availability;

		Set<Voice> voices = engine.getVoices();
		if (voices == null)
			return availability;

		if (selectVoice(voices, true) || selectVoice(voices, false))
			availability = AVAILABLE;
		return availability;
	}

	private boolean selectVoice(Set<Voice> voices, boolean useAmericanEnglish)
	{
		for (Voice voice : voices)
		{
			if (!Locale.ENGLISH.getLanguage().equals(voice.getLocale().getLanguage())
				|| Locale.US.equals(voice.getLocale()) != useAmericanEnglish
				|| voice.isNetworkConnectionRequired()
				|| (voice.getFeatures() != null
					&& voice.getFeatures().contains(TextToSpeech.Engine.KEY_FEATURE_NOT_INSTALLED)))
				continue;

			if (engine.setVoice(voice) == TextToSpeech.SUCCESS)
				return true;
		}

		return false;
	}

	public boolean speak(String text)
	{
		return availability == AVAILABLE &&
			engine.speak(text, TextToSpeech.QUEUE_FLUSH, null, "vocabulary") == TextToSpeech.SUCCESS;
	}

	public void stop()
	{
		engine.stop();
	}

	public void shutdown()
	{
		engine.stop();
		engine.shutdown();
	}
}
