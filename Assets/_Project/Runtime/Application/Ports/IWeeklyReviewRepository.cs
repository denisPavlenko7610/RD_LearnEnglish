using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public interface IWeeklyReviewRepository
	{
		bool WritesBlocked { get; }
		Awaitable<WeeklyReviewDocument> LoadAsync();
		Awaitable SaveAsync(WeeklyReviewDocument snapshot);
	}
}