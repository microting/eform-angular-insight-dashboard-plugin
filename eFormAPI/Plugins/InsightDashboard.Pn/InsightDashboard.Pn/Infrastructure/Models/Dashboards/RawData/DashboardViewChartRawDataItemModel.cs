// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace InsightDashboard.Pn.Infrastructure.Models.Dashboards.RawData;

using System.Collections.Generic;

/// <summary>
/// Table (Location)
/// </summary>
public class DashboardViewChartRawDataItemModel
{
    public string RawValueName { get; set; } // Location / Year name


    public List<DashboardViewChartRawDataValuesModel> RawDataValues { get; set; }
        = new List<DashboardViewChartRawDataValuesModel>();
}