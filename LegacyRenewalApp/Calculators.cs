using System;

namespace LegacyRenewalApp
{
    public class TaxCalculator
    {
        public decimal GetTaxRate(string country)
        {
            return country switch
            {
                "Poland" => 0.23m,
                "Germany" => 0.19m,
                "Czech Republic" => 0.21m,
                "Norway" => 0.25m,
                _ => 0.20m
            };
        }
    }

    public class FeeCalculator
    {
        public decimal CalculateSupportFee(bool includePremiumSupport, string planCode)
        {
            if (!includePremiumSupport) return 0m;

            return planCode switch
            {
                "START" => 250m,
                "PRO" => 400m,
                "ENTERPRISE" => 700m,
                _ => 0m
            };
        }

        public decimal CalculatePaymentFee(string paymentMethod, decimal taxableAmount)
        {
            return paymentMethod switch
            {
                "CARD" => taxableAmount * 0.02m,
                "BANK_TRANSFER" => taxableAmount * 0.01m,
                "PAYPAL" => taxableAmount * 0.035m,
                "INVOICE" => 0m,
                _ => throw new ArgumentException("Unsupported payment method")
            };
        }
    }
}