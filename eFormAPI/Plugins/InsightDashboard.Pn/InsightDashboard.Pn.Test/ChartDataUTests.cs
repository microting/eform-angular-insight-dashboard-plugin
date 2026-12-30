// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Test;

using System;
using System.Globalization;
using System.Threading.Tasks;
using Base;
using Helpers;
using Infrastructure.Helpers;
using NUnit.Framework;

[TestFixture]
public class ChartDataUTests : DbTestFixture
{
    /// <summary>
    /// Raw chart data calculate correct.
    /// </summary>
    [Test]
    public async Task ChartData_Calculate_Correct()
    {
        // Settings
        CultureInfo.CurrentCulture = new CultureInfo("da");

        // Add total tag
        await DatabaseHelper.AddTotalTag(DbContext);

        // Arrange
        var localizationService = MockHelper.GetLocalizationService();
        var dashboardViews = DashboardHelpers.GetChartDataDashBoards();

        foreach (var (key, value) in dashboardViews)
        {
            Console.WriteLine($"Check template: {value}");

            // Act
            foreach (var itemViewModel in key.Items)
            {
                var newItemViewModel = DashboardHelpers.CopyDashboardItem(itemViewModel);
                var dashboardItem = DashboardHelpers.GetDashboardItemFromModel(itemViewModel);

                await ChartDataHelpers.CalculateDashboardItem(
                    newItemViewModel,
                    DbContext,
                    dashboardItem,
                    localizationService,
                    key.LocationId,
                    key.TagId,
                    key.SurveyId,
                    key.AnswerDates);

                DashboardHelpers.CheckData(itemViewModel, newItemViewModel, key, value);
            }
        }
    }
}