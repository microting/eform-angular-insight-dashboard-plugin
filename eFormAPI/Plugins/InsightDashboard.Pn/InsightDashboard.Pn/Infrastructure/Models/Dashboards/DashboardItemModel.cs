// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Infrastructure.Models.Dashboards;

using System.Collections.Generic;
using Microting.InsightDashboardBase.Infrastructure.Enums;

public class DashboardItemModel
{
    public int? Id { get; set; }

    public int FirstQuestionId { get; set; }

    public string FirstQuestionType { get; set; }

    public bool IsFirstQuestionSmiley { get; set; }

    public int? FilterQuestionId { get; set; }

    public int? FilterAnswerId { get; set; }

    public DashboardPeriodUnits Period { get; set; }

    public DashboardChartTypes ChartType { get; set; }

    public bool CompareEnabled { get; set; }

    public bool CalculateAverage { get; set; }

    public bool CalculateByWeight { get; set; }
        
    public int Position { get; set; }

    public DashboardViewChartDataModel ChartData { get; set; }
        = new DashboardViewChartDataModel();

    public List<DashboardItemCompareModel> CompareLocationsTags { get; set; }
        = new List<DashboardItemCompareModel>();

    public List<DashboardItemIgnoredAnswerModel> IgnoredAnswerValues { get; set; }
        = new List<DashboardItemIgnoredAnswerModel>();
}