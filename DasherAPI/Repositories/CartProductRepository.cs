using DasherAPI.Data;
using DasherAPI.DTO;
using DasherAPI.Interfaces;
using DasherAPI.Modele;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace DasherAPI.Repositories
{
    public class CartProductRepository : ICartProductRepository
    {
        private readonly AppDbContext _context;

        public CartProductRepository(AppDbContext context)
        {
            _context = context;
        }


        public async Task<List<ProductDTO>> GetProductsByUserIdAsync(int userId)
        {
            // Récupérer le panier de l'utilisateur
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.UserId_User == userId);

            if (cart == null)
            {
                throw new Exception("Panier non trouvé.");
            }

            // Récupérer les produits du panier
            var cartProducts = await _context.CartProducts.Where(cp => cp.CartsId_Cart == cart.Id_Cart).ToListAsync();

            if (cartProducts == null || cartProducts.Count == 0)
            {
                throw new Exception("Produits du panier non trouvés.");
            }

            // Récupérer les détails des produits
            var productIds = cartProducts.Select(cp => cp.ProductId_Product).ToList();
            var products = await _context.Products.Where(p => productIds.Contains(p.Id_Product))
                                         .Select(p => new ProductDTO
                                         {
                                             Name = p.Name,
                                             Description = p.Description,
                                             Price = p.Price,
                                             Stock_Available = p.Stock_Available,
                                         })
                                         .ToListAsync();

            if (products == null || products.Count == 0)
            {
                throw new Exception("Produits non trouvés.");
            }

            return products;
        }

        public async Task<decimal> GetCartByUserIdAsync(int userId)
        {
            var cart = await _context.Carts.Where(c => c.UserId_User == userId).Select(c => c.Total).FirstOrDefaultAsync();
            if (cart == default(decimal))
            {
                throw new Exception("Panier non trouvé.");
            }

            return cart;
        }

        public async Task<List<CartProductsDTO>> GetCartsProductByUserIdAsync(int userId)
        {
            // Récupérer le panier de l'utilisateur
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.UserId_User == userId);

            if (cart == null)
            {
                throw new Exception("Panier non trouvé.");
            }

            // Récupérer les produits du panier
            var cartProducts = await _context.CartProducts.Where(cp => cp.CartsId_Cart == cart.Id_Cart).Select(cp => new CartProductsDTO { Quantity = cp.Quantity, Amount = cp.Amount }).ToListAsync();

            if (cartProducts == null || cartProducts.Count == 0)
            {
                throw new Exception("Produits du panier non trouvés.");
            }

            return cartProducts;
        }

        public async Task AddProductCartAsync(int videoId, int userId)
        {
            // Récupérer la vidéo liée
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

            // Vérifier si l'utilisateur a déjà un panier
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.UserId_User == userId);
            if (cart == null)
            {
                // Créer un nouveau panier pour l'utilisateur
                cart = new Carts { UserId_User = userId, Total = 0 };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync(); // Sauvegarder pour obtenir l'Id_Cart
            }

            // Vérifier si le produit existe déjà dans le panier de l'utilisateur
            var cartProduct = await _context.CartProducts.FirstOrDefaultAsync(cp => cp.CartsId_Cart == cart.Id_Cart && cp.ProductId_Product == product.Id_Product);

            if (cartProduct != null)
            {
                // Si le produit existe déjà, incrémenter la quantité et ajuster le montant
                cartProduct.Quantity++;
                cartProduct.Amount += product.Price; // Ajuster le montant en fonction de la quantité
            }
            else
            {
                // Si le produit n'existe pas, ajouter le produit au panier de l'utilisateur
                cartProduct = new CartProduct
                {
                    CartsId_Cart = cart.Id_Cart,
                    ProductId_Product = product.Id_Product,
                    Quantity = 1,
                    Amount = product.Price
                };
                _context.CartProducts.Add(cartProduct);
            }

            // Mettre à jour le total du panier
            cart.Total += product.Price;

            await _context.SaveChangesAsync();
        }

        public async Task<List<ProductWithCartProductsDTO>> GetProductsWithCartProductsByUserIdAsync(int userId)
        {
            // Récupérer le panier de l'utilisateur
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.UserId_User == userId);

            if (cart == null)
            {
                throw new Exception("Panier non trouvé.");
            }

            // Récupérer les produits du panier avec les informations spécifiques du panier
            var cartProducts = await _context.CartProducts
                .Where(cp => cp.CartsId_Cart == cart.Id_Cart)
                .ToListAsync();

            if (cartProducts == null || cartProducts.Count == 0)
            {
                throw new Exception("Produits du panier non trouvés.");
            }

            // Récupérer les identifiants des produits
            var productIds = cartProducts.Select(cp => cp.ProductId_Product).ToList();

            // Récupérer les détails des produits
            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id_Product))
                .ToListAsync();

            if (products == null || products.Count == 0)
            {
                throw new Exception("Produits non trouvés.");
            }

            // Créer une liste de ProductWithCartInfoDTO
            var result = from cp in cartProducts
                         join p in products on cp.ProductId_Product equals p.Id_Product
                         select new ProductWithCartProductsDTO
                         {
                             Id_Product = p.Id_Product,
                             Name = p.Name,
                             Description = p.Description,
                             Price = p.Price,
                             Stock_Available = p.Stock_Available,
                             Quantity = cp.Quantity,
                             Amount = cp.Amount
                         };

            return result.ToList();
        }

        public async Task UpdateProductFromCartAsync(int Id_Product, int Id_User, int newQuantity, decimal newAmount)
        {
            // Récupérer le panier de l'utilisateur
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.UserId_User == Id_User);

            if (cart == null)
            {
                throw new Exception("Panier non trouvé.");
            }

            // Récupérer le produit du panier
            var Product = await _context.CartProducts.FirstOrDefaultAsync(p => p.CartsId_Cart == cart.Id_Cart && p.ProductId_Product == Id_Product);

            if (Product == null)
            {
                throw new Exception("Produit non trouvé dans le panier.");
            }

            //explication : j'enleve la somme du produit pour reset la somme a 0 et la recalculer après
            //*1 exemple : prix_Produit = 25 et quantité = 2 -> somme_produit = 50
            //autre_produit = 50 et quantité = 1 -> somme_autre_produit = 50
            //total_panier = 100 -> 100 - 50 (somme_produit) = 50
            //nouvelle_quantité_produit = 1 -> 25 * 1 = 25
            //total_panier = 50 + 25 = 75
            //explication du superProf pour les dev Dasher 😎

            //enlever la somme du produit du total du panier 
            cart.Total -= Product.Amount;

            //mettre à jour les informations du produit
            Product.Quantity = newQuantity;
            Product.Amount = newAmount;

            //mettre à jour le total du panier avec la nouvelle somme du produit
            cart.Total += Product.Amount;

            // Si la quantité est de 0, supprimer le produit du panier
            if (Product.Quantity == 0)
            {
                _context.CartProducts.Remove(Product);
            }

            await _context.SaveChangesAsync();
        }

        public async Task RemoveCartAsync(int Id_Product, int Id_User)
        {
            // Récupérer le panier de l'utilisateur
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.UserId_User == Id_User);

            if (cart == null)
            {
                throw new Exception("Panier non trouvé.");
            }

            // Récupérer le produit du panier
            var Product = await _context.CartProducts.FirstOrDefaultAsync(p => p.CartsId_Cart == cart.Id_Cart && p.ProductId_Product == Id_Product);

            if (Product == null)
            {
                throw new Exception("Produit non trouvé dans le panier.");
            }

            _context.CartProducts.Remove(Product);
            _context.Carts.Remove(cart);

            await _context.SaveChangesAsync();
        }
    }
}
