namespace Maryland_Comprehensive_Secondary_School_Api.Hi_De_Folder
{
    public interface IHi_De_Creator 
    {
        public Guid Generator(long Current_Id, Guid Current_Guid);
        public long Extractor(Guid Hi_De_Value);
        public char[] GenerateRandomValue(string FirstTenGuids, string LastNineGuids);
        public string Advanced_G_Shuffler(string Hi_De_Value);
        public string Advanced_E_Shuffler(string Hi_De_Value);
    }
}
