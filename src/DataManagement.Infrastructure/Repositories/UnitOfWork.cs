using Microsoft.EntityFrameworkCore.Storage;
using DataManagement.Core.Interfaces;
using DataManagement.Infrastructure.Data;

namespace DataManagement.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly DataManagementDbContext _context;
    private IDbContextTransaction? _transaction;
    private bool _disposed = false;

    public UnitOfWork(DataManagementDbContext context)
    {
        _context = context;
        Users = new UserRepository(_context);
        Receipts = new ReceiptRepository(_context);
        Stores = new StoreRepository(_context);
        Products = new ProductRepository(_context);
        Categories = new CategoryRepository(_context);
        Tags = new TagRepository(_context);
    }

    public IUserRepository Users { get; }
    public IReceiptRepository Receipts { get; }
    public IStoreRepository Stores { get; }
    public IProductRepository Products { get; }
    public ICategoryRepository Categories { get; }
    public ITagRepository Tags { get; }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
        _disposed = true;
    }
}