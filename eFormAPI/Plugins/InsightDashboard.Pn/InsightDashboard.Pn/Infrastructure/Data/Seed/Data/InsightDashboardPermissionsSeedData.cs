// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Infrastructure.Data.Seed.Data;

using Microting.eFormApi.BasePn.Infrastructure.Database.Entities;
using Microting.InsightDashboardBase.Infrastructure.Consts;

public static class InsightDashboardPermissionsSeedData
{
    public static PluginPermission[] Data => new []
    {
        new PluginPermission()
        {
            PermissionName = "Access Insight Dashboard Plugin",
            ClaimName = InsightDashboardClaims.AccessInsightDashboardPlugin,
        },
    };
}