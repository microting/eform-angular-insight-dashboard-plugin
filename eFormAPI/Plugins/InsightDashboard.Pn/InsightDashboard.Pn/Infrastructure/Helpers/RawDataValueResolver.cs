// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Infrastructure.Helpers;

using System;
using System.Collections.Generic;
using Models.RawData;

/// <summary>
/// Turns one AnswerValue into the text a raw-data cell shows.
///
/// The option's own translated name is only meaningful for choice questions.
/// The SDK auto-generates options whose translation IS the type keyword -
/// "smiley1".."smiley6", "number", "text", "next", "na" (see
/// Question.GenerateSmileyOptions / GenerateSpecialQuestionTypes). Preferring the
/// option name for every type would therefore render "text" instead of the typed
/// answer, and "smiley1" instead of "Meget glad".
///
/// Core.SaveAnswer only overwrites AnswerValue.Value with the option name for
/// buttons/list/multi; for every other type Value holds the real answer.
/// </summary>
public static class RawDataValueResolver
{
    /// <summary>Shown when a question was not answered.</summary>
    public const string NotAnswered = "—";

    /// <summary>Name of the synthetic option the SDK creates for a skipped question.</summary>
    public const string NaOptionName = "na";

    public static bool IsSkipped(string optionName) =>
        string.Equals(optionName, NaOptionName, StringComparison.OrdinalIgnoreCase);

    public static string ResolveSingleValue(
        RawDataQuestionMeta meta, int optionId, string value, string optionName)
    {
        switch (meta.Kind)
        {
            case RawDataColumnKinds.Smiley:
            {
                // Label from the weight ladder, matching what the chart plots
                // (ChartDataHelpers.cs:60-68), not from the "smileyN" translation.
                var weightValue = meta.WeightValueByOptionId.GetValueOrDefault(optionId);
                var label = RawDataColumnBuilder.SmileyFallbackLabel(weightValue);

                return string.IsNullOrEmpty(label)
                    ? weightValue.ToString()
                    : $"{label} ({weightValue})";
            }

            case RawDataColumnKinds.Single:
                // buttons / list - the option translation is the real answer text.
                return !string.IsNullOrEmpty(optionName) ? optionName : value;

            case RawDataColumnKinds.Number:
            case RawDataColumnKinds.Text:
                // Free input lives in Value; an empty Value means the question was skipped.
                return string.IsNullOrEmpty(value) ? NotAnswered : value;

            default:
                // picture / info_text carry no answer, only a synthetic "next" option.
                return string.Empty;
        }
    }
}
