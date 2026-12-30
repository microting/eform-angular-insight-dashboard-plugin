// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.


namespace InsightDashboard.Pn.Controllers;

using System.Threading.Tasks;
using Infrastructure.Models.Answers;
using Services.AnswersService;
using Microting.eFormApi.BasePn.Infrastructure.Models.API;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

[Authorize]
public class AnswersController : Controller
{
    private readonly IAnswersService _answersService;

    public AnswersController(IAnswersService dashboardService)
    {
        _answersService = dashboardService;
    }
    [HttpGet]
    [Route("api/insight-dashboard-pn/answers/{microtingUid}")]
    public async Task<OperationDataResult<AnswerViewModel>> GetAnswersByMicrotingUid(int microtingUid)
    {
        return await _answersService.GetAnswerByMicrotingUid(microtingUid);
    }

    [HttpDelete]
    [Route("api/insight-dashboard-pn/answers/{microtingUid}")]
    public async Task<OperationResult> DeleteAnswersByMicrotingUid(int microtingUid)
    {
        return await _answersService.DeleteAnswerByMicrotingUid(microtingUid);
    }
}