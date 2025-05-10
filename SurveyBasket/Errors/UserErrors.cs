
namespace SurveyBasket.Errors
{
    public static class UserErrors
    {
        public static readonly Error InvalidCredentials
            = new("User.InvalidCredentials", "Invalid email/password", StatusCodes.Status401Unauthorized);

        public static readonly Error DisabledUser
            = new("User.Disabled", "User is Disabled, Contact with your administrator.", StatusCodes.Status401Unauthorized);

        public static readonly Error UserNotFound
            = new("User.NotFound", "User with this id was not found.", StatusCodes.Status401Unauthorized);

        public static readonly Error LockedOut
           = new("User.LockedOut", "User is LockedOut, Contact with your administrator.", StatusCodes.Status401Unauthorized);

        public static readonly Error DuplicatedEmail
            = new("User.DuplicatedEmail", "Another user with the same email is already exist.", StatusCodes.Status409Conflict);

        public static readonly Error EmailNotConfirmed
            = new("User.EmailNotConfirmed", "Email Not Confirmed", StatusCodes.Status401Unauthorized);

        public static readonly Error InvalidCode
           = new("User.InvalidCode", "Invalid Code", StatusCodes.Status401Unauthorized);

        public static readonly Error DuplicatedConfirmation
          = new("User.DuplicatedConfirmation", "Email is already confirmed", StatusCodes.Status400BadRequest);

        public static readonly Error InvalidJwtToken =
       new("User.InvalidJwtToken", "Invalid Jwt token", StatusCodes.Status401Unauthorized);

        public static readonly Error InvalidRefreshToken =
            new("User.InvalidRefreshToken", "Invalid refresh token", StatusCodes.Status401Unauthorized);

        public static readonly Error InvalidRoles
            = new("User.InvalidRoles", "Invalid Roles!", StatusCodes.Status400BadRequest);
    }
}
