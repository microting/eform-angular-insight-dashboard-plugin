// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace InsightDashboard.Pn.Infrastructure.Models.Dashboards.RawData;

/// <summary>
/// Chart Raw data Row
/// </summary>
public class DashboardViewChartRawDataValuesModel
{
    public string ValueName { get; set; } // 25 50 75 100 (Glad Meget Glad) ????????
    public decimal[] Percents { get; set; }
    public decimal[] Amounts { get; set; }
}