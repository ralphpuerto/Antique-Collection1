using System;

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
        public byte[]? ImageData { get; set; }
        public string ImageType { get; set; } = string.Empty;
        public int? ReceivedBy { get; set; }
        public string ReceivedByName { get; set; } = string.Empty;
        public DateTime ReceivedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsAvailable { get; set; } = true;

        // ── Derived helpers ───────────────────────────────────────────────────
        public string PriceFormatted => Price.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("fil-PH"));
        public string ReceivedAtDisplay => ReceivedAt.ToString("MMM dd, yyyy");

        /// <summary>Converts stored bytes to a WinForms Image.</summary>
        public System.Drawing.Image? GetImage()
        {
            if (ImageData == null || ImageData.Length == 0) return null;
            using var ms = new System.IO.MemoryStream(ImageData);
            return System.Drawing.Image.FromStream(ms);
        }

        public override string ToString() => ItemName;
    }
}