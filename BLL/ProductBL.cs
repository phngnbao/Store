using System;
using System.Collections.Generic;
using System.Data;
using DAO;
using DTO;

namespace BLL
{
    public class ProductBL
    {
        private readonly ProductDL productDL;

        public ProductBL()
        {
            productDL = new ProductDL();
        }

        public List<ProductDTO> GetAllProducts()
        {
            return productDL.GetAllProducts();
        }

        public bool AddProduct(ProductDTO product)
        {
            if (string.IsNullOrEmpty(product.ProductId) || string.IsNullOrEmpty(product.ProductName) ||
                string.IsNullOrEmpty(product.TypeId) || product.ProductPrice <= 0 ||
                product.ProductQuantity < 0 || product.ImportDate > product.ValidDate)
            {
                return false;
            }

            return productDL.AddProduct(product);
        }

        public bool UpdateProduct(ProductDTO product)
        {
            if (string.IsNullOrEmpty(product.ProductId) || string.IsNullOrEmpty(product.ProductName) ||
                string.IsNullOrEmpty(product.TypeId) || product.ProductPrice <= 0 ||
                product.ProductQuantity < 0 || product.ImportDate > product.ValidDate)
            {
                return false;
            }

            return productDL.UpdateProduct(product);
        }

        public bool DeleteProduct(string productId)
        {
            if (string.IsNullOrEmpty(productId))
            {
                return false;
            }

            return productDL.DeleteProduct(productId);
        }

        public List<ProductDTO> SearchProducts(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
            {
                return productDL.GetAllProducts();
            }

            return productDL.SearchProducts(keyword);
        }

        public bool ImportProduct(string productId, int quantity)
        {
            if (string.IsNullOrEmpty(productId) || quantity <= 0)
            {
                return false;
            }

            return productDL.ImportProduct(productId, quantity);
        }

        // Lấy danh sách loại sản phẩm
        public DataTable GetProductTypes()
        {
            return productDL.GetProductTypes();
        }

        // Lấy số lượng tồn kho
        public int GetProductQuantity(string productId)
        {
            if (string.IsNullOrEmpty(productId))
            {
                return 0;
            }
            return productDL.GetProductQuantity(productId);
        }

        //  Giảm số lượng sản phẩm
        public bool ReduceProductQuantity(string productId, int quantity)
        {
            if (string.IsNullOrEmpty(productId) || quantity <= 0)
            {
                return false;
            }
            return productDL.ReduceProductQuantity(productId, quantity);
        }
    }
}