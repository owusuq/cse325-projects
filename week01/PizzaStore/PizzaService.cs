namespace PizzaStore.Services;

using PizzaStore.Models;

public static class PizzaService
{
    static List<Pizza> Pizzas = new()
    {
        new Pizza { Id = 1, Name = "Classic Italian", IsGlutenFree = false },
        new Pizza { Id = 2, Name = "Veggie", IsGlutenFree = true },
        new Pizza { Id = 3, Name = "Pepperoni", IsGlutenFree = false },
        new Pizza { Id = 4, Name = "BBQ Chicken", IsGlutenFree = false } // Added record
    };

    public static List<Pizza> GetAll() => Pizzas;

    public static Pizza? Get(int id) => Pizzas.FirstOrDefault(p => p.Id == id);

    public static Pizza Create(Pizza pizza)
    {
        pizza.Id = Pizzas.Max(p => p.Id) + 1;
        Pizzas.Add(pizza);
        return pizza;
    }

    public static void Update(Pizza pizza)
    {
        var index = Pizzas.FindIndex(p => p.Id == pizza.Id);
        if (index != -1) Pizzas[index] = pizza;
    }

    public static void Delete(int id)
    {
        var pizza = Pizzas.FirstOrDefault(p => p.Id == id);
        if (pizza != null) Pizzas.Remove(pizza);
    }
}