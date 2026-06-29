using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUB_Cal
{
    public class BillingEngine
    {
        private const double TAX_RATE = 0.12; // 12% tax rate
        private const double BASE_SERVICE_CHARGE = 150.00;
        private const double ELEC_RATE = 14.48;
        private const double WATER_RATE = 21.67;
        private const double HIGH_USAGE_THRESHOLD = 300;

        public double TaxRate { get; set; } = TAX_RATE;
        public double BaseServiceCharge { get; set; } = BASE_SERVICE_CHARGE;
        public double ElectricityRate { get; set; } = ELEC_RATE;
        public double WaterRate { get; set; } = WATER_RATE;
        public double HighUsageThreshold { get; set; } = HIGH_USAGE_THRESHOLD;

        public double[] ParseMeterReadings(string SUBCalInput)
        {
            // Checks if the input string is completely empty, null, or just spaces
            if (string.IsNullOrWhiteSpace(SUBCalInput))
                return Array.Empty<double>();

            // token - is a substring of the rawInput that represents a single meter reading
            // Process user input fields even if a user spaces out values unevenly (e.g., typing "4.2 ,5.5,  6.1").
            string[] tokens = SUBCalInput.Split(
                ',',
                StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries); // Trim whitespace and ignore empty entries

            double[] readings = new double[tokens.Length];

            for (int i = 0; i < tokens.Length; i++)
            {
                // if the parsing fails (e.g., due to invalid format), the reading is set to 0.0.
                if (!double.TryParse(tokens[i], out readings[i]))
                {
                    readings[i] = 0.0;
                }
            }

            return readings;
        }

        // Calculates the total consumption
        public double GetTotalConsumption(double[] meterReadings)
        {
            double total = 0.0;
            
            foreach (double reading in meterReadings)
            {
                total += reading;
            }

            return total;
        }

        // Does the math to calculate the utility charge based on the total consumption and the utility type (water or electricity).
        private double CalculateUtilityCharge(double totalConsumption, string utilityType)
        {
            double rate = utilityType.ToLower() == "electricity" ? ELEC_RATE : WATER_RATE;
            return totalConsumption * rate;
        }

        // If high or low usage
        private string DetermineUsageTier(double totalConsumption)
        {
            return (totalConsumption > HIGH_USAGE_THRESHOLD)
                ? "High Usage"
                : "Standard Usage";
        }

        public BillingResult ProcessBilling(string accountName, string waterMeterInput, string electricityMeterInput)
        {
            // Parse meter readings
            double[] waterReadings = ParseMeterReadings(waterMeterInput);
            double[] electricityReadings = ParseMeterReadings(electricityMeterInput);

            // Calculate total consumption
            double waterConsumption = GetTotalConsumption(waterReadings);
            double electricityConsumption = GetTotalConsumption(electricityReadings);

            // Calculate charges
            double waterCharge = CalculateUtilityCharge(waterConsumption, "water");
            double electricityCharge = CalculateUtilityCharge(electricityConsumption, "electricity");

            // Calculate subtotal and tax
            double subtotal = BASE_SERVICE_CHARGE + waterCharge + electricityCharge;
            double taxAmount = subtotal * TAX_RATE;
            double finalTotal = subtotal + taxAmount;

            // Determine usage tier based on total consumption
            double totalConsumption = waterConsumption + electricityConsumption;
            string usageTier = DetermineUsageTier(totalConsumption);

            return new BillingResult
            {
                AccountName = accountName,
                WaterReadings = waterReadings,
                ElectricityReadings = electricityReadings,
                WaterConsumption = waterConsumption,
                ElectricityConsumption = electricityConsumption,
                WaterCharge = waterCharge,
                ElectricityCharge = electricityCharge,
                BaseServiceCharge = BASE_SERVICE_CHARGE,
                Subtotal = subtotal,
                TaxAmount = taxAmount,
                FinalTotal = finalTotal,
                UsageTier = usageTier
            };
        }

    }
    
    public class BillingResult
    {
        public string AccountName { get; set; }
        public double[] WaterReadings { get; set; }
        public double[] ElectricityReadings { get; set; }
        public double WaterConsumption { get; set; }
        public double ElectricityConsumption { get; set; }
        public double WaterCharge { get; set; }
        public double ElectricityCharge { get; set; }
        public double BaseServiceCharge { get; set; }
        public double Subtotal { get; set; }
        public double TaxAmount { get; set; }
        public double FinalTotal { get; set; }
        public string UsageTier { get; set; }
    }
}
