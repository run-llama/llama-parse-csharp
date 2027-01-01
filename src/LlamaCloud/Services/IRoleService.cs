using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LlamaCloud.Core;
using LlamaCloud.Models.Roles;

namespace LlamaCloud.Services;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IRoleService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IRoleServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IRoleService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// List the roles a grant can hold on an organization or a project, and what each
    /// allows.
    /// </summary>
    Task<List<RoleDefinition>> List(
        RoleListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IRoleService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IRoleServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IRoleServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /api/v2/roles</c>, but is otherwise the
    /// same as <see cref="IRoleService.List(RoleListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<List<RoleDefinition>>> List(
        RoleListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
