// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Services.RawDataExcelService;

using System;
using System.Collections.Generic;
using Infrastructure.Models.RawData;

/// <summary>
/// Writes rows to a sheet as they arrive, so the caller never has to hold the
/// whole export in memory.
/// </summary>
public interface IRawDataExcelWriter : IDisposable
{
    void WriteRow(Dictionary<string, object> row);

    /// <summary>Closes the sheet and finalises the workbook. Must be called on success.</summary>
    void Complete();
}

public interface IRawDataExcelService
{
    string CreateFilePath();

    /// <summary>
    /// Opens a workbook and writes the header row. The caller streams data rows
    /// into the returned writer and calls Complete when done.
    /// </summary>
    IRawDataExcelWriter CreateWriter(string destFile, IReadOnlyList<RawDataColumnModel> columns);
}
