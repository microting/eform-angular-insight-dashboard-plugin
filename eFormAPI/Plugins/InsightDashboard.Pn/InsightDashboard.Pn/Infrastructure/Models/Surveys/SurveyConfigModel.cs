// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Infrastructure.Models.Surveys;

using System.Collections.Generic;
using Microting.eFormApi.BasePn.Infrastructure.Models.Common;

public class SurveyConfigModel
{
    public int Id { get; set; }
    public string SurveyName { get; set; }
    public int SurveyId { get; set; }
    public bool IsActive { get; set; }

    public List<CommonDictionaryModel> Locations { get; set; }
        = new List<CommonDictionaryModel>();
}