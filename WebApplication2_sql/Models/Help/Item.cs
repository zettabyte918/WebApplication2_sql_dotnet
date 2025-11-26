namespace WebApplication2_sql.Models.Help
{
    public class Item
    {
        public int quantite { get; set; } = 1;

        private Product _product;
        public Product Prod
        {
            get => _product;
            set => _product = value;
        }

        public string Description => _product?.Name ?? string.Empty;
        public float UnitPrice => _product?.Price ?? 0f;
        public int categoryId => _product?.CategoryId ?? 0;
        public Category category => _product?.Category;
        public float TotalPrice => (_product?.Price ?? 0f) * quantite;

        public Item(Product p)
        {
            Prod = p ?? throw new ArgumentNullException(nameof(p));
        }

        public bool Equals(Item item)
        {
            if (item?.Prod == null || this.Prod == null) return false;
            return item.Prod.ProductId == this.Prod.ProductId;
        }
    }
}
