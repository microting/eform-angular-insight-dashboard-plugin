// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Services.SurveysService;

using System.Threading.Tasks;
using Infrastructure.Models.Surveys;
using Microting.eFormApi.BasePn.Infrastructure.Models.API;

public interface ISurveysService
{
    Task<OperationDataResult<SurveyConfigsListModel>> Get(SurveyConfigsRequestModel requestModel);
    Task<OperationResult> Create(SurveyConfigCreateModel createModel);
    Task<OperationResult> Update(SurveyConfigUpdateModel updateModel);
    Task<OperationResult> ChangeStatus(SurveyConfigUpdateStatusModel configUpdateStatusModel);
    Task<OperationResult> Delete(int id);
}