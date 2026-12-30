// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.


using System;

namespace InsightDashboard.Pn.Infrastructure.Models.Answers;

using System.Collections.Generic;
public class AnswerViewModel
{
    public int Id { get; set; }
    public int MicrotingUid { get; set; }
    /// <summary>
    /// The unit's Microting UID, or null when the answer has no unit. Answer.UnitId
    /// is nullable, and such answers used to be dropped entirely by an inner join
    /// rather than shown with the unit blank.
    /// </summary>
    public int? UnitId { get; set; }
    public DateTime FinishedAt { get; set; }
    public int AnswerDuration { get; set; }
    public string SiteName { get; set; }
    public List<AnswerValuesViewModel> AnswerValues { get; set; }
        = new List<AnswerValuesViewModel>();
}