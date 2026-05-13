using System;

// Models/Sale.cs

namespace Antique_Collection_System.Models
{
    /// <summary>Represents a completed sale transaction.</summary>
    public class Sale
    {
        public int SaleId { get; set; }
        public int AntiqueId { get; set; }
        public string AntiqueName { get; set; } = string.Empty;
        public int QtySold { get; set; } = 1;
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => QtySold * UnitPrice;
        public string CustomerName { get; set; } = string.Empty;
        public int? SoldBy { get; set; }
        public string SoldByName { get; set; } = string.Empty;
        public DateTime SoldAt { get; set; }

        public string TotalPriceFormatted => TotalPrice.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fil-PH"));
        public string SoldAtDisplay => SoldAt.ToString("MMM dd, yyyy hh:mm tt");
    }
}
