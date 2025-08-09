namespace dotnet_basics.Models
{
    public class Products
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Image { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public bool IsHome { get; set; }
    }
}
