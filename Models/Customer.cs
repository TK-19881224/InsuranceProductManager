using System;
using System.ComponentModel.DataAnnotations;

namespace InsuranceProductManager.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "名前は必須です。")]
        public string Name { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "有効なメールアドレスを入力してください。")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "生年月日は必須です。")]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        public int GetAge()
        {
            var today = DateTime.Today;
            int age = today.Year - BirthDate.Year;
            if (BirthDate.Date > today.AddYears(-age)) age--;
            return age;
        }
    }
}