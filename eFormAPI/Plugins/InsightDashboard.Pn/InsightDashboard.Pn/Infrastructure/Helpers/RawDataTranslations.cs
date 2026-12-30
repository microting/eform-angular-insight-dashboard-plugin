// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Infrastructure.Helpers;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microting.eForm.Infrastructure;
using Microting.eForm.Infrastructure.Constants;

/// <summary>
/// Question and option text lives only in QuestionTranslations / OptionTranslations,
/// keyed by LanguageId. Answer.LanguageId is NOT usable for this - Core.SaveAnswer
/// hardcodes it to the Danish row - so the raw data table resolves text by the
/// logged-in user's language, then the survey's deployed languages, then anything
/// non-removed.
/// </summary>
public static class RawDataTranslations
{
    public static async Task<List<int>> GetPreferredLanguageIdsAsync(
        MicrotingDbContext sdkContext,
        int questionSetId,
        int userLanguageId)
    {
        var surveyLanguageIds = await sdkContext.LanguageQuestionSets
            .AsNoTracking()
            .Where(x => x.WorkflowState != Constants.WorkflowStates.Removed)
            .Where(x => x.QuestionSetId == questionSetId)
            .Select(x => x.LanguageId)
            .ToListAsync();

        var preferred = new List<int> { userLanguageId };
        preferred.AddRange(surveyLanguageIds.Where(x => x != userLanguageId));
        return preferred;
    }

    public static string Pick(
        IReadOnlyList<(int LanguageId, string Name)> translations,
        IReadOnlyList<int> preferredLanguageIds)
    {
        foreach (var languageId in preferredLanguageIds)
        {
            var match = translations.FirstOrDefault(x => x.LanguageId == languageId);
            if (!string.IsNullOrEmpty(match.Name))
            {
                return match.Name;
            }
        }

        return translations
            .Select(x => x.Name)
            .FirstOrDefault(x => !string.IsNullOrEmpty(x));
    }
}
