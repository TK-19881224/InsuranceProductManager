using InsuranceProductManager.Data;
using InsuranceProductManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace InsuranceApp.Controllers
{
    public class LifeInsuranceMvcController : Controller
    {
        private readonly AppDbContext _context;

        // コンストラクタは最初に記載
        public LifeInsuranceMvcController(AppDbContext context)
        {
            _context = context;
        }

        // --------------------
        // 顧客関連
        // --------------------

        // 顧客追加フォームを表示
        [HttpGet]
        public IActionResult AddCustomer()
        {
            return View();
        }

        // フォームから送信されたデータをDBに追加
        [HttpPost]
        public async Task<IActionResult> AddCustomer(Customer customer)
        {
            if (!ModelState.IsValid)
            {
                // デバッグ用
                foreach (var key in ModelState.Keys)
                {
                    var state = ModelState[key];
                    foreach (var error in state.Errors)
                    {
                        Console.WriteLine($"ModelState error: {key} = {error.ErrorMessage}");
                    }
                }
                return View(customer);
            }

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            // 登録後に一覧ページにリダイレクト
            return RedirectToAction(nameof(CustomerList));
        }

        // 顧客一覧を表示する画面
        public async Task<IActionResult> Customers()
        {
            var customers = await _context.Customers.ToListAsync();
            return View(customers);
        }

        // --------------------
        // 保険契約関連
        // --------------------

        [HttpGet]
        public IActionResult AddPolicy()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddPolicy(InsurancePolicy policy)
        {
            if (!ModelState.IsValid)
            {
                return View(policy);
            }

            policy.IsActive = true;
            _context.InsurancePolicies.Add(policy);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(ActivePolicies), new { customerId = policy.CustomerId });
        }

        // 特定顧客の契約一覧を表示する画面
        public async Task<IActionResult> ActivePolicies(int customerId)
        {
            var policies = await _context.InsurancePolicies
                .Where(p => p.CustomerId == customerId && p.IsActive)
                .ToListAsync();

            policies = policies.Where(p => !p.IsExpired()).ToList();

            ViewBag.CustomerId = customerId;
            return View(policies);
        }

        // 追加：顧客一覧表示
        [HttpGet]
        public async Task<IActionResult> CustomerList()
        {
            var customers = await _context.Customers.ToListAsync();
            return View(customers);
        }

        // --------------------
        // 保険料計算
        // --------------------

        // 保険料計算結果を画面で表示
        public async Task<IActionResult> CalculatePremium(int customerId, int policyId)
        {
            // 顧客取得
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);
            if (customer == null) return NotFound("顧客が見つかりません。");

            // 契約取得
            var policy = await _context.InsurancePolicies
                .FirstOrDefaultAsync(p => p.PolicyId == policyId && p.CustomerId == customerId);
            if (policy == null) return NotFound("契約が見つかりません。");

            // 保険料計算
            decimal premium = CalculateAnnualPremium(customer, policy);

            // Viewに渡す
            ViewBag.Customer = customer;
            ViewBag.Policy = policy;
            ViewBag.AnnualPremium = premium;

            return View();
        }

        /// <summary>
        /// 保険料計算ロジック
        /// </summary>
        private decimal CalculateAnnualPremium(Customer customer, InsurancePolicy policy)
        {
            decimal baseRate = 0.02m;

            // 年齢補正
            int age = customer.GetAge();
            decimal ageFactor = age <= 30 ? 1.0m : age <= 50 ? 1.5m : 2.0m;

            // 性別補正（Genderがあれば）
            decimal genderFactor = 1.0m;

            // 契約期間補正（10年ごとに5%）
            int termYears = (policy.EndDate.Year - policy.StartDate.Year);
            decimal termFactor = 1.0m + (termYears / 10) * 0.05m;

            decimal annualPremium = policy.CoverageAmount * baseRate * ageFactor * genderFactor * termFactor;
            return Math.Round(annualPremium, 0);
        }
    }
}