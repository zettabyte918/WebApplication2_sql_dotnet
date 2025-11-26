namespace WebApplication2_sql.Models.Repositories
{
    public class ContactMessageRepository : IContactMessageRepository
    {
        private readonly AppDbContext _context;

        public ContactMessageRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(ContactMessage message)
        {
            _context.ContactMessages.Add(message);
            _context.SaveChanges();
        }

        public IEnumerable<ContactMessage> GetAll()
        {
            return _context.ContactMessages
                           .OrderByDescending(m => m.CreatedAt)
                           .ToList();
        }
    }
}
