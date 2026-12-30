// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Infrastructure.Models.RawData;

using System.Collections.Generic;

public class RawDataQuestionMeta
{
    public int QuestionId { get; set; }
    public bool IsSmiley { get; set; }
    public bool IsMulti { get; set; }

    /// <summary>Raw SDK question type, e.g. "text", "number", "list".</summary>
    public string QuestionType { get; set; }

    /// <summary>One of RawDataColumnKinds; decides how a cell value is resolved.</summary>
    public string Kind { get; set; }

    /// <summary>Row-dictionary key for a single-value question. Null when IsMulti.</summary>
    public string Field { get; set; }

    /// <summary>Row-dictionary key per option. Populated only when IsMulti.</summary>
    public Dictionary<int, string> OptionFieldByOptionId { get; set; } = new();

    public Dictionary<int, string> OptionNameByOptionId { get; set; } = new();

    public Dictionary<int, int> WeightValueByOptionId { get; set; } = new();

    /// <summary>All field keys for this question, used to pre-fill "not answered".</summary>
    public List<string> OptionFields { get; set; } = new();
}

public class RawDataSchema
{
    public List<RawDataColumnModel> Columns { get; set; } = new();
    public List<RawDataQuestionMeta> Questions { get; set; } = new();
}
