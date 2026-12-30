// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Controllers;

using System.Threading.Tasks;
using Infrastructure.Models.Surveys;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microting.eFormApi.BasePn.Infrastructure.Models.API;
using Services.SurveysService;

[Authorize]
public class SurveysController : Controller
{
    private readonly ISurveysService _surveysService;

    public SurveysController(ISurveysService surveysService)
    {
        _surveysService = surveysService;
    }

    [HttpPost]
    [Route("api/insight-dashboard-pn/survey-configs")]
    public async Task<OperationDataResult<SurveyConfigsListModel>> GetSettings(
        [FromBody] SurveyConfigsRequestModel requestModel)
    {
        return await _surveysService.Get(requestModel);
    }

    [HttpPost]
    [Route("api/insight-dashboard-pn/survey-configs/create")]
    public async Task<OperationResult> Create([FromBody] SurveyConfigCreateModel createModel)
    {
        return await _surveysService.Create(createModel);
    }

    [HttpPost]
    [Route("api/insight-dashboard-pn/survey-configs/status")]
    public async Task<OperationResult> ChangeStatus([FromBody] SurveyConfigUpdateStatusModel configUpdateStatusModel)
    {
        return await _surveysService.ChangeStatus(configUpdateStatusModel);
    }

    [HttpPost]
    [Route("api/insight-dashboard-pn/survey-configs/update")]
    public async Task<OperationResult> Update([FromBody] SurveyConfigUpdateModel updateModel)
    {
        return await _surveysService.Update(updateModel);
    }

    [HttpPost]
    [Route("api/insight-dashboard-pn/survey-configs/delete")]
    public async Task<OperationResult> Delete(int id)
    {
        return await _surveysService.Delete(id);
    }
}