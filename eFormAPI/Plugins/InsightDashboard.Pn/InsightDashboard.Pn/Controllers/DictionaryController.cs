// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Controllers;

using System.Collections.Generic;
using System.Threading.Tasks;
using Infrastructure.Models;
using Infrastructure.Models.Dashboards;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microting.eFormApi.BasePn.Infrastructure.Models.API;
using Microting.eFormApi.BasePn.Infrastructure.Models.Common;
using Services.DictionaryService;

[Authorize]
public class DictionaryController : Controller
{
    private readonly IDictionaryService _dictionaryService;

    public DictionaryController(IDictionaryService dictionaryService)
    {
        _dictionaryService = dictionaryService;
    }

    [HttpGet]
    [Route("api/insight-dashboard-pn/dictionary/surveys")]
    public async Task<OperationDataResult<List<CommonDictionaryModel>>> GetSurveys()
    {
        return await _dictionaryService.GetSurveys();
    }

    [HttpGet]
    [Route("api/insight-dashboard-pn/dictionary/locations-tags")]
    public async Task<OperationDataResult<List<CommonDictionaryModel>>> GetTags()
    {
        return await _dictionaryService.GetTags();
    }

    [HttpGet]
    [Route("api/insight-dashboard-pn/dictionary/locations-by-survey/{id}")]
    public async Task<OperationDataResult<List<CommonDictionaryModel>>> GetLocationsBySurveyId(int id)
    {
        return await _dictionaryService.GetLocationsBySurveyId(id);
    }

    [HttpGet]
    [Route("api/insight-dashboard-pn/dictionary/questions/{surveyId}")]
    public async Task<OperationDataResult<List<QuestionDictionaryModel>>> GetQuestions(int surveyId)
    {
        return await _dictionaryService.GetQuestions(surveyId);
    }

    [HttpGet]
    [Route("api/insight-dashboard-pn/dictionary/filter-answers")]
    public async Task<OperationDataResult<List<CommonDictionaryModel>>> GetFilterAnswers(DashboardItemAnswerRequestModel requestModel)
    {
        return await _dictionaryService.GetFilterAnswers(requestModel);
    }
}