namespace Adel_Mostafa_0523056.RepositoriesFolder.GenericRepoFolder
{
    public interface IGenericRepo<T> where T : class
    {
        Task Add(T entity);
        Task<List<T>> GetAll();
        Task<T> GetById(int id);
        void Delete(T entity);
        void Update(T entity);
        Task SavaChanges();
    }
}
