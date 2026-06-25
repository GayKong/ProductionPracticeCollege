using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.BusinessLogic
{
    internal class BusinessLogic
    {
        public class MetricsCalculator
        {
            // 1. Расчет CTR (Click-Through Rate)
            public double CalculateCTR(int clicks, int impressions)
            {
                if (impressions < 0 || clicks < 0)
                    throw new ArgumentException("Показатели кликов и показов не могут быть отрицательными.");

                if (impressions == 0)
                    throw new DivideByZeroException("Кол-во показов равно нулю. Расчет CTR невозможен");

                return Math.Round(((double)clicks / impressions) * 100, 2); // Возвращаем в процентах
            }

            // 2. Расчет CPA (Cost Per Action)
            public double CalculateCPA(double totalCost, int conversions)
            {
                if (totalCost < 0 || conversions < 0)
                    throw new ArgumentException("Стоимость показов и конверсий не могут быть отрицательными.");

                if (conversions == 0)
                    throw new DivideByZeroException("Кол-во конверсий равно нулю. Расчет CPA не возможен.");

                return Math.Round(totalCost / conversions, 2);
            }

            // 3. Расчет ROMI (Return on Marketing Investment)
            public double CalculateROMI(double revenue, double marketingCost)
            {
                if (revenue < 0 || marketingCost < 0)
                    throw new ArgumentException("Доход и маркетинговые расходы не могут быть отрицательными.");

                if (marketingCost == 0)
                    throw new DivideByZeroException("Маркетинговые расходы равны нулю. Расчет ROMI невозможен.");

                // Формула: ((Доход - Расходы) / Расходы) * 100, возвращаем в процентах
                return Math.Round((double)((revenue - marketingCost) / marketingCost) * 100, 2);
            }

        }
    }
}
    