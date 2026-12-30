// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Infrastructure.Models.Surveys;

using System.Collections.Generic;

public class SurveyConfigUpdateModel
{
    public int Id { get; set; }
    public int SurveyId { get; set; }

    public List<int> LocationsIds { get; set; }
        = new List<int>();
}