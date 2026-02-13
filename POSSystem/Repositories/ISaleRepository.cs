using POSSystem.Models;

public interface ISaleRepository
{
    void Add(Sale sale);
    Sale GetById(int id);
    Sale GetByIdWithItems(int id);
    void Save();
}
