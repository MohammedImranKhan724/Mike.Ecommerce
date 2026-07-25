namespace Identity.Infrastructure.Models.Enums;

public enum ApplicationUserAuditType
{
    Login,
    FailedLogin,
    Logout,
    ChangePassword,
    FailedChangePassword,
    ResetPassword,
    FailedResetPassword
}
