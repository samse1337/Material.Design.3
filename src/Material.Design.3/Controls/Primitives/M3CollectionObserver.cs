using System;
using System.Collections.Specialized;

namespace MaterialDesign3.Controls;

/// <summary>
/// Lightweight lifecycle-safe observer for <see cref="INotifyCollectionChanged"/> sources,
/// supporting clean detach/reattach across visual tree transitions.
/// </summary>
internal sealed class M3CollectionObserver
{
    private readonly Action _onChanged;
    private INotifyCollectionChanged? _subscribed;
    private INotifyCollectionChanged? _source;

    public M3CollectionObserver(Action onChanged)
    {
        _onChanged = onChanged;
    }

    public void Attach(object? source)
    {
        var next = source as INotifyCollectionChanged;
        if (ReferenceEquals(_source, next) && ReferenceEquals(_subscribed, next))
            return;

        Unsubscribe();
        _source = next;
        Subscribe();
    }

    public void Reattach()
    {
        if (!ReferenceEquals(_subscribed, _source))
            Subscribe();
    }

    public void Detach() => Unsubscribe();

    private void Subscribe()
    {
        if (_source is null)
            return;
        _source.CollectionChanged += OnCollectionChanged;
        _subscribed = _source;
    }

    private void Unsubscribe()
    {
        if (_subscribed is null)
            return;
        _subscribed.CollectionChanged -= OnCollectionChanged;
        _subscribed = null;
    }

    private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => _onChanged();
}
