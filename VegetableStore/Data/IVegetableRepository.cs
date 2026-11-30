using VegetableStore.Models;

public interface IVegetableRepository
{
    VegetableModel Add(string name, string type, decimal price);

    bool Delete(int id);

    bool Update(int id, string name, string type, decimal price);

    VegetableModel? GetById(int id);

    IReadOnlyList<VegetableModel> GetAll(); 
}
