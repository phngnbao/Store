using DAL;
using DTO;
using System.Data;

namespace BLL
{
    public class DetailBL
    {
        private DetailDL detailDL;

        public DetailBL()
        {
            detailDL = new DetailDL();
        }

        public bool AddDetail(DetailDTO detail)
        {
            return detailDL.AddDetail(detail);
        }

        public DataTable GetDetailsByBillId(string billId)
        {
            return detailDL.GetDetailsByBillId(billId);
        }

        public string GetProductIdByName(string productName)
        {
            return detailDL.GetProductIdByName(productName);
        }

        public float GetProductPriceByName(string productName)
        {
            return detailDL.GetProductPriceByName(productName);
        }

        public bool DeleteDetail(string billId, string productId)
        {
            return detailDL.DeleteDetail(billId, productId);
        }
    }
}