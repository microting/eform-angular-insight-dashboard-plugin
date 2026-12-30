// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace InsightDashboard.Pn.Services.InterviewsService;

using System.Threading.Tasks;
using Infrastructure.Models.Export;
using Microting.eFormApi.BasePn.Infrastructure.Models.API;

public interface IInterviewsService
{
    Task<OperationDataResult<FileStreamModel>> GenerateFile(
        DashboardItemExportRequestModel requestModel);
}