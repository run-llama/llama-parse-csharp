using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using LlamaCloud.Core;
using LlamaCloud.Models.Roles;

namespace LlamaCloud.Services;

/// <inheritdoc/>
public sealed class RoleService : IRoleService
{
    readonly Lazy<IRoleServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IRoleServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly ILlamaCloudClient _client;

    /// <inheritdoc/>
    public IRoleService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new RoleService(this._client.WithOptions(modifier));
    }

    public RoleService(ILlamaCloudClient client)
    {
        _client = client;

        _withRawResponse = new(() => new RoleServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<List<RoleDefinition>> List(
        RoleListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.List(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }
}

/// <inheritdoc/>
public sealed class RoleServiceWithRawResponse : IRoleServiceWithRawResponse
{
    readonly ILlamaCloudClientWithRawResponse _client;

    /// <inheritdoc/>
    public IRoleServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new RoleServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public RoleServiceWithRawResponse(ILlamaCloudClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<List<RoleDefinition>>> List(
        RoleListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<RoleListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var roleDefinitions = await response
                    .Deserialize<List<RoleDefinition>>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    foreach (var item in roleDefinitions)
                    {
                        item.Validate();
                    }
                }
                return roleDefinitions;
            }
        );
    }
}
