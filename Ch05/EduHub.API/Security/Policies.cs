using EduHub.Domain.Entities;
using Microsoft.AspNetCore.Authorization;

namespace EduHub.API.Security;

/// <summary>Tên các Authorization Policy và cách định nghĩa chúng.</summary>
public static class Policies
{
    public const string AdminOnly = "AdminOnly";
    public const string CanIssueQr = "CanIssueQr";

    public static void Configure(AuthorizationOptions options)
    {
        // 3.4: chỉ Admin
        options.AddPolicy(AdminOnly, p => p.RequireRole(Roles.Admin));

        // 3.5: Admin, HOẶC có claim permission = qr.issue
        options.AddPolicy(CanIssueQr, p => p.RequireAssertion(ctx =>
            ctx.User.IsInRole(Roles.Admin) ||
            ctx.User.HasClaim(AppClaims.Permission, AppClaims.QrIssue)));
    }
}