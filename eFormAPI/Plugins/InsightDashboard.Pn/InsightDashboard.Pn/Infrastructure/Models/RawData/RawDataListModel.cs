// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Infrastructure.Models.RawData;

using System.Collections.Generic;

public class RawDataListModel
{
    public int Total { get; set; }
    public List<RawDataColumnModel> Columns { get; set; } = new();
    public List<Dictionary<string, object>> Rows { get; set; } = new();
}
