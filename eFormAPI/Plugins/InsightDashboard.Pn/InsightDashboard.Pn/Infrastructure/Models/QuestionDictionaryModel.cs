// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Infrastructure.Models;

public class QuestionDictionaryModel
{
    public int? Id { get; set; }

    public string Name { get; set; }

    public string Type { get; set; }

    public string WorkflowState { get; set; }
}