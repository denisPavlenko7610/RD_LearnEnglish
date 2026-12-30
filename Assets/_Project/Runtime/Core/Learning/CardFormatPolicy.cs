using System;
using System.Linq;

namespace LearnEnglish.Core
{
	public enum CardFormat
	{
		Choice,
		Text,
		Blocks,
		Pairs,
		Typing,
		Mistake,
		Order,
		Gaps
	}

	public static class CardFormatPolicy
	{
		public static bool NeedsScaffolding(ExerciseProgress progress) =>
			progress == null || progress.successes == 0 || progress.failed;

		public static bool NeedsScaffolding(SkillProgress progress) =>
			progress == null || progress.independentCount == 0;

		public static bool UsesChoices(Exercise exercise, string skillMode, bool needsScaffolding) =>
			exercise.options is { Length: > 0 } && (string.IsNullOrEmpty(skillMode)
				? needsScaffolding || exercise.IsDialogue
				: skillMode == ExerciseMode.Recognition);

		public static bool UsesAssembly(Exercise exercise, string skillMode, bool needsScaffolding) =>
			exercise.HasTokens && (string.IsNullOrEmpty(skillMode) ? needsScaffolding : skillMode == ExerciseMode.Assembly);

		public static bool UsesPairs(Exercise exercise, string skillMode, bool needsScaffolding) =>
			exercise.HasPairs && (string.IsNullOrEmpty(skillMode) ? needsScaffolding : skillMode == ExerciseMode.Matching);

		public static bool UsesMistake(Exercise exercise, string skillMode, bool needsScaffolding) =>
			exercise.HasFaulty && string.IsNullOrEmpty(skillMode) && needsScaffolding;

		public static bool UsesOrder(Exercise exercise, string skillMode, bool needsScaffolding) =>
			exercise.arrange && string.IsNullOrEmpty(skillMode) && needsScaffolding;

		public static bool UsesGaps(Exercise exercise, string skillMode, bool needsScaffolding) =>
			exercise.HasGaps && string.IsNullOrEmpty(skillMode) && needsScaffolding;

		public static bool StartsWithTyping(Unit unit, Exercise exercise, Profile profile)
		{
			var progress = profile?.items?.FirstOrDefault(item => item.id == exercise.id);
			return AnswerInputPolicy.StartsWithTyping(
				unit.level,
				exercise.openResponse,
				progress?.successes ?? 0,
				progress?.failed == true,
				unit.exercises.All(other => profile?.items?.Any(item => item.id == other?.id) == true)
			);
		}

		public static bool StartsWithTyping(SkillProgress progress)
		{
			var last = progress?.history?.LastOrDefault(attempt =>
				attempt.result is AttemptOutcome.Correct or AttemptOutcome.Incorrect);
			return last != null && last.result == AttemptOutcome.Correct && !last.assisted;
		}

		public static CardFormat Resolve(SessionStep step, Curriculum curriculum, Profile profile, SkillProfile skillProfile)
		{
			if (step == null)
				throw new ArgumentNullException(nameof(step));
			if (curriculum == null)
				throw new ArgumentNullException(nameof(curriculum));

			var unit = curriculum.UnitById(step.unitId);
			var exercise = unit?.exercises?.FirstOrDefault(item => item?.id == step.exerciseId) ??
				throw new ArgumentException("Session step is not in the curriculum.", nameof(step));
			var skillProgress = step.isSkillStep
				? skillProfile?.skills?.FirstOrDefault(progress => progress.skillId == step.skillId)
				: null;
			string skillMode = step.isSkillStep ? step.mode : null;
			bool needsScaffolding = step.isSkillStep
				? NeedsScaffolding(skillProgress)
				: NeedsScaffolding(profile?.items?.FirstOrDefault(item => item.id == exercise.id));
			if (UsesGaps(exercise, skillMode, needsScaffolding))
				return CardFormat.Gaps;
			if (exercise.HasTranscript)
				return CardFormat.Text;
			if (UsesOrder(exercise, skillMode, needsScaffolding))
				return CardFormat.Order;
			if (exercise.IsDialogue)
				return CardFormat.Text;
			if (UsesChoices(exercise, skillMode, needsScaffolding))
				return CardFormat.Choice;
			if (UsesPairs(exercise, skillMode, needsScaffolding))
				return CardFormat.Pairs;
			if (UsesMistake(exercise, skillMode, needsScaffolding))
				return CardFormat.Mistake;
			if (UsesAssembly(exercise, skillMode, needsScaffolding))
				return CardFormat.Blocks;

			bool startsWithTyping = step.isSkillStep
				? StartsWithTyping(skillProgress)
				: StartsWithTyping(unit, exercise, profile);
			return startsWithTyping || !AnswerBlocks.IsAvailable(curriculum, unit, exercise)
				? CardFormat.Typing
				: CardFormat.Blocks;
		}
	}
}
