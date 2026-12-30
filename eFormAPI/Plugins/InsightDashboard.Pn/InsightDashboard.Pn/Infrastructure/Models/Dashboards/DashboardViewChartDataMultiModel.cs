// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Infrastructure.Models.Dashboards;

using System.Collections.Generic;

public class DashboardViewChartDataMultiModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int AnswersCount { get; set; }
    public bool IsTag { get; set; }

    public List<DashboardViewChartDataSingleModel> Series { get; set; }
        = new List<DashboardViewChartDataSingleModel>();
}