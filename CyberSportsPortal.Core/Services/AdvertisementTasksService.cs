using CyberSportsPortal.Data.Model.Views;
using System;
using System.Collections.Generic;

namespace CyberSportsPortal.Core.Services;

public class AdvertisementTasksService
{
    public List<KeyValuePair<int, int>> GetProbabilities(List<AdvertisingCompanyView> companies)
    {
        var result = new List<KeyValuePair<int, int>>();

        if (companies == null || companies.Count == 0)
        {
            return result;
        }

        int currentYear = DateTime.UtcNow.Year;
        
        var companyYearlyTotals = new Dictionary<int, decimal>();
        decimal grandTotal = 0; 

        foreach (var company in companies)
        {
            if (company.PaymentInfo != null) 
            {
                decimal yearlySum = 0;

                foreach (var payment in company.PaymentInfo)
                {
                    if (payment.PaymentDate.Year == currentYear)
                    {
                        yearlySum += payment.PaymentSum;
                    }
                }
                companyYearlyTotals[company.Id] = yearlySum;
                grandTotal += yearlySum;
            }
        }

        if (grandTotal == 0)
        {
            return result;
        }

        foreach (var company in companies)
        {
            if (companyYearlyTotals.TryGetValue(company.Id, out decimal companySum))
            {
                if (companySum > 0)
                {
                    decimal rawPercentage = (companySum / grandTotal) * 100;
                    int probability = (int)rawPercentage;

                    if (probability < 1)
                    {
                        probability = 1;
                    }

                    result.Add(new KeyValuePair<int, int>(company.Id, probability));
                }
            }
        }
        return result;
    }
}