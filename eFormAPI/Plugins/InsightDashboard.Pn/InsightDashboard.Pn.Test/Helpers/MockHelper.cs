// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Test.Helpers;

using Microting.eFormApi.BasePn.Localization;
using Services.Common.InsightDashboardLocalizationService;

public static class MockHelper
{
    public static IInsightDashboardLocalizationService GetLocalizationService()
    {
        var localizationServiceMock = new InsightDashboardLocalizationService(new JsonStringLocalizerFactory());

        return localizationServiceMock;
    }
}