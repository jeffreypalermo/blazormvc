namespace Palermo.BlazorMvc
{
    /// <summary>
    /// A lightweight publish/subscribe bus for UI events within a Blazor circuit.
    /// Controllers and views register automatically (via <see cref="MvcComponentBase"/>)
    /// and can publish events that other components handle by implementing
    /// <see cref="IListener{T}"/>.
    /// </summary>
    /// <remarks>
    /// Register the bus in dependency injection before using BlazorMvc components:
    /// <code>
    /// builder.Services.AddSingleton&lt;IUiBus, MvcBus&gt;();
    /// </code>
    /// The default <see cref="MvcBus"/> implementation is not thread safe and is
    /// designed for the single-threaded Blazor synchronization context of a circuit.
    /// </remarks>
    public interface IUiBus
    {
        /// <summary>Registers a listener so it receives matching events.</summary>
        /// <param name="listener">The listener to register. Null is ignored.</param>
        void Register(IListener? listener);

        /// <summary>Unregisters a listener so it stops receiving events.</summary>
        /// <param name="listener">The listener to remove.</param>
        void UnRegister(IListener? listener);

        /// <summary>Returns a snapshot of all currently registered listeners for event type <typeparamref name="T"/>.</summary>
        /// <typeparam name="T">The event type to query.</typeparam>
        IListener<T>[] GetListeners<T>() where T : IUiBusEvent;

        /// <summary>Broadcasts an event to every registered listener of type <typeparamref name="T"/>.</summary>
        /// <typeparam name="T">The event type.</typeparam>
        /// <param name="notification">The event instance to broadcast.</param>
        /// <remarks>
        /// Listeners that unregister themselves while being notified are skipped.
        /// </remarks>
        void Notify<T>(T notification) where T : IUiBusEvent;

        /// <summary>Removes all registered listeners. Mainly useful for testing.</summary>
        void UnRegisterAll();
    }
}