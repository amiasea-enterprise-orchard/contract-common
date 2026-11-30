using Microsoft.AspNetCore.Routing;

namespace Amiasea.Tannin.Contract.Common.Endpoints;

public interface IEndpointModule
{
    void MapEndpoints(IEndpointRouteBuilder endpoints);
}