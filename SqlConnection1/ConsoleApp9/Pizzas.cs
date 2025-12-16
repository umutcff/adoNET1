using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9;

public class Pizzas
{
    public Pizzas(string name, decimal price, int ingredientCount)
    {
        Name = name;
        Price = price;
        IngredientCount = ingredientCount;
    }

    public int Id {  get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int IngredientCount {  get; set; }
    
}
