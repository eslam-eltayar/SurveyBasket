namespace SurveyBasket.Abstractions.Consts;

public static class DefaultRoles
{
    public partial class Admin
    {
        public const string Name = nameof(Admin);
        public const string Id = "10549386-AA4F-4C97-95D6-0AE94B16B858";
        public const string ConcurrencyStamp = "746366C3-6C39-47C3-A0AF-23A21EE9BC34";
    }
    public partial class Member
    {
        public const string Name = nameof(Member);
        public const string Id = "211DB992-BA16-4A64-8EFB-3662AE91665";
        public const string ConcurrencyStamp = "DEBA2623-F963-4F2A-9E45-410A3DD66978";
    }
}
