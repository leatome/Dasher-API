using DasherAPI.Data;
using DasherAPI.Interfaces;
using DasherAPI.Modele;
using Microsoft.EntityFrameworkCore;

namespace DasherAPI.Repositories
{
    public class CartProductRepository : ICartProductRepository
    {
        private readonly AppDbContext _context;

        public CartProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddProductCartAsync(int videoId, int userId)
        {
            // Étape 1: Récupérer le produit lié à la vidéo
            var video = await _context.Videos.FindAsync(videoId);
            if (video == null)
            {
                throw new Exception("Vidéo non trouvée.");
            }

            var product = await _context.Products.FindAsync(video.ProductId_Product);
            if (product == null)
            {
                throw new Exception("Produit non trouvé.");
            }

            // Étape 2: Vérifier si l'utilisateur a déjà un panier
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.UserId_User == userId);
            if (cart == null)
            {
                // Créer un nouveau panier pour l'utilisateur
                cart = new Carts { UserId_User = userId, Total = 0 };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync(); // Sauvegarder pour obtenir l'Id_Cart
            }

            // Étape 3: Ajouter le produit au panier de l'utilisateur
            var cartProduct = new CartProduct
            {
                CartsId_Cart = cart.Id_Cart,
                ProductId_Product = product.Id_Product,
                Quantity = 1,
                Amount = product.Price
            };
            _context.CartProducts.Add(cartProduct);
            // Mettre à jour le total du panier
            cart.Total += product.Price;

            // Sauvegarder les changements dans la base de données
            await _context.SaveChangesAsync();
        }
    }
}
