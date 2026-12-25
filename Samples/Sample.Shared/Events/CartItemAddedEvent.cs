namespace Sample.Shared.Events
{
    /// <summary>Published when something is added to the cart; the cart badge listens.</summary>
    public class CartItemAddedEvent : Palermo.BlazorMvc.IUiBusEvent
    {
        public CartItemAddedEvent(Models.Product product, int quantity) { Product = product; Quantity = quantity; }
        public Models.Product Product { get; }
        public int Quantity { get; }
    }
}
