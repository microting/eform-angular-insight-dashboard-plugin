// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;

namespace InsightDashboard.Pn.Infrastructure.Models.Answers;

using System.Collections.Generic;
public class AnswerValuesViewModel
{
    public int Id { get; set; }
    public string Value { get; set; }
    public string Question { get; set; }
    public List<AnswerValueTranslationModel> Translations { get; set; }
        = new List<AnswerValueTranslationModel>();
}