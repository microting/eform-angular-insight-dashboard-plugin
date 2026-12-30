// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Infrastructure.Models.Dashboards;

public class DashboardViewChartDataSingleModel
{
    public string Name { get; set; }
    public decimal? Value { get; set; }
    public int DataCount { get; set; }
    public int AnswersDataCount { get; set; }
    public int OptionIndex { get; set; }
}