namespace subSubscriberManagementSystem.Application.Common.Interfaces;
public interface IUnitOfWork : IDisposable
{
    

    Task<int> SaveChangesAsync();
}
