namespace DTO
{
    public class TypeProductDTO
    {
        public string TypeID { get; set; }
        public string TypeName { get; set; }
        public bool Status { get; set; }

        public TypeProductDTO() { }

        public TypeProductDTO(string typeID, string typeName, bool status)
        {
            TypeID = typeID;
            TypeName = typeName;
            Status = status;
        }
    }
}