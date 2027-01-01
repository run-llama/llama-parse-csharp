using System;
using System.Threading;
using System.Threading.Tasks;
using LlamaCloud.Core;
using LlamaCloud.Models.Organizations.Users;

namespace LlamaCloud.Services.Organizations;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IUserServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IUserService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Set every role a member holds in the organization, replacing the ones they hold
    /// now.
    ///
    /// <para>The changes apply together or not at all. Returns the member's grants
    /// afterwards. Needs the `admin` role on the organization: other members get 404,
    /// as if it didn't exist, and a project-scoped API key gets 403.</para>
    /// </summary>
    Task<MemberAccess> SetAccess(
        UserSetAccessParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="SetAccess(UserSetAccessParams, CancellationToken)"/>
    Task<MemberAccess> SetAccess(
        string userID,
        UserSetAccessParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IUserService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IUserServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IUserServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>put /api/v2/organizations/{organization_id}/users/{user_id}/access</c>, but is otherwise the
    /// same as <see cref="IUserService.SetAccess(UserSetAccessParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<MemberAccess>> SetAccess(
        UserSetAccessParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="SetAccess(UserSetAccessParams, CancellationToken)"/>
    Task<HttpResponse<MemberAccess>> SetAccess(
        string userID,
        UserSetAccessParams parameters,
        CancellationToken cancellationToken = default
    );
}
