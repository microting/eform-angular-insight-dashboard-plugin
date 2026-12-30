// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Infrastructure.Models.Surveys;

using System.Collections.Generic;

public class SurveyConfigsListModel
{
    public int Total { get; set; }
    public List<SurveyConfigModel> Entities { get; set; }

    public SurveyConfigsListModel()
    {
        Entities = new List<SurveyConfigModel>();
    }
}