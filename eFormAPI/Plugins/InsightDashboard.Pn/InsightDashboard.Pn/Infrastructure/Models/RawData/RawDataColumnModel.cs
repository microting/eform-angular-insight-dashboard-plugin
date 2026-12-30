// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Infrastructure.Models.RawData;

public class RawDataColumnModel
{
    public string Field { get; set; }
    public string Header { get; set; }
    public string Kind { get; set; }
    public bool DefaultHidden { get; set; }
    public bool Sortable { get; set; }
    public int? QuestionId { get; set; }
    public int? OptionId { get; set; }
}
