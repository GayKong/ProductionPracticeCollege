using App.BusinessLogic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PP.Facade;

namespace PP
{
    public partial class MainForm : Form
    {
        private readonly CampaignFacade _campaignFacade;
        public MainForm()
        {
            InitializeComponent();
            // Создаем экземпляр фасада при старте формы
            _campaignFacade = new CampaignFacade();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Сбор и первичная валидация/парсинг UI компонентов
                var input = new UserCampaignInput
                {
                    impressions = int.Parse(impressionsTb.Text),
                    clicks = int.Parse(clickTb.Text),
                    conversions = int.Parse (conversionsTb.Text),
                    totalCost = int.Parse(totalCostTb.Text),
                    revenue = int.Parse(revenueTb.Text),
                    marketingCost = int.Parse(marketingCostTb.Text)
                };

                // 2. Вызов бизнес-логики через Фасад
                OutputCampaignResults report = _campaignFacade.AnalyzeCampaign(input);

                // 3. Вывод результатов на форму
                CTRlabel.Text = $"CTR: {report.CTR}%";
                CPAlabel.Text = $"CPA: {report.CPA}";
                ROMIlabel.Text = $"ROMI: {report.ROMI}%";

            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, убедитесь, что все поля заполнены корректными числовыми значениями.",
                                "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            // Перехват бизнес-исключений (деление на ноль, отрицательные значения), пришедших из Фасада
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка расчета", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // Глобальный перехват на всякий случай
            catch (Exception ex)
            {
                MessageBox.Show($"Непредвиденная ошибка: {ex.Message}", "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
