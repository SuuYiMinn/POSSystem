namespace POSSystem.Models
{
    public class Sale
    {
        public int SaleId { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime SaleDate { get; set; }
        public decimal TotalAmount { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public ICollection<SaleItem> SaleItems { get; set; }
    }
}
