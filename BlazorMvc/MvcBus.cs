using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace Palermo.BlazorMvc
{
    /// <summary>
    /// Default <see cref="IUiBus"/> implementation: an in-memory set of listeners
    /// with type-based event dispatch. One instance per Blazor circuit is typical
    /// (register as scoped or singleton in dependency injection).
    /// </summary>
    /// <remarks>
    /// Not thread safe: designed for Blazor's per-circuit synchronization context.
    /// <see cref="Notify{T}"/> iterates over a snapshot, so listeners may safely
    /// unregister (or register) other listeners while being notified; listeners
    /// that unregistered during the current notification are skipped.
    /// </remarks>
    public class MvcBus : IUiBus
    {
        private bool _disposed;
        private readonly ISet<IListener> _listeners = new HashSet<IListener>();
        private readonly ILogger<MvcBus> _logger;

        /// <summary>Creates the bus with the given logger.</summary>
        /// <param name="logger">Logger used for bus diagnostics.</param>
        public MvcBus(ILogger<MvcBus> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <inheritdoc/>
        public void Register(IListener? listener)
        {
            if (listener == null) return;
            _logger.LogDebug("Listener registering: {Identifier}", GetObjectIdentifier(listener));
            _listeners.Add(listener);
        }

        /// <inheritdoc/>
        public void UnRegister(IListener? listener)
        {
            if (listener == null) return;
            _logger.LogDebug("Listener unregistering: {Identifier}", GetObjectIdentifier(listener));
            _listeners.Remove(listener);
        }

        /// <inheritdoc/>
        public IListener<T>[] GetListeners<T>() where T : IUiBusEvent
        {
            return _listeners.OfType<IListener<T>>().ToArray();
        }

        /// <inheritdoc/>
        public void Notify<T>(T notification) where T : IUiBusEvent
        {
            if (notification == null) throw new ArgumentNullException(nameof(notification));

            IListener<T>[] listeners = GetListeners<T>();
            _logger.LogInformation("Notifying {ListenerCount} of {TotalCount} listeners with {EventName} on bus {BusId}",
                listeners.Length, _listeners.Count, typeof(T).Name, GetHashCode());

            foreach (IListener<T> listener in listeners)
            {
                // Skip listeners that unregistered themselves during this notification.
                if (!_listeners.Contains(listener)) continue;
                _logger.LogInformation("Notifying: {Identifier} with {EventName}",
                    GetObjectIdentifier(listener), typeof(T).Name);
                listener.Handle(notification);
            }
        }

        /// <inheritdoc/>
        public void UnRegisterAll()
        {
            _listeners.Clear();
        }

        private static string GetObjectIdentifier(object obj)
        {
            return $"{obj.GetType().Name}-{obj.GetHashCode()}";
        }

        /// <summary>Releases all resources used by the bus.</summary>
        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) { return; }
            if (disposing)
            {
                UnRegisterAll();
            }
            _disposed = true;
        }

        /// <summary>Unregisters all listeners and marks the bus disposed.</summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}