using _2_Entity_CodeFirst.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal  Price { get; set; }
    public int? Stock { get; set; } //Nullable kolon
    public int CategoryId { get; set; } // Foreign Key 
    public Category Category { get; set; } //Navigation Property
}
