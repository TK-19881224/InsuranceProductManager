using Microsoft.AspNetCore.Mvc;
using InsuranceProductManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace InsuranceApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FireInsuranceController : ControllerBase
    {
        // 架空の料率データ（業務レベル風）
        private readonly List<FireInsuranceRate> _rateTable = new()
        {
            new FireInsuranceRate { StructureType = "木造", Region = "関東", BaseRate = 0.0035m, AgeFactor = 1.10m, CoverageFactor = 1.00m },
            new FireInsuranceRate { StructureType = "木造", Region = "関西", BaseRate = 0.0030m, AgeFactor = 1.05m, CoverageFactor = 0.95m },
            new FireInsuranceRate { StructureType = "鉄筋", Region = "関東", BaseRate = 0.0020m, AgeFactor = 1.00m, CoverageFactor = 0.90m },
            new FireInsuranceRate { StructureType = "鉄筋", Region = "関西", BaseRate = 0.0018m, AgeFactor = 0.98m, CoverageFactor = 0.85m },
        };

        // 都道府県 → 地域マッピング（簡易版）
        private readonly Dictionary<string, string> _prefectureRegionMap = new()
        {
            { "東京都", "関東" },
            { "神奈川県", "関東" },
            { "埼玉県", "関東" },
            { "千葉県", "関東" },
            { "大阪府", "関西" },
            { "京都府", "関西" },
            { "兵庫県", "関西" }
        };

        [HttpPost("calculate")]
        public ActionResult<FireInsuranceCalculationResult> Calculate(FireInsuranceCalculationRequest request)
        {
            // null チェック
            if (request.Prefecture == null)
            {
                return BadRequest("都道府県が指定されていません。");
            }
            // 都道府県から地域を判定
            if (!_prefectureRegionMap.TryGetValue(request.Prefecture, out var region))
            {
                return BadRequest("対象外の都道府県です。");
            }

            // 該当する料率を取得
            var rate = _rateTable.FirstOrDefault(r => r.StructureType == request.StructureType && r.Region == region);
            if (rate == null)
            {
                return BadRequest("該当する料率が見つかりません。");
            }

            // 基本保険料計算
            var basePremium = (request.BuildingCoverage * 10000 + request.HouseholdCoverage * 10000)
                              * rate.BaseRate;

            // 建物経過年数による補正（古いほど高くなる）
            decimal buildingAgeFactor = request.BuildingAge switch
            {
                <= 5 => 1.00m,
                <= 10 => 1.05m,
                <= 20 => 1.10m,
                _ => 1.20m
            };

            // オプション追加
            decimal optionFactor = 1.00m;
            if (request.IncludeEarthquake) optionFactor += 0.30m; // 地震特約 +30%
            if (request.IncludeFlood) optionFactor += 0.10m;      // 水害特約 +10%

            // 免責額割引（例：免責10万円で -5%）
            decimal deductibleDiscount = request.Deductible switch
            {
                >= 100000 => 0.95m,
                >= 50000 => 0.97m,
                _ => 1.00m
            };

            // 年間保険料
            decimal annualPremium = basePremium
                                    * rate.AgeFactor
                                    * rate.CoverageFactor
                                    * buildingAgeFactor
                                    * optionFactor
                                    * deductibleDiscount;

            // 総保険料（年 × 年数）
            decimal totalPremium = annualPremium * request.Years;

            // 詳細内訳
            string details =
                $"構造: {request.StructureType}, 地域: {region}, 基本料率: {rate.BaseRate:P}, " +
                $"建物年数補正: {buildingAgeFactor}, オプション補正: {optionFactor}, 免責割引: {deductibleDiscount}";

            return new FireInsuranceCalculationResult
            {
                AnnualPremium = Math.Round(annualPremium, 0),
                TotalPremium = Math.Round(totalPremium, 0),
                Details = details
            };
        }
    }
}