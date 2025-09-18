namespace DTO
{
    public class SupplyDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string ProductId { get; set; }
        public bool Status { get; set; }

        public SupplyDTO()
        {
        }

        public SupplyDTO(string id, string name, string address, string phone, string productId, bool status)
        {
            Id = id;
            Name = name;
            Address = address;
            Phone = phone;
            ProductId = productId;
            Status = status;
        }
    }

}