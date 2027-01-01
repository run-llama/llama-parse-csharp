using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using LlamaCloud.Models.Organizations.Grants;

namespace LlamaCloud.Services.Organizations;

/// <inheritdoc/>
public sealed class GrantService : IGrantService
{
    readonly Lazy<IGrantServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IGrantServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly ILlamaCloudClient _client;

    /// <inheritdoc/>
    public IGrantService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new GrantService(this._client.WithOptions(modifier));
    }

    public GrantService(ILlamaCloudClient client)
    {
        _client = client;

        _withRawResponse = new(() => new GrantServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<Grant> Create(
        GrantCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Create(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<Grant> Create(
        string organizationID,
        GrantCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Create(parameters with { OrganizationID = organizationID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Grant> Update(
        GrantUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Update(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<Grant> Update(
        string grantID,
        GrantUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(parameters with { GrantID = grantID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<GrantListPage> List(
        GrantListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.List(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<GrantListPage> List(
        string organizationID,
        GrantListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { OrganizationID = organizationID }, cancellationToken);
    }

    /// <inheritdoc/>
    public Task Delete(GrantDeleteParams parameters, CancellationToken cancellationToken = default)
    {
        return this.WithRawResponse.Delete(parameters, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task Delete(
        string grantID,
        GrantDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        await this.Delete(parameters with { GrantID = grantID }, cancellationToken)
            .ConfigureAwait(false);
    }
}

/// <inheritdoc/>
public sealed class GrantServiceWithRawResponse : IGrantServiceWithRawResponse
{
    readonly ILlamaCloudClientWithRawResponse _client;

    /// <inheritdoc/>
    public IGrantServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new GrantServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public GrantServiceWithRawResponse(ILlamaCloudClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<Grant>> Create(
        GrantCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.OrganizationID == null)
        {
            throw new LlamaCloudInvalidDataException("'parameters.OrganizationID' cannot be null");
        }

        HttpRequest<GrantCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var grant = await response.Deserialize<Grant>(token).ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    grant.Validate();
                }
                return grant;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<Grant>> Create(
        string organizationID,
        GrantCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Create(parameters with { OrganizationID = organizationID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<Grant>> Update(
        GrantUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.GrantID == null)
        {
            throw new LlamaCloudInvalidDataException("'parameters.GrantID' cannot be null");
        }

        HttpRequest<GrantUpdateParams> request = new()
        {
            Method = HttpMethod.Put,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var grant = await response.Deserialize<Grant>(token).ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    grant.Validate();
                }
                return grant;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<Grant>> Update(
        string grantID,
        GrantUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(parameters with { GrantID = grantID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<GrantListPage>> List(
        GrantListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.OrganizationID == null)
        {
            throw new LlamaCloudInvalidDataException("'parameters.OrganizationID' cannot be null");
        }

        HttpRequest<GrantListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var page = await response
                    .Deserialize<GrantListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new GrantListPage(this, parameters, page);
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<GrantListPage>> List(
        string organizationID,
        GrantListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { OrganizationID = organizationID }, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<HttpResponse> Delete(
        GrantDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.GrantID == null)
        {
            throw new LlamaCloudInvalidDataException("'parameters.GrantID' cannot be null");
        }

        HttpRequest<GrantDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
        };
        return this._client.Execute(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<HttpResponse> Delete(
        string grantID,
        GrantDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Delete(parameters with { GrantID = grantID }, cancellationToken);
    }
}
