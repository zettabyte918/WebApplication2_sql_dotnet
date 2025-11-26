namespace WebApplication2_sql.Models.Repositories
{
    public interface IContactMessageRepository
    {
        void Add(ContactMessage message);
        IEnumerable<ContactMessage> GetAll();
    }
}
