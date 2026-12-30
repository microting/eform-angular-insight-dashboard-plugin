// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Services.Common.InsightDashboardLocalizationService;

using Microsoft.Extensions.Localization;
using Microting.eFormApi.BasePn.Localization.Abstractions;
using Pn;

public class InsightDashboardLocalizationService : IInsightDashboardLocalizationService
{
    private readonly IStringLocalizer _localizer;

    // ReSharper disable once SuggestBaseTypeForParameter
    public InsightDashboardLocalizationService(IEformLocalizerFactory factory)
    {
        _localizer = factory.Create(typeof(EformInsightDashboardPlugin));
    }

    public string GetString(string key)
    {
        var str = _localizer[key];
        return str.Value;
    }

    public string GetString(string format, params object[] args)
    {
        var message = _localizer[format];

        return message?.Value == null ? null : string.Format(message.Value, args);
    }
}