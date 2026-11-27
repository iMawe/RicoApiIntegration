using Rico.ApiIntegration.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rico.ApiIntegration.Services;

public interface IAvihubClient
{
    Task<ApiResponse<Equipment>> GetEquipmentsAsync(
        CancellationToken cancellationToken = default);
}