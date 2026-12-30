// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace InsightDashboard.Pn.Services.InterviewsExcelService;

using System.Collections.Generic;
using Infrastructure.Models.Export;

public interface IInterviewsExcelService
{
    bool WriteInterviewsExportToExcelFile(List<InterviewsExportModel> excelModel, string destFile);

    /// <summary>
    /// Path for a new export file. The writer supplies its own header row, so
    /// there is no template to copy - the previous copy was truncated by
    /// SpreadsheetDocument.Create before anything was written to it anyway.
    /// </summary>
    string CreateFilePath();
}