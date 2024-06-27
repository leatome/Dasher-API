using System.Threading.Tasks;
using DasherAPI.Modele;
using global::DasherAPI.Data;
using global::DasherAPI.Interfaces;
using global::DasherAPI.Modele;
using Microsoft.EntityFrameworkCore;

namespace DasherAPI.Repositories
{
    public class WalletRepository : IWalletRepository
    {
        private readonly AppDbContext _context;

        public WalletRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Wallet> GetByUserId(int userId)
        {
            return await _context.Wallets.SingleOrDefaultAsync(w => w.UserId_User == userId);
        }

        public async Task Add(Wallet wallet)
        {
            await _context.Wallets.AddAsync(wallet);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Wallet wallet)
        {
            _context.Wallets.Update(wallet);
            await _context.SaveChangesAsync();
        }
    }
}
