using Microsoft.Maui;

namespace BILLSPAY_YBANEZ
{
    public partial class MainPage : ContentPage
    {
        decimal billAmount = 0;
        decimal tipPercent = 0;
        int splitCount = 1;

        public MainPage()
        {
            InitializeComponent();

            BillEntry.TextChanged += BillEntry_TextChanged;

            Tip10Button.Clicked += (s, e) => SetTipPercent(10);
            Tip15Button.Clicked += (s, e) => SetTipPercent(15);
            Tip20Button.Clicked += (s, e) => SetTipPercent(20);

            TipSlider.ValueChanged += TipSlider_ValueChanged;

            SplitMinusButton.Clicked += (s, e) =>
            {
                if (splitCount > 1)
                {
                    splitCount--;
                    SplitCountLabel.Text = splitCount.ToString();
                    UpdateTotals();
                }
            };

            SplitPlusButton.Clicked += (s, e) =>
            {
                splitCount++;
                SplitCountLabel.Text = splitCount.ToString();
                UpdateTotals();
            };
        }

        private void BillEntry_TextChanged(object? sender, TextChangedEventArgs e)
        {
            if (decimal.TryParse(BillEntry.Text, out var amount))
            {
                billAmount = amount;
                UpdateTotals();
            }
        }

        private void SetTipPercent(decimal percent)
        {
            tipPercent = percent;
            TipPercentLabel.Text = $"Tip: {percent}%";
            UpdateTotals();
        }

        private void TipSlider_ValueChanged(object? sender, ValueChangedEventArgs e)
        {
            tipPercent = (decimal)e.NewValue;
            TipPercentLabel.Text = $"Tip: {tipPercent}%";
            UpdateTotals();
        }

        private void UpdateTotals()
        {
            var tipAmount = billAmount * tipPercent / 100;
            var total = billAmount + tipAmount;
            var perPerson = total / splitCount;

            SubtotalLabel.Text = $"${billAmount:F2}";
            TipLabel.Text = $"${tipAmount:F2}";
            TotalPerPersonLabel.Text = $"${perPerson:F2}";
        }
    }
}
