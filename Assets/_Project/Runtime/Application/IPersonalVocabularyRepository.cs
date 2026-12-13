using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public interface IPersonalVocabularyRepository
	{
		bool WritesBlocked { get; }
		Awaitable<PersonalVocabulary> LoadAsync();
		Awaitable SaveAsync(PersonalVocabulary snapshot);
	}
}