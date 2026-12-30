// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace InsightDashboard.Pn.Infrastructure.Consts;

using InsightDashboard.Pn.Infrastructure.Enum.Excel;

public class ExcelConsts
{
    public static class Interviews
    {
        public const int HeaderRow = 1;
        public const int StartRow = 2;
        public const int StartCol = 1;

        /// <summary>
        /// Derived from the enum rather than written out. Hardcoded as 6 against a
        /// seven member enum, it silently dropped the Comments column - the column
        /// an interviews export exists for.
        /// </summary>
        public static readonly int ColCount = System.Enum.GetValues<InterviewsExport>().Length;
    }
}