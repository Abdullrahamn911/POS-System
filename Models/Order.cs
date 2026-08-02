namespace POS.Models
{
    public class Order
    {
        public int OrderID { get; set; }

        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public int EmployeeID { get; set; }
        public Employee? Employee { get; set; }

        public decimal TotalAmount { get; set; }

        public DateTime OrderDate { get; set; }

        public string? Status { get; set; }

        public List<OrderItem> OrderItems { get; set; } = new();
    }
}
