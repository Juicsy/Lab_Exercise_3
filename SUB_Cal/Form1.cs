using System.Text;

namespace SUB_Cal
{
    public partial class Form1 : Form
    {
        private readonly BillingEngine _billingEngine = new BillingEngine();

        public Form1()
        {
            InitializeComponent();
            GetRates(new BillingEngine());
        }

        private void GetRates(BillingEngine Gett)
        {
            lstRates.Items.Clear();
            lstRates.Items.Add("=========================================");
            lstRates.Items.Add($"{"Base Service Charge:"} {Gett.BaseServiceCharge:C}");
            lstRates.Items.Add($"{"Water Rate:"} {Gett.WaterRate:C} per m³");
            lstRates.Items.Add($"{"Electricity Rate:"} {Gett.ElectricityRate:C} per kWh");
            lstRates.Items.Add($"{"Tax Rate:"} {(Gett.TaxRate * 100):N2}%");
            lstRates.Items.Add("=========================================");
        }

        private void btnProcessBilling_Click(object sender, EventArgs e)
        {
            string accountName = txtAccountName.Text;
            string meterReadingsWater = txtMeterReadingsWater.Text;
            string meterReadingsElectric = txtMeterReadingsElectric.Text;

            if (string.IsNullOrEmpty(accountName))
            {
                MessageBox.Show("Please enter an account name.",
                    "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(meterReadingsWater) || string.IsNullOrEmpty(meterReadingsElectric))
            {
                MessageBox.Show("Please enter meter readings for both water and electricity.",
                    "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            BillingResult result = _billingEngine.ProcessBilling(accountName, meterReadingsWater, meterReadingsElectric);
            DisplayResults(result);
        }

        private void DisplayResults(BillingResult result)
        {
            StringBuilder report = new StringBuilder();

            report.AppendLine("=========================================");
            report.AppendLine($"Account:        {result.AccountName}");
            report.AppendLine($"Usage Tier:     {result.UsageTier}");
            report.AppendLine("-----------------------------------------");

            report.AppendLine("Water Meter Readings:");
            int index = 1;
            foreach (double reading in result.WaterReadings)
            {
                report.AppendLine($"  Reading {index}: {reading:N2} m³");
                index++;
            }

            report.AppendLine("-----------------------------------------");
            report.AppendLine("Electricity Meter Readings:");
            index = 1;
            foreach (double reading in result.ElectricityReadings)
            {
                report.AppendLine($"  Reading {index}: {reading:N2} kWh");
                index++;
            }

            report.AppendLine("-----------------------------------------");
            report.AppendLine($"Water Consumption:       {result.WaterConsumption:N2} m³");
            report.AppendLine($"Water Charge:            {result.WaterCharge:C}");
            report.AppendLine();
            report.AppendLine($"Electricity Consumption: {result.ElectricityConsumption:N2} kWh");
            report.AppendLine($"Electricity Charge:      {result.ElectricityCharge:C}");
            report.AppendLine("-----------------------------------------");
            report.AppendLine($"Base Service Charge:     {result.BaseServiceCharge:C}");
            report.AppendLine($"Subtotal:                {result.Subtotal:C}");
            report.AppendLine($"Tax (12%):               {result.TaxAmount:C}");
            report.AppendLine($"TOTAL DUE:               {result.FinalTotal:C}");
            report.AppendLine("=========================================");
            report.AppendLine();

            rtbOutput.Text = report.ToString();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtAccountName.Clear();
            txtMeterReadingsWater.Clear();
            txtMeterReadingsElectric.Clear();
            rtbOutput.Clear();
        }

        private void btnPreset1_Click(object sender, EventArgs e)
        {
            txtAccountName.Text = "John Doe";
            txtMeterReadingsWater.Text = "5.2, 8.4, 4.4";
            txtMeterReadingsElectric.Text = "50.5, 65.0, 44.5";
        }

        private void btnPreset2_Click(object sender, EventArgs e)
        {
            txtAccountName.Text = "Juan Dela Cruz";
            txtMeterReadingsWater.Text = "7.3, 5.6, 6.7";
            txtMeterReadingsElectric.Text = "60.0, 80.5, 40.5";
        }

        private void btnPreset3_Click(object sender, EventArgs e)
        {
            txtAccountName.Text = "Jimmy Donaldson";
            txtMeterReadingsWater.Text = "45.0, 55.5, 30.2";
            txtMeterReadingsElectric.Text = "120.0, 150.5, 90.5";
        }
    }
}
