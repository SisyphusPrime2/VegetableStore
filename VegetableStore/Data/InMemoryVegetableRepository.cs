using VegetableStore.Models;

namespace VegetableStore.Data;
public class InMemoryVegetableRepository : IVegetableRepository
{
    private int _nextId = 6;

    private readonly object _lock = new(); 

    private readonly List<VegetableModel> _vegetables = new()
    {
        new(1, "Cucumber",  "Vegetable", 3.5m),
        new(2, "Carrot",  "Crop", 2.50m),
        new(3, "Potato",  "Vegetable", 1.50m),
        new(4, "Pumpkin",  "Vegetable", 8m),
        new(5, "Pea",  "Beans", 1m)
    };

     public IReadOnlyList<VegetableModel> GetAll()
    {
        lock (_lock)
            return _vegetables.ToList();   // копія списку
    }
    public VegetableModel? GetById(int id)
    {
        // TODO: знайди овоч за id (підказка: FirstOrDefault)
    lock (_lock){

        var vegetable = _vegetables.FirstOrDefault(v => v.Id == id);

        return vegetable;
    }}
    public VegetableModel Add(string name, string type, decimal price)
{
    lock (_lock)
    {
        var vegetable = new VegetableModel(_nextId++, name, type, price);

        _vegetables.Add(vegetable);

        return vegetable;
    }
}
    public bool Update(int id, string name, string type, decimal price)
    {
        // TODO: знайди; якщо немає — return false; інакше зміни поля і return true
      lock (_lock)
      {

      var UpdatedVegetable = GetById(id);

      if(UpdatedVegetable == null)
        {
            return false;
        }

        UpdatedVegetable.Name = name;

        UpdatedVegetable.Type = type;

        UpdatedVegetable.Price = price;

        return true;
        }
    
    }
    public bool Delete(int id)
    {
        // TODO: RemoveAll повертає кількість видалених. Поверни true, якщо > 0
      lock (_lock)
      {

      var DeletedAmount = _vegetables.RemoveAll(v => v.Id == id);

      if(DeletedAmount > 0)
      {
        return true;
      }

        return false;
        }
    }

}