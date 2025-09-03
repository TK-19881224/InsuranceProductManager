namespace InsuranceProductManager.Models
{
    public class AutoInsuranceRate
    {
        public string? VehicleClass { get; set; }   // 車種クラス
        public string? AgeGroup { get; set; }       // 年齢区分
        public decimal BaseRate { get; set; }      // 基本料率（％）
        public decimal GenderFactorMale { get; set; }
        public decimal GenderFactorFemale { get; set; }
    }
}