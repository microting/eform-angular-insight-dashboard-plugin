// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microting.EntityFrameworkCore.MySql.Infrastructure;

namespace InsightDashboard.Pn.Test.Base;

using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microting.eForm.Infrastructure;

public class MicrotingDbContextFactory : IDesignTimeDbContextFactory<MicrotingDbContext>
{
    public MicrotingDbContext CreateDbContext(string[] args)
    {
        var defaultCs = "Server = localhost; port = 3306; Database = insight-pn; user = root; password=secretpassword; Convert Zero Datetime = true;";
        var optionsBuilder = new DbContextOptionsBuilder<MicrotingDbContext>();
        optionsBuilder.UseMySql(args.Any() ? args[0] : defaultCs, new MariaDbServerVersion(
            new Version(10, 4, 0)), mySqlOptionsAction: builder =>
        {
            builder.EnableRetryOnFailure();
        });
        //optionsBuilder.UseLazyLoadingProxies(true);

        return new MicrotingDbContext(optionsBuilder.Options);
    }
}