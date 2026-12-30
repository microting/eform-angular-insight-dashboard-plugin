// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Test.Base;

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using Microting.eForm.Infrastructure;
using NUnit.Framework;

[TestFixture]
public abstract class DbTestFixture
{
    protected MicrotingDbContext DbContext;
    private string _connectionString;
    private string _path;

    private void GetContext(string connectionStr)
    {
        var contextFactory = new MicrotingDbContextFactory();
        DbContext = contextFactory.CreateDbContext(new[] { connectionStr });

        DbContext.Database.Migrate();
        DbContext.Database.EnsureCreated();
    }

    [SetUp]
    public void Setup()
    {
        _connectionString = @"Server = localhost; port = 3306; Database = 420_SDK; user = root; password=secretpassword; Convert Zero Datetime = true;";

        GetContext(_connectionString);

        DbContext.Database.SetCommandTimeout(300);

        try
        {
            ClearDb();
        }
        catch
        {
            DbContext.Database.Migrate();
        }
        DoSetup();
    }

    [TearDown]
    public void TearDown()
    {
        ClearDb();

        ClearFile();

        DbContext.Dispose();
    }

    private void ClearDb()
    {
        var modelNames = new List<string>();

        bool firstRunNotDone = true;

        foreach (var modelName in modelNames)
        {
            try
            {
                if (firstRunNotDone)
                {
                    DbContext.Database.ExecuteSqlRaw(
                        $"SET FOREIGN_KEY_CHECKS = 0;TRUNCATE `insight-dashboard-base-tests`.`{modelName}`");
                }
            }
            catch (Exception ex)
            {
                if (ex.Message == "Unknown database 'insight-dashboard-base-tests'")
                {
                    firstRunNotDone = false;
                }
                else
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
    }

    private void ClearFile()
    {
        _path = System.Reflection.Assembly.GetExecutingAssembly().CodeBase;
        _path = Path.GetDirectoryName(_path)?.Replace(@"file:\", "");

        string picturePath = _path + @"\output\dataFolder\picture\Deleted";

        DirectoryInfo diPic = new DirectoryInfo(picturePath);

        try
        {
            foreach (FileInfo file in diPic.GetFiles())
            {
                file.Delete();
            }
        }
        catch
        {
            // ignored
        }
    }

    protected virtual void DoSetup() { }
}