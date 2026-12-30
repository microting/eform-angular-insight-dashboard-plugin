// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace InsightDashboard.Pn.Services.RawDataService;

using System.Threading.Tasks;
using Infrastructure.Models.RawData;
using Microting.eFormApi.BasePn.Infrastructure.Models.API;

public interface IRawDataService
{
    Task<OperationDataResult<RawDataListModel>> GetRawData(RawDataRequestModel requestModel);

    /// <summary>
    /// Writes the full, unpaged result to an xlsx file and returns its path. The
    /// caller streams the file to the client and deletes it afterwards.
    /// </summary>
    Task<OperationDataResult<string>> ExportToFile(int dashboardId, int dashboardItemId);
}
