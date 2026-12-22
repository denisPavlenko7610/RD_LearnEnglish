#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace LearnEnglish
{
	internal sealed class WindowsWordSpeech : IWordSpeech, IDisposable
	{
		private const int ReleaseSlot = 2;
		private const int NextTokenSlot = 3;
		private const int GetStringValueSlot = 6;
		private const int OpenKeySlot = 9;
		private const int SetCategoryIdSlot = 15;
		private const int EnumTokensSlot = 18;
		private const int SetVoiceSlot = 18;
		private const int SpeakSlot = 20;
		private const uint SpeakAsync = 1;
		private const uint PurgeBeforeSpeak = 2;
		private const uint SpeakPlainText = 16;
		private const int ApartmentAlreadyInitialized = unchecked((int)0x80010106);
		private const string VoiceCategory = @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Speech\Voices";
		private static readonly Guid VoiceClass = new("96749377-3391-11d2-9ee3-00c04f797396");
		private static readonly Guid VoiceInterface = new("6c44df74-72b9-4992-a1ec-ef996e0422d4");
		private static readonly Guid CategoryClass = new("a910187f-0c7a-45ac-92cc-59edafb77b53");
		private static readonly Guid CategoryInterface = new("2d3d3845-39af-4850-bbf9-40b49780011d");
		private bool _ownsApartment;
		private IntPtr _voice;
		private SpeakText _speak;

		public bool IsAvailable => _voice != IntPtr.Zero;

		public WindowsWordSpeech()
		{
			int result = CoInitializeEx(IntPtr.Zero, 2);
			if (result != ApartmentAlreadyInitialized)
				Marshal.ThrowExceptionForHR(result);
			_ownsApartment = result >= 0;

			try
			{
				if (TryInitializeVoice())
					return;
			}
			catch
			{
				Dispose();
				throw;
			}

			Dispose();
		}

		private bool TryInitializeVoice()
		{
			Marshal.ThrowExceptionForHR(CoCreateInstance(CategoryClass, IntPtr.Zero, 1, CategoryInterface, out var category));
			try
			{
				Marshal.ThrowExceptionForHR(Method<SetId>(category, SetCategoryIdSlot)(category, VoiceCategory, 0));
				Marshal.ThrowExceptionForHR(Method<EnumTokens>(category, EnumTokensSlot)(
					category, "Vendor=Microsoft", "Language=409", out var tokens));
				try
				{
					Marshal.ThrowExceptionForHR(CoCreateInstance(VoiceClass, IntPtr.Zero, 1, VoiceInterface, out _voice));
					var setVoice = Method<SetVoice>(_voice, SetVoiceSlot);
					var next = Method<NextToken>(tokens, NextTokenSlot);
					while (next(tokens, 1, out var token, IntPtr.Zero) == 0)
					{
						try
						{
							if (IsEnglishVoice(token) && setVoice(_voice, token) >= 0)
							{
								_speak = Method<SpeakText>(_voice, SpeakSlot);
								return true;
							}
						}
						finally
						{
							Release(token);
						}
					}

					return false;
				}
				finally
				{
					Release(tokens);
				}
			}
			finally
			{
				Release(category);
			}
		}

		private static bool IsEnglishVoice(IntPtr token)
		{
			if (Method<ReadValue>(token, OpenKeySlot)(token, "Attributes", out var attributes) < 0)
				return false;
			try
			{
				if (Method<ReadValue>(attributes, GetStringValueSlot)(attributes, "Language", out var language) < 0)
					return false;
				try
				{
					foreach (string id in Marshal.PtrToStringUni(language).Split(';'))
					{
						if (int.TryParse(id, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int locale)
							&& (locale & 0x3ff) == 9)
							return true;
					}
					return false;
				}
				finally
				{
					Marshal.FreeCoTaskMem(language);
				}
			}
			finally
			{
				Release(attributes);
			}
		}

		public bool TrySpeak(string term) =>
			IsAvailable && !string.IsNullOrWhiteSpace(term) &&
			_speak(_voice, term, SpeakAsync | PurgeBeforeSpeak | SpeakPlainText, IntPtr.Zero) >= 0;

		public void Stop()
		{
			_speak?.Invoke(_voice, null, SpeakAsync | PurgeBeforeSpeak, IntPtr.Zero);
		}

		public void Dispose()
		{
			Stop();
			Release(_voice);
			_voice = IntPtr.Zero;
			_speak = null;
			if (_ownsApartment)
			{
				CoUninitialize();
				_ownsApartment = false;
			}
		}

		private static T Method<T>(IntPtr instance, int slot) where T : Delegate =>
			Marshal.GetDelegateForFunctionPointer<T>(Marshal.ReadIntPtr(Marshal.ReadIntPtr(instance), slot * IntPtr.Size));

		private static void Release(IntPtr instance)
		{
			if (instance != IntPtr.Zero)
				Method<ReleaseObject>(instance, ReleaseSlot)(instance);
		}

		[DllImport("ole32.dll")]
		private static extern int CoInitializeEx(IntPtr reserved, uint apartment);
		[DllImport("ole32.dll")]
		private static extern void CoUninitialize();
		[DllImport("ole32.dll")]
		private static extern int CoCreateInstance(in Guid clsid, IntPtr outer, uint context, in Guid iid, out IntPtr instance);

		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		private delegate uint ReleaseObject(IntPtr instance);
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		private delegate int SetId(IntPtr instance, string id, int create);
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		private delegate int EnumTokens(IntPtr instance, string required, string preferred, out IntPtr tokens);
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		private delegate int NextToken(IntPtr instance, uint count, out IntPtr token, IntPtr fetched);
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		private delegate int ReadValue(IntPtr instance, string name, out IntPtr value);
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		private delegate int SetVoice(IntPtr instance, IntPtr token);
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		private delegate int SpeakText(IntPtr instance, string text, uint flags, IntPtr streamNumber);
	}
}
#endif
