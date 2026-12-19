using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using LlamaCloud.Models.Organizations.Users;

namespace LlamaCloud.Services.Organizations;

/// <inheritdoc/>
public sealed class UserService : IUserService
{
    readonly Lazy<IUserServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IUserServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly ILlamaCloudClient _client;

    /// <inheritdoc/>
    public IUserService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new UserService(this._client.WithOptions(modifier));
    }

    public UserService(ILlamaCloudClient client)
    {
        _client = client;

        _withRawResponse = new(() => new UserServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<MemberAccess> SetAccess(
        UserSetAccessParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.SetAccess(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<MemberAccess> SetAccess(
        string userID,
        UserSetAccessParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.SetAccess(parameters with { UserID = userID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class UserServiceWithRawResponse : IUserServiceWithRawResponse
{
    readonly ILlamaCloudClientWithRawResponse _client;

    /// <inheritdoc/>
    public IUserServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new UserServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public UserServiceWithRawResponse(ILlamaCloudClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<MemberAccess>> SetAccess(
        UserSetAccessParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.UserID == null)
        {
            throw new LlamaCloudInvalidDataException("'parameters.UserID' cannot be null");
        }

        HttpRequest<UserSetAccessParams> request = new()
        {
            Method = HttpMethod.Put,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var memberAccess = await response
                    .Deserialize<MemberAccess>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    memberAccess.Validate();
                }
                return memberAccess;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<MemberAccess>> SetAccess(
        string userID,
        UserSetAccessParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.SetAccess(parameters with { UserID = userID }, cancellationToken);
    }
}
