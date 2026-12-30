// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Infrastructure.Models.Dashboards;

public class DashboardPreviewInfoModel
{
    public int DashboardId { get; set; }
    public int? LocationId { get; set; }
    public int? TagId { get; set; }

    public DashboardEditAnswerDates AnswerDates { get; set; }
        = new DashboardEditAnswerDates();
}