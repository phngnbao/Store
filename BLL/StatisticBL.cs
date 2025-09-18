using System;
using System.Collections.Generic;
using System.Data;
using DAO;

namespace BLL
{
    public class StatisticBL
    {
        private StatisticDL statisticDL;

        public StatisticBL()
        {
            statisticDL = new StatisticDL();
        }

        public List<string> GetProductNames()
        {
            return statisticDL.GetProductNames();
        }

        public string GetProductID(string productName)
        {
            if (string.IsNullOrEmpty(productName))
                return null;

            return statisticDL.GetProductIDByName(productName);
        }

        public DataSet GetProductSalesByMonth(string productID, int month, int year)
        {
            if (string.IsNullOrEmpty(productID) || month < 1 || month > 12 || year < 1900 || year > 9999)
                throw new ArgumentException("Dữ liệu đầu vào không hợp lệ!");

            return statisticDL.GetProductSalesByMonth(productID, month, year);
        }

        public DataSet GetBillOfCustomer()
        {
            return statisticDL.GetBillOfCustomer();
        }
    }
}
