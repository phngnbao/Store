namespace DTO
{
    public class DetailDTO
    {
        public float Amount { get; set; }
        public string BillId { get; set; }
        public string ProductId { get; set; }
        public bool Status { get; set; }

        public DetailDTO() { }

        public DetailDTO(float amount, string billId, string productId, bool status)
        {
            Amount = amount;
            BillId = billId;
            ProductId = productId;
            Status = status;
        }
    }
}