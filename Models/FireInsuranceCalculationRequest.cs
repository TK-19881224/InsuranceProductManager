namespace InsuranceProductManager.Models
{
    public class FireInsuranceCalculationRequest
    {
        public string? StructureType { get; set; }
        public string? Prefecture { get; set; }
        public int BuildingAge { get; set; }
        public decimal BuildingCoverage { get; set; } // 万円単位
        public decimal HouseholdCoverage { get; set; }
        public bool IncludeEarthquake { get; set; }
        public bool IncludeFlood { get; set; }
        public int Years { get; set; }
        public decimal Deductible { get; set; }
    }
}