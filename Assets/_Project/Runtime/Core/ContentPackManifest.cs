using System;
using System.Collections.Generic;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class ContentPackManifest
	{
		public const int CurrentSchemaVersion = 2;

		public int schemaVersion;
		public string packId;
		public int packVersion;
		public string locale;
		public string unitsResource;
		public string skillsResource;
		public string[] variantResources = Array.Empty<string>();
		public string missionsResource;
		public string storiesResource;
		public string audioResource;
		public string skillMappingResource;
		public string vocabularyResource;

		public void Validate()
		{
			if (schemaVersion != CurrentSchemaVersion)
				throw new ArgumentException("Content pack " + (packId ?? "<missing>") +
					" has unsupported manifest schema version " + schemaVersion + ".");

			if (!HasStablePackId(packId) || packVersion < 1 || string.IsNullOrWhiteSpace(locale) || locale != locale.Trim())
				throw new ArgumentException("Invalid metadata for content pack " + (packId ?? "<missing>") + ".");

			ValidateResource(unitsResource);
			ValidateResource(skillsResource);
			ValidateResource(missionsResource);
			ValidateResource(storiesResource);
			ValidateResource(audioResource);
			ValidateResource(skillMappingResource);
			ValidateResource(vocabularyResource);
			if (variantResources == null || variantResources.Length == 0)
				throw new ArgumentException("Content pack " + packId + " has no variant resources.");

			var uniqueResources = new HashSet<string>(StringComparer.Ordinal);
			foreach (string resource in variantResources)
			{
				ValidateResource(resource);
				if (!uniqueResources.Add(resource))
					throw new ArgumentException("Content pack " + packId + " has duplicate variant resource " + resource + ".");
			}

			if (!uniqueResources.Contains(unitsResource) || !uniqueResources.Contains(missionsResource))
				throw new ArgumentException("Content pack " + packId +
					" must list the unit and mission resources that contain authored variants.");
			if (uniqueResources.Contains(storiesResource) || storiesResource == unitsResource ||
				storiesResource == skillsResource || storiesResource == missionsResource || storiesResource == audioResource ||
				storiesResource == skillMappingResource || storiesResource == vocabularyResource)
				throw new ArgumentException("Content pack " + packId + " has a duplicate or variant story resource.");
		}

		private void ValidateResource(string resource)
		{
			if (string.IsNullOrWhiteSpace(resource) || resource != resource.Trim() ||
				resource.StartsWith("/", StringComparison.Ordinal) || resource.Contains('\\') || resource.Contains(':'))
				throw new ArgumentException("Invalid resource path " + (resource ?? "<missing>") +
					" in content pack " + (packId ?? "<missing>") + ".");

			string[] segments = resource.Split('/');
			foreach (string segment in segments)
				if (string.IsNullOrWhiteSpace(segment) || segment == "." || segment == "..")
					throw new ArgumentException("Invalid resource path " + resource + " in content pack " + packId + ".");
		}

		private static bool HasStablePackId(string id)
		{
			if (string.IsNullOrEmpty(id) || !IsLowercaseLetterOrDigit(id[0]) ||
				!IsLowercaseLetterOrDigit(id[id.Length - 1]))
				return false;

			foreach (char character in id)
				if (!IsLowercaseLetterOrDigit(character) && character != '.' && character != '_' && character != '-')
					return false;

			return true;
		}

		private static bool IsLowercaseLetterOrDigit(char character) =>
			character is >= 'a' and <= 'z' or >= '0' and <= '9';
	}
}