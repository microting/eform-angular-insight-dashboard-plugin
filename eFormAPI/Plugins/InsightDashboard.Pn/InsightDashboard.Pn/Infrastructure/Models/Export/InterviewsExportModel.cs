// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace InsightDashboard.Pn.Infrastructure.Models.Export;

using System;

public class InterviewsExportModel
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Question { get; set; }
    public string FilterQuestion { get; set; }
    public string FilterAnswer { get; set; }
    public string Tag { get; set; }
    public string Comments { get; set; }
}