using System;

namespace LegacyRenewalApp
{
    public interface IDiscountStrategy
    {
        (decimal Amount, string Note) Calculate(Customer customer, SubscriptionPlan plan, int seatCount, decimal baseAmount, bool useLoyaltyPoints);
    }

    public class SegmentDiscountStrategy : IDiscountStrategy
    {
        public (decimal Amount, string Note) Calculate(Customer customer, SubscriptionPlan plan, int seatCount, decimal baseAmount, bool useLoyaltyPoints)
        {
            return customer.Segment switch
            {
                "Silver" => (baseAmount * 0.05m, "silver discount; "),
                "Gold" => (baseAmount * 0.10m, "gold discount; "),
                "Platinum" => (baseAmount * 0.15m, "platinum discount; "),
                "Education" when plan.IsEducationEligible => (baseAmount * 0.20m, "education discount; "),
                _ => (0m, string.Empty)
            };
        }
    }

    public class LoyaltyDiscountStrategy : IDiscountStrategy
    {
        public (decimal Amount, string Note) Calculate(Customer customer, SubscriptionPlan plan, int seatCount, decimal baseAmount, bool useLoyaltyPoints)
        {
            if (customer.YearsWithCompany >= 5) return (baseAmount * 0.07m, "long-term loyalty discount; ");
            if (customer.YearsWithCompany >= 2) return (baseAmount * 0.03m, "basic loyalty discount; ");
            return (0m, string.Empty);
        }
    }

    public class VolumeDiscountStrategy : IDiscountStrategy
    {
        public (decimal Amount, string Note) Calculate(Customer customer, SubscriptionPlan plan, int seatCount, decimal baseAmount, bool useLoyaltyPoints)
        {
            if (seatCount >= 50) return (baseAmount * 0.12m, "large team discount; ");
            if (seatCount >= 20) return (baseAmount * 0.08m, "medium team discount; ");
            if (seatCount >= 10) return (baseAmount * 0.04m, "small team discount; ");
            return (0m, string.Empty);
        }
    }

    public class PointsDiscountStrategy : IDiscountStrategy
    {
        public (decimal Amount, string Note) Calculate(Customer customer, SubscriptionPlan plan, int seatCount, decimal baseAmount, bool useLoyaltyPoints)
        {
            if (useLoyaltyPoints && customer.LoyaltyPoints > 0)
            {
                int pointsToUse = Math.Min(customer.LoyaltyPoints, 200);
                return (pointsToUse, $"loyalty points used: {pointsToUse}; ");
            }
            return (0m, string.Empty);
        }
    }
}