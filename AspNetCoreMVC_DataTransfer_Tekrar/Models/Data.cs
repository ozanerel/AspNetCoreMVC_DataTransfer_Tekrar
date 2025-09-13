namespace AspNetCoreMVC_DataTransfer_Tekrar.Models
{
    public class Data
    {
        public static List<Value> Values = new List<Value>
        {
            new Value { Name = "Kalem", UnitPrice = 10 },
            new Value { Name = "Defter", UnitPrice = 20 },
            new Value { Name = "Silgi", UnitPrice = 5 },
            new Value { Name = "Kitap", UnitPrice = 50 }
        };

        public static List<Category> Categories = new List<Category>
        {
            new Category { CategoryName = "Kırtasiye" },
        };
    }
}
