using System;

namespace DTO
{
    public class ProductDTO
    {
        public string ProductId { get; set; }
        public DateTime ImportDate { get; set; }
        public DateTime ValidDate { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public decimal ProductPrice { get; set; }
        public int ProductQuantity { get; set; }
        public string TypeId { get; set; }
        public bool ProductStatus { get; set; }

        public ProductDTO()
        {
        }

        public ProductDTO(string productId, DateTime importDate, DateTime validDate, string productName,
            string productImage, decimal productPrice, int productQuantity, string typeId, bool productStatus)
        {
            ProductId = productId;
            ImportDate = importDate;
            ValidDate = validDate;
            ProductName = productName;
            ProductImage = productImage;
            ProductPrice = productPrice;
            ProductQuantity = productQuantity;
            TypeId = typeId;
            ProductStatus = productStatus;
        }
    }
}