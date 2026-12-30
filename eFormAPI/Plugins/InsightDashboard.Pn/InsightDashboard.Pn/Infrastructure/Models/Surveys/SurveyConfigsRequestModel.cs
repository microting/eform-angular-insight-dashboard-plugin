// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Infrastructure.Models.Surveys;

using Microting.eFormApi.BasePn.Infrastructure.Interfaces;

public class SurveyConfigsRequestModel: ICommonSort, ICommonPagination
{
    public string SearchString { get; set; }
    public int Offset { get; set; }
    public int PageSize { get; set; }
    public string Sort { get; set; }
    public bool IsSortDsc { get; set; }
}