// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Test.Helpers;

using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microting.eForm.Infrastructure;
using Microting.eForm.Infrastructure.Data.Entities;

public static class DatabaseHelper
{
    public static async Task AddTotalTag(MicrotingDbContext dbContext)
    {
        if (!await dbContext.Tags.AnyAsync(
                x => x.Name == "Total"
                     && x.Id == 1))
        {
            var tag = new Tag()
            {
                Name = "Total",
            };

            await tag.Create(dbContext);
        }

        var locations = new List<SiteTag>()
        {
            new SiteTag()
            {
                SiteId = 1,
                TagId = 1,
            },
            new SiteTag()
            {
                SiteId = 2,
                TagId = 1,
            },
            new SiteTag()
            {
                SiteId = 3,
                TagId = 1,
            },
            new SiteTag()
            {
                SiteId = 4,
                TagId = 1,
            },
        };

        foreach (var siteTag in locations)
        {
            if (!await dbContext.SiteTags.AnyAsync(
                    x => x.SiteId == siteTag.SiteId
                         && x.TagId == siteTag.TagId))
            {
                await siteTag.Create(dbContext);
            }
        }
    }
}