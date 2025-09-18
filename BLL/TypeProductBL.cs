using System;
using System.Collections.Generic;
using DAL;
using DTO;

namespace BLL
{
    public class TypeProductBL
    {
        private readonly TypeProductDL typeProductDL;

        public TypeProductBL()
        {
            typeProductDL = new TypeProductDL();
        }

        public List<TypeProductDTO> GetAllTypes()
        {
            return typeProductDL.GetAllTypes();
        }

        public bool AddType(TypeProductDTO type)
        {
            if (string.IsNullOrEmpty(type.TypeID) || string.IsNullOrEmpty(type.TypeName))
            {
                throw new ArgumentException("Mã loại và tên loại không được để trống.");
            }

            if (typeProductDL.CheckTypeIDExists(type.TypeID))
            {
                throw new ArgumentException("Mã loại đã tồn tại.");
            }

            type.Status = true;
            return typeProductDL.AddType(type);
        }

        public bool UpdateType(TypeProductDTO type)
        {
            if (string.IsNullOrEmpty(type.TypeID) || string.IsNullOrEmpty(type.TypeName))
            {
                throw new ArgumentException("Mã loại và tên loại không được để trống.");
            }

            return typeProductDL.UpdateType(type);
        }

        public bool DeleteType(string typeID)
        {
            if (string.IsNullOrEmpty(typeID))
            {
                throw new ArgumentException("Mã loại không được để trống.");
            }

            return typeProductDL.DeleteType(typeID);
        }

        public List<TypeProductDTO> FindTypes(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
            {
                return GetAllTypes();
            }

            return typeProductDL.FindTypes(keyword);
        }
    }
}