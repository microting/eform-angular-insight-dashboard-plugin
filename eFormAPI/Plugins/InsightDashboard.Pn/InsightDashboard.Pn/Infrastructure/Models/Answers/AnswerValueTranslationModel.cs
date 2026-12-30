// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Infrastructure.Models.Answers;

public class AnswerValueTranslationModel
{
    public int LanguageId { get; set; }
    public string Value { set; get; }
    public string LanguageName { get; set; }
    public string Question { get; set; }
}