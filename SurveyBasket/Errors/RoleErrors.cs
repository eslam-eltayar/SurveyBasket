namespace SurveyBasket.Errors
{
    public static class RoleErrors
    {
        public static readonly Error RoleNotFound
            = new("Role.NotFound", "No Role was found with given Id!", StatusCodes.Status404NotFound);

        public static readonly Error DuplicatedRole
            = new("Role.Duplicated", "Role is already existed!", StatusCodes.Status409Conflict);

        public static readonly Error InvalidPermissions
            = new("Role.InvalidPermissions", "Invalid permissions!", StatusCodes.Status400BadRequest);
    }
}
