// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace InsightDashboard.Pn.Infrastructure.Models.Dashboards;

using System;

public class DashboardEditAnswerDates
{
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public bool Today { get; set; }
}