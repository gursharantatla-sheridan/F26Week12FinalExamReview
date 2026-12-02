namespace F26Week12FinalExamReview.Models
{
    public class Product
    {
        // scalar properties
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public int? CategoryId { get; set; }

        // navigation property
        public Category? Category { get; set; }
    }
}
