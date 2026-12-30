// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Infrastructure.Models.Dashboards;

using System;

public class DashboardItemTextQuestionDataModel
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string LocationName { get; set; }
    public string Commentary { get; set; }
}