namespace PF_Q2_32E1_Mendoza_Jerome.Models
{
    public class CreateOrderRequest
    {
        public int CustomerId { get; set; }
        public string? Product { get; set; }
        public double Price { get; set; }
    }
}
