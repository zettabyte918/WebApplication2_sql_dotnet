namespace WebApplication2_sql.Models.Help
{
    public class ListeCart
    {
        public List<Item> Items { get; private set; }
        public static readonly ListeCart Instance;
        static ListeCart()
        {
            Instance = new ListeCart();
            Instance.Items = new List<Item>();
        }
        protected ListeCart() { }
        public void AddItem(Product prod)
        {
            if (prod == null) return; // or throw new ArgumentNullException(nameof(prod));

            foreach (var a in Items)
            {
                if (a?.Prod != null && a.Prod.ProductId == prod.ProductId)
                {
                    a.quantite++;
                    return;
                }
            }

            var newItem = new Item(prod) { quantite = 1 };
            Items.Add(newItem);
        }
        public void setToNUll()
        { }
        public void SetLessOneItem(Product prod)
        {
            if (prod == null) return;
            foreach (var a in Items)
            {
                if (a?.Prod != null && a.Prod.ProductId == prod.ProductId)
                {
                    if (a.quantite <= 1)
                    {
                        RemoveItem(a.Prod);
                    }
                    else
                    {
                        a.quantite--;
                    }
                    return;
                }
            }
        }
        public void SetItemQuantity(Product prod, int quantity)
        {
            if (quantity == 0)
            {
                RemoveItem(prod);
                return;
            }
            foreach (Item a in Items)
            {
                if (a.Prod.ProductId == prod.ProductId)
                {
                    a.quantite = quantity;
                    return;
                }
            }
        }

        public void RemoveItem(Product prod)
        {
            if (prod == null) return;
            Item t = null;
            foreach (var a in Items)
            {
                if (a?.Prod != null && a.Prod.ProductId == prod.ProductId)
                {
                    t = a;
                    break;
                }
            }
            if (t != null) Items.Remove(t);
        }
        public float GetSubTotal()
        {
            float subTotal = 0;
            foreach (var i in Items)
            {
                if (i?.Prod != null) subTotal += i.TotalPrice;
            }
            return subTotal;
        }
    }
}