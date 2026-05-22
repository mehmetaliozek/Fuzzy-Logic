using System;
using System.Collections.Generic;

public class EventBus
{
    private readonly Dictionary<Enum, Dictionary<ISubcriber, Action>> _voidEventsWithId = new();
    private readonly Dictionary<Enum, Dictionary<ISubcriber, Delegate>> _paramEventsWithId = new();

    public void Subscribe(Enum key, Action action, ISubcriber subcriber)
    {
        if (subcriber == null)
        {
            throw new ArgumentException("Subscribe method requires a non-empty 'id'.");
        }

        if (!_voidEventsWithId.ContainsKey(key))
            _voidEventsWithId[key] = new Dictionary<ISubcriber, Action>();

        if (_voidEventsWithId[key].ContainsKey(subcriber))
            _voidEventsWithId[key][subcriber] += action;
        else
            _voidEventsWithId[key][subcriber] = action;
    }

    public void Unsubscribe(Enum key, Action action, ISubcriber subcriber)
    {
        if (subcriber == null)
        {
            throw new ArgumentException("Unsubscribe method requires a non-empty 'id'.");
        }

        if (_voidEventsWithId.TryGetValue(key, out var idActions) && idActions.ContainsKey(subcriber))
        {
            idActions[subcriber] -= action;
            if (idActions[subcriber] == null)
            {
                idActions.Remove(subcriber);
            }
        }
    }

    public void Fire(Enum key, ISubcriber subcriber)
    {
        if (_voidEventsWithId.TryGetValue(key, out var idActions))
        {
            if (subcriber == null)
            {
                foreach (var kvp in idActions)
                {
                    kvp.Value?.Invoke();
                }
            }
            else
            {
                if (idActions.TryGetValue(subcriber, out var action))
                {
                    action?.Invoke();
                }
            }
        }
    }

    public void Subscribe<T>(Enum key, Action<T> action, ISubcriber subcriber)
    {
        if (subcriber == null)
        {
            throw new ArgumentException("Subscribe method requires a non-empty 'id'.");
        }

        if (!_paramEventsWithId.ContainsKey(key))
            _paramEventsWithId[key] = new Dictionary<ISubcriber, Delegate>();

        if (_paramEventsWithId[key].TryGetValue(subcriber, out var existing))
            _paramEventsWithId[key][subcriber] = Delegate.Combine(existing, action);
        else
            _paramEventsWithId[key][subcriber] = action;
    }

    public void Unsubscribe<T>(Enum key, Action<T> action, ISubcriber subcriber)
    {
        if (subcriber == null)
        {
            throw new ArgumentException("Unsubscribe method requires a non-empty 'id'.");
        }

        if (_paramEventsWithId.TryGetValue(key, out var idActions) && idActions.TryGetValue(subcriber, out var existing))
        {
            _paramEventsWithId[key][subcriber] = Delegate.Remove(existing, action);
            if (_paramEventsWithId[key][subcriber] == null)
            {
                idActions.Remove(subcriber);
            }
        }
    }

    public void Fire<T>(Enum key, T data, ISubcriber subcriber)
    {
        if (_paramEventsWithId.TryGetValue(key, out var idActions))
        {
            if (subcriber == null)
            {
                foreach (var kvp in idActions)
                {
                    if (kvp.Value is Action<T> actionWithId)
                    {
                        actionWithId.Invoke(data);
                    }
                }
            }
            else
            {
                if (idActions.TryGetValue(subcriber, out var del) && del is Action<T> action)
                {
                    action.Invoke(data);
                }
            }
        }
    }
}