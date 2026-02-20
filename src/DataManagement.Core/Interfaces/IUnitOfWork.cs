namespace DataManagement.Core.Interfaces;

// Unit of Work Interface
public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    IReceiptRepository Receipts { get; }
    IStoreRepository Stores { get; }
    IProductRepository Products { get; }
    ICategoryRepository Categories { get; }
    ITagRepository Tags { get; }
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}