namespace SurveyBasket.Contracts.Users;

public record UpdateUserRequest(
    string FirstName,
    string LastName,
    string Email,
    bool IsDisabled,
    IList<string> Roles
);