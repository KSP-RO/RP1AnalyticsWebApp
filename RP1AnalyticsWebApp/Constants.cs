using System;

namespace RP1AnalyticsWebApp
{
    public static class Constants
    {
        public static readonly DateTime CareerEpoch = new DateTime(1951, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        public static class Roles
        {
            public const string Admin = "Admin";
            public const string Member = "Member";
        }

        public static class RateLimitPolicies
        {
            public const string Api = "Api";
            public const string FullDataset = "FullDataset";
            public const string Upload = "Upload";
        }

        /// <summary>
        /// Upper bounds on career data. All careers are held in memory, so these keep the total size of the collection bounded.
        /// </summary>
        public static class CareerLimits
        {
            public const int MaxCareersPerUser = 25;
            public const int MaxUploadBytes = 10 * 1024 * 1024;

            public const int MaxPeriods = 2000;
            public const int MaxContractEvents = 10000;
            public const int MaxFacilityConstructions = 500;
            public const int MaxFacilityEvents = 10000;
            public const int MaxLCs = 500;
            public const int MaxLPConstructions = 500;
            public const int MaxTechEvents = 1000;
            public const int MaxLaunchEvents = 5000;
            public const int MaxFailureEvents = 10000;
            public const int MaxPrograms = 100;
            public const int MaxLeaderEvents = 1000;
        }
    }
}
