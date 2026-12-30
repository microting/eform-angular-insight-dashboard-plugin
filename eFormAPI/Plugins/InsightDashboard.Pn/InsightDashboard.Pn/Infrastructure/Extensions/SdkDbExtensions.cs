// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace InsightDashboard.Pn.Infrastructure.Extensions;

using Microting.eForm.Infrastructure.Data.Entities;

public static class SdkDbExtensions
{
    public static string GetQuestionType(this Question questions)
    {
        var isSmiley = questions.IsSmiley();

        if (isSmiley)
        {
            return "smiley";
        }

        return questions.QuestionType;
    }
}