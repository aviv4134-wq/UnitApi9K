using Microsoft.EntityFrameworkCore;

namespace UnitApi9K.Repositores
{
    public class RepositoryHandler : IRepositoryHandler
    {
        private UnitApplicationContext _context;

        public RepositoryHandler(UnitApplicationContext context)
        {
            _context = context;
        }











        public async Task<bool> DeleteHandler(int id)
        {
            var handler = await _context.Handlers.FirstOrDefaultAsync(h => h.Id == id);
            if (handler == null) return  false;
            _context.Handlers.Remove(handler);
            await _context.SaveChangesAsync();
            
            return true;

        }
    }
}
