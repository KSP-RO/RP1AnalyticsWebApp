using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Limits = RP1AnalyticsWebApp.Constants.CareerLimits;

namespace RP1AnalyticsWebApp.Models
{
    public class CareerLogDto
    {
        [MaxLength(100)]
        public string JsonVer { get; set; }
        [MaxLength(100)]
        public string RP1Ver { get; set; }
        [MaxLength(200)]
        public string Scenario { get; set; }
        [MaxLength(Limits.MaxPeriods)]
        public List<CareerLogPeriodDto> Periods { get; set; }
        [MaxLength(Limits.MaxContractEvents)]
        public List<ContractEventDto> ContractEvents { get; set; }
        [MaxLength(Limits.MaxFacilityConstructions)]
        public List<FacilityConstructionDto> FacilityConstructions { get; set; }
        [MaxLength(Limits.MaxLCs)]
        public List<LCDto> LCs { get; set; }
        [MaxLength(Limits.MaxLPConstructions)]
        public List<LPConstructionDto> LPConstructions { get; set; }
        [MaxLength(Limits.MaxFacilityEvents)]
        public List<FacilityConstructionEventDto> FacilityEvents { get; set; }
        [MaxLength(Limits.MaxTechEvents)]
        public List<TechResearchEventDto> TechEvents { get; set; }
        [MaxLength(Limits.MaxLaunchEvents)]
        public List<LaunchEventDto> LaunchEvents { get; set; }
        [MaxLength(Limits.MaxFailureEvents)]
        public List<FailureEventDto> FailureEvents { get; set; }
        [MaxLength(Limits.MaxPrograms)]
        public List<ProgramDto> Programs { get; set; }
        [MaxLength(Limits.MaxLeaderEvents)]
        public List<LeaderEventDto> LeaderEvents { get; set; }

        public void TrimEmptyPeriod()
        {
            if (Periods == null || Periods.Count == 0) return;
            int idx = Periods.Count - 1;
            var p = Periods[idx];
            if (p.NumEngineers == 0 && p.NumResearchers == 0)    // Probably not the best check if the player can fire all their personnel
            {
                Periods.RemoveAt(idx);
            }
        }
    }
}
