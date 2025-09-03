namespace InsuranceProductManager.Models
{
    public class AutoInsuranceCalculationRequest
    {
        public string? VehicleClass { get; set; }
        public string? AgeGroup { get; set; } // "全年齢", "21歳以上", "26歳以上"
        public string? Gender { get; set; }   // "男性" or "女性"
        public int Grade { get; set; }       // 等級（1～20）
        public int AnnualMileage { get; set; } // 年間走行距離（km）
        public bool IncludeVehicleDamage { get; set; }
        public bool IncludePersonalInjury { get; set; }
        public bool IncludeLawyerService { get; set; }
        public int Years { get; set; }
    }
}