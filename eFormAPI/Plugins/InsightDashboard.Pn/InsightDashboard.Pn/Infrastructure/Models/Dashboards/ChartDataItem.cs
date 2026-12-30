// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace InsightDashboard.Pn.Infrastructure.Models.Dashboards;

using System;

public class ChartDataItem
{
    public int AnswerId { get; set; }
    public string Name { get; set; }
    public DateTime Finished { get; set; }
    public string LocationTagName { get; set; }
    public int LocationTagId { get; set; }
    public bool IsTag { get; set; }
    public int Weight { get; set; }
    public int OptionIndex { get; set; }
}