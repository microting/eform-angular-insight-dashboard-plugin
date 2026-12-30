// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Infrastructure.Models.Dashboards;

using System.Collections.Generic;

public class DashboardViewModel
{
    public int Id { get; set; }
    public string DashboardName { get; set; }
    public string SurveyName { get; set; }
    public int SurveyId { get; set; }
    public string LocationName { get; set; }
    public int? LocationId { get; set; }
    public string TagName { get; set; }
    public int? TagId { get; set; }

    public DashboardEditAnswerDates AnswerDates { get; set; }
        = new DashboardEditAnswerDates();

    public List<DashboardItemViewModel> Items { get; set; }
        = new List<DashboardItemViewModel>();
}