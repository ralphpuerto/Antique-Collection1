// Models/Antique.cs

namespace Antique_Collection_System.Models
{
    /// <summary>Represents a vintage/antique item in the inventory.</summary>
    public class Antique
    {
        public int AntiqueId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Era { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ConditionTag { get; set; } = "Good";
        public decimal Price { get; set; }
        public int Quantity { get; set; } = 1;
        public DateTime ReceivedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsAvailable { get; set; } = true;

        public string PriceFormatted => Price.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fil-PH"));
        public string ReceivedAtDisplay => ReceivedAt.ToString("MMM dd, yyyy");

        public override string ToString() => ItemName;
    }
}