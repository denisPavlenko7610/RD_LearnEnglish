using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

string stylesheet = File.ReadAllText("Assets/_Project/Runtime/UI/Everyday.uss");
string[] themes = { "midnight", "ocean", "forest", "ember", "daylight" };
string[] surfaces = { "--bg", "--surface", "--surface-2", "--surface-3" };
var failures = new List<string>();
var reportLines = new List<string>();

foreach (string theme in themes)
{
	Match themeMatch = Regex.Match(
		stylesheet,
		@"[^{}]*\.theme-card\.theme-" + theme + @"\s*\{(?<block>[^}]*)\}",
		RegexOptions.Singleline
	);
	if (!themeMatch.Success)
		throw new InvalidOperationException("Missing palette for " + theme + ".");
	string block = themeMatch.Groups["block"].Value;
	double minimum = double.MaxValue;
	string minimumPairing = string.Empty;
	Action<string, double[], double[], string> check = (role, foreground, background, pairing) =>
	{
		double ratio = GetContrastRatio(foreground, background);
		if (ratio < minimum)
		{
			minimum = ratio;
			minimumPairing = role + " on " + pairing;
		}
		if (ratio < 4.5)
			failures.Add(theme + " " + role + " on " + pairing + " = " + ratio.ToString("F2", CultureInfo.InvariantCulture));
	};

	foreach (string role in new[] { "--text", "--text-2", "--text-3", "--accent-text", "--ok", "--warn" })
	{
		double[] foreground = ReadHex(block, role);
		foreach (string surface in surfaces)
			check(role, foreground, ReadHex(block, surface), surface);

		string soft = role == "--accent-text" ? "--accent-soft"
			: role == "--ok" ? "--ok-soft"
			: role == "--warn" ? "--warn-soft"
			: null;
		if (soft == null)
			continue;

		foreach (string surface in surfaces)
		{
			double[] composite = Composite(ReadRgba(block, soft), ReadHex(block, surface));
			check(role, foreground, composite, soft + " over " + surface);
		}
	}

	foreach (string[] pairing in new[]
	{
		new[] { "--on-accent", "--accent" },
		new[] { "--on-accent", "--accent-hover" },
		new[] { "--on-cta", "--cta" },
		new[] { "--on-cta", "--cta-hover" },
		new[] { "--text", "--art-tint" }
	})
		check(pairing[0], ReadHex(block, pairing[0]), ReadHex(block, pairing[1]), pairing[1]);

	reportLines.Add(
		theme + " minimum=" + minimum.ToString("F2", CultureInfo.InvariantCulture) + ":1 at " + minimumPairing
	);
}

foreach (string failure in failures)
	reportLines.Add("FAIL " + failure);
reportLines.Add("Pairings below 4.5:1=" + failures.Count);
if (failures.Count > 0)
	throw new InvalidOperationException("Palette contrast audit failed.");
Debug.Log(string.Join(Environment.NewLine, reportLines));

double[] ReadHex(string block, string variableName)
{
	Match match = Regex.Match(block, Regex.Escape(variableName) + @"\s*:\s*(?<value>#[0-9A-Fa-f]{6})\s*;");
	if (!match.Success)
		throw new InvalidOperationException("Missing color variable " + variableName + ".");
	string value = match.Groups["value"].Value;
	return new[]
	{
		Convert.ToInt32(value.Substring(1, 2), 16) / 255.0,
		Convert.ToInt32(value.Substring(3, 2), 16) / 255.0,
		Convert.ToInt32(value.Substring(5, 2), 16) / 255.0,
		1.0
	};
}

double[] ReadRgba(string block, string variableName)
{
	Match match = Regex.Match(
		block,
		Regex.Escape(variableName) + @"\s*:\s*rgba\(\s*(?<red>\d+)\s*,\s*(?<green>\d+)\s*,\s*(?<blue>\d+)\s*,\s*(?<alpha>[\d.]+)\s*\)\s*;"
	);
	if (!match.Success)
		throw new InvalidOperationException("Missing RGBA variable " + variableName + ".");
	return new[]
	{
		int.Parse(match.Groups["red"].Value, CultureInfo.InvariantCulture) / 255.0,
		int.Parse(match.Groups["green"].Value, CultureInfo.InvariantCulture) / 255.0,
		int.Parse(match.Groups["blue"].Value, CultureInfo.InvariantCulture) / 255.0,
		double.Parse(match.Groups["alpha"].Value, CultureInfo.InvariantCulture)
	};
}

double[] Composite(double[] overlay, double[] background)
{
	double inverseAlpha = 1.0 - overlay[3];
	return new[]
	{
		overlay[0] * overlay[3] + background[0] * inverseAlpha,
		overlay[1] * overlay[3] + background[1] * inverseAlpha,
		overlay[2] * overlay[3] + background[2] * inverseAlpha,
		1.0
	};
}

double GetContrastRatio(double[] foreground, double[] background)
{
	double foregroundLuminance = GetRelativeLuminance(foreground);
	double backgroundLuminance = GetRelativeLuminance(background);
	double lighter = Math.Max(foregroundLuminance, backgroundLuminance);
	double darker = Math.Min(foregroundLuminance, backgroundLuminance);
	return (lighter + 0.05) / (darker + 0.05);
}

double GetRelativeLuminance(double[] color)
{
	return 0.2126 * Linearize(color[0]) + 0.7152 * Linearize(color[1]) + 0.0722 * Linearize(color[2]);
}

double Linearize(double channel)
{
	return channel <= 0.04045 ? channel / 12.92 : Math.Pow((channel + 0.055) / 1.055, 2.4);
}