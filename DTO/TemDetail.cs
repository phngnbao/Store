namespace DTO
{
    public class TemDetail
    {
        public float Amount { get; set; }
        public float Price { get; set; }
        public string PName { get; set; }
        public float Total { get; set; }

        public TemDetail() { }

        public TemDetail(float amount, float price, string pName, float total)
        {
            Amount = amount;
            Price = price;
            PName = pName;
            Total = total;
        }

        public override string ToString()
        {
            return $"{PName},{Amount},{Price},{Total}";
        }
    }
}