// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Services.DictionaryService;

using System.Collections.Generic;
using System.Threading.Tasks;
using Infrastructure.Models;
using Infrastructure.Models.Dashboards;
using Microting.eFormApi.BasePn.Infrastructure.Models.API;
using Microting.eFormApi.BasePn.Infrastructure.Models.Common;

public interface IDictionaryService
{
    Task<OperationDataResult<List<CommonDictionaryModel>>> GetSurveys();
    Task<OperationDataResult<List<CommonDictionaryModel>>> GetTags();
    Task<OperationDataResult<List<QuestionDictionaryModel>>> GetQuestions(int surveyId);
    Task<OperationDataResult<List<CommonDictionaryModel>>> GetFilterAnswers(
        DashboardItemAnswerRequestModel requestModel);
    Task<OperationDataResult<List<CommonDictionaryModel>>> GetLocationsBySurveyId(int surveyId);
}