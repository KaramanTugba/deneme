using hadiMamaAl.Data.Enums;

namespace hadiMamaAl.WebApi.Modals
{
    public class AddProductRequest
    {
        public string ProductName { get; set; }
        public int Price { get; set; }
        public int StockQuantity { get; set; }
        public FoodType FoodTypeType { get; set; }
        public Brand Brand { get; set; }

    }
}
