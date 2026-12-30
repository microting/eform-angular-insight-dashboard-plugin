// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Services.Common.InsightDashboardPnSettingsService;

using System.Threading.Tasks;
using Microting.eFormApi.BasePn.Infrastructure.Models.API;
using Microting.InsightDashboardBase.Infrastructure.Models;

public interface IInsightDashboardPnSettingsService
{
    Task<OperationDataResult<InsightDashboardBaseSettings>> GetSettings();
    Task<OperationResult> UpdateSettings(InsightDashboardBaseSettings baseSettings);
}