using System;
using System.Threading;
using System.Threading.Tasks;
using LlamaCloud.Core;
using LlamaCloud.Models.Organizations.Grants;

namespace LlamaCloud.Services.Organizations;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IGrantService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IGrantServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IGrantService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Grant a member a role on the organization or one of its projects.
    ///
    /// <para>Returns 409 when the member already holds a role at that scope; change
    /// that grant instead. Needs the `admin` role on the organization: other members
    /// get 404, as if it didn't exist, and a project-scoped API key gets 403.</para>
    /// </summary>
    Task<Grant> Create(GrantCreateParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Create(GrantCreateParams, CancellationToken)"/>
    Task<Grant> Create(
        string organizationID,
        GrantCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Change the role a grant holds.
    ///
    /// <para>Needs the `admin` role on the organization: other members get 404, as if
    /// it didn't exist, and a project-scoped API key gets 403.</para>
    /// </summary>
    Task<Grant> Update(GrantUpdateParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Update(GrantUpdateParams, CancellationToken)"/>
    Task<Grant> Update(
        string grantID,
        GrantUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List the grants on an organization and its projects, newest first.
    ///
    /// <para>Anyone in the organization can list their own grants (`user_id` set to
    /// their ID, no `email`). Listing anyone else's needs a role on the organization.</para>
    /// </summary>
    Task<GrantListPage> List(
        GrantListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(GrantListParams, CancellationToken)"/>
    Task<GrantListPage> List(
        string organizationID,
        GrantListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete a grant.
    ///
    /// <para>Returns 409 when it is the member's last grant in the organization; remove
    /// the member instead. Needs the `admin` role on the organization: other members
    /// get 404, as if it didn't exist, and a project-scoped API key gets 403.</para>
    /// </summary>
    Task Delete(GrantDeleteParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Delete(GrantDeleteParams, CancellationToken)"/>
    Task Delete(
        string grantID,
        GrantDeleteParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IGrantService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IGrantServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IGrantServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /api/v2/organizations/{organization_id}/grants</c>, but is otherwise the
    /// same as <see cref="IGrantService.Create(GrantCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Grant>> Create(
        GrantCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Create(GrantCreateParams, CancellationToken)"/>
    Task<HttpResponse<Grant>> Create(
        string organizationID,
        GrantCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>put /api/v2/organizations/{organization_id}/grants/{grant_id}</c>, but is otherwise the
    /// same as <see cref="IGrantService.Update(GrantUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Grant>> Update(
        GrantUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(GrantUpdateParams, CancellationToken)"/>
    Task<HttpResponse<Grant>> Update(
        string grantID,
        GrantUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /api/v2/organizations/{organization_id}/grants</c>, but is otherwise the
    /// same as <see cref="IGrantService.List(GrantListParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<GrantListPage>> List(
        GrantListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(GrantListParams, CancellationToken)"/>
    Task<HttpResponse<GrantListPage>> List(
        string organizationID,
        GrantListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /api/v2/organizations/{organization_id}/grants/{grant_id}</c>, but is otherwise the
    /// same as <see cref="IGrantService.Delete(GrantDeleteParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> Delete(
        GrantDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(GrantDeleteParams, CancellationToken)"/>
    Task<HttpResponse> Delete(
        string grantID,
        GrantDeleteParams parameters,
        CancellationToken cancellationToken = default
    );
}
