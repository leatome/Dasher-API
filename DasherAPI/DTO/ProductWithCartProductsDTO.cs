namespace DasherAPI.DTO
{
    public class ProductWithCartProductsDTO
    {
        public int Id_Product { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Stock_Available { get; set; }
        public int Quantity { get; set; }
        public decimal Amount { get; set; }
    }
}
