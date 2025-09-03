public class FireInsuranceRate
{
    public string? StructureType { get; set; }  // 木造・鉄筋など
    public string? Region { get; set; }         // 地域区分
    public decimal BaseRate { get; set; }      // 基本料率（％）
    public decimal AgeFactor { get; set; }     // 年齢係数
    public decimal CoverageFactor { get; set; } // 保険金額係数
}