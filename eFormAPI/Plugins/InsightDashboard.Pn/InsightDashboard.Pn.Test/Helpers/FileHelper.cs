// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Test.Helpers;

using System;
using System.IO;
using System.Reflection;

public static class FileHelper
{
    public static string ReadFileFromResources(string fileName)
    {
        var resourceString = $"InsightDashboard.Pn.Test.Data.{fileName}.json";
        var assembly = Assembly.GetExecutingAssembly();
        var resourceStream = assembly.GetManifestResourceStream(resourceString);
        string text;
        using (var reader = new StreamReader(resourceStream ?? throw new InvalidOperationException($"{nameof(resourceStream)} is null")))
        {
            text = reader.ReadToEnd();
        }

        return text;
    }
}