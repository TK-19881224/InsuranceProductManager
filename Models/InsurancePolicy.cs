using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InsuranceProductManager.Models
{
    /// <summary>
    /// 保険契約モデル
    /// </summary>
    public class InsurancePolicy
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PolicyId { get; set; }      // 契約ID

        [ForeignKey("Customer")]
        public int CustomerId { get; set; }    // 契約者ID
        public Customer Customer { get; set; } = null!;

        public string? PlanName { get; set; }      // 商品名
        public decimal Premium { get; set; }       // 保険料（月額）
        public decimal CoverageAmount { get; set; } // 保険金額
        public DateTime StartDate { get; set; }    // 契約開始日
        public DateTime EndDate { get; set; }      // 契約終了日
        public bool IsActive { get; set; }         // 契約有効フラグ

        /// <summary>
        /// 満期かどうかを判定
        /// </summary>
        public bool IsExpired() => DateTime.Now > EndDate;
    }
}