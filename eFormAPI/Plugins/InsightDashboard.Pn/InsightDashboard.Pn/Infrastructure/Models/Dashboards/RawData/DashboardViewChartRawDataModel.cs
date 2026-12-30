// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Infrastructure.Models.Dashboards.RawData;

using System.Collections.Generic;

public class DashboardViewChartRawDataModel
{
    public List<string> RawHeaders { get; set; } // Table headers
        = new List<string>();

    public List<DashboardViewChartRawDataItemModel> RawDataItems { get; set; }
        = new List<DashboardViewChartRawDataItemModel>();
}