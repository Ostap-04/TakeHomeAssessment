namespace ContactSystem.Client.Constants
{
    public static class ApiRoutes
    {
        private const string Base = "api/v1";

        public static class Offices
        {
            public const string GetAll = $"{Base}/offices";

            public static string GetContacts(Guid officeId) =>
                $"{Base}/offices/{officeId}/contacts";
        }
    }
}
