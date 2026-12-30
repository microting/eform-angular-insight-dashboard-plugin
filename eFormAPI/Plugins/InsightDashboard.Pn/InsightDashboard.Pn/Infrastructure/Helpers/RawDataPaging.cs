// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Infrastructure.Helpers;

using System;
using System.Linq;
using Microting.eForm.Infrastructure.Data.Entities;

/// <summary>
/// Keyset ("seek") paging over answers, ordered newest first.
///
/// The export cannot use Skip/Take. Its answer query filters on an IN subquery -
/// for compared items a Union over AnswerValues - so every OFFSET batch would make
/// the database re-evaluate that subquery, re-sort the whole matching set and throw
/// away the rows it had already returned. That is quadratic in the number of rows,
/// which is worse than the memory problem batching set out to solve.
///
/// Seeking on (FinishedAt, Id) instead is linear and index-friendly. It also pins
/// the export to a consistent view: answers finished while the export runs sort
/// above the cursor and are simply never seen, whereas with OFFSET they would shift
/// every later window and duplicate rows across batch boundaries.
/// </summary>
public static class RawDataPaging
{
    /// <summary>
    /// Orders newest first. Id breaks ties so the order is total - without it,
    /// answers sharing a timestamp have no defined position and a cursor cannot
    /// resume reliably.
    /// </summary>
    public static IOrderedQueryable<Answer> OrderNewestFirst(IQueryable<Answer> answers) =>
        answers.OrderByDescending(x => x.FinishedAt).ThenByDescending(x => x.Id);

    /// <summary>
    /// Restricts to answers strictly after the cursor in that order. A null cursor
    /// means the first batch.
    /// </summary>
    public static IQueryable<Answer> AfterCursor(
        IQueryable<Answer> answers,
        DateTime? lastFinishedAt,
        int? lastId)
    {
        if (lastFinishedAt == null || lastId == null)
        {
            return OrderNewestFirst(answers);
        }

        return OrderNewestFirst(answers.Where(x =>
            x.FinishedAt < lastFinishedAt
            || (x.FinishedAt == lastFinishedAt && x.Id < lastId)));
    }
}
