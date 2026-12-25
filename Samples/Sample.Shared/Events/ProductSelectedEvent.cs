namespace Sample.Shared.Events
{
    /// <summary>Published when a product row is clicked; the detail pane listens (master/detail).</summary>
    public class ProductSelectedEvent : Palermo.BlazorMvc.IUiBusEvent
    {
        public ProductSelectedEvent(Models.Product product) { Product = product; }
        public Models.Product Product { get; }
    }
}
