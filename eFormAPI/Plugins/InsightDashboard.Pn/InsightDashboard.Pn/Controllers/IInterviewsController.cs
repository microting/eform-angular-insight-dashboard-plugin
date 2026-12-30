// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace InsightDashboard.Pn.Controllers;

using System.IO;
using System.Text;
using System.Threading.Tasks;
using Infrastructure.Models.Export;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microting.eFormApi.BasePn.Infrastructure.Models.API;
using Services.InterviewsService;

[Authorize]
public class InterviewsController : Controller
{
    private readonly IInterviewsService _interviewsService;

    public InterviewsController(IInterviewsService interviewsService)
    {
        _interviewsService = interviewsService;
    }

    /// <summary>
    /// Download interviews export excel
    /// </summary>
    /// <param name="requestModel"></param>
    /// <returns code="200">Return excel blob</returns>
    /// <returns code="400">Error message</returns>
    [HttpGet]
    [Route("api/insight-dashboard-pn/dashboard-items/export-interviews")]
    [ProducesResponseType(typeof(string), 400)]
    public async Task GenerateReportFile(DashboardItemExportRequestModel requestModel)
    {
        OperationDataResult<FileStreamModel> result = await _interviewsService.GenerateFile(requestModel);
        const int bufferSize = 4086;
        byte[] buffer = new byte[bufferSize];
        Response.OnStarting(async () =>
        {
            try
            {
                if (!result.Success)
                {
                    Response.ContentLength = result.Message.Length;
                    Response.ContentType = "text/plain";
                    Response.StatusCode = 400;
                    byte[] bytes = Encoding.UTF8.GetBytes(result.Message);
                    await Response.Body.WriteAsync(bytes, 0, result.Message.Length);
                    await Response.Body.FlushAsync();
                }
                else
                {
                    using (FileStream excelStream = result.Model.FileStream)
                    {
                        int bytesRead;
                        Response.ContentLength = excelStream.Length;
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        while ((bytesRead = excelStream.Read(buffer, 0, buffer.Length)) > 0 &&
                               !HttpContext.RequestAborted.IsCancellationRequested)
                        {
                            await Response.Body.WriteAsync(buffer, 0, bytesRead);
                            await Response.Body.FlushAsync();
                        }
                    }

                }
            }
            finally
            {
                if (!string.IsNullOrEmpty(result?.Model?.FilePath)
                    && System.IO.File.Exists(result.Model.FilePath))
                {
                    System.IO.File.Delete(result.Model.FilePath);
                }
            }
        });
    }
}