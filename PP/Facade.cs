using App.BusinessLogic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static App.BusinessLogic.BusinessLogic;

namespace PP
{
    internal class Facade
    {
        public class UserCampaignInput
        {
            public int impressions {  get; set; }
            public int clicks { get; set; }
            public int conversions { get; set; }
            public double totalCost { get; set; }
            public double revenue {  get; set; }
            public double marketingCost { get; set; }
        }

        // Итоговый результат для вывода на форму
        public class OutputCampaignResults
        {
            public double CTR { get; set; }
            public double CPA { get; set; }
            public double ROMI { get; set; }
        }

        public class CampaignFacade
        {
            private readonly MetricsCalculator _calculator;
            public CampaignFacade()
            {
                // Инициализируем подсистему расчетов
                _calculator = new MetricsCalculator();
            }

            // Единый метод (Фасад) расчета метрик кампании
            public OutputCampaignResults AnalyzeCampaign(UserCampaignInput input)
            {
                if (input == null) throw new ArgumentNullException(nameof(input));

                // Фасад берет на себя координацию вызовов подсистемы
                var report = new OutputCampaignResults();

                // Перехватываем возможные логические ошибки расчетов и можем их логировать/транслировать дальше
                try
                {
                    report.CTR = _calculator.CalculateCTR(input.clicks, input.impressions);
                    report.CPA = _calculator.CalculateCPA(input.totalCost, input.conversions);
                    report.ROMI = _calculator.CalculateROMI(input.revenue, input.marketingCost);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Ошибка при расчете метрик рекламной кампании: {ex.Message}", ex);
                }

                return report;
            }
        }

    }
}
