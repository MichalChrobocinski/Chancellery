namespace Chancellery.Domain;

public class Stockpile
{
    private int[] _resources = new int[4];

    private readonly int[] _capacities = new int[4];

    public Stockpile(int Maxfood, int Maxwood, int Maxstone, int Maxiron)
    {
        _capacities[(int)ResourceType.Food] = Maxfood;
        _capacities[(int)ResourceType.Wood] = Maxwood;
        _capacities[(int)ResourceType.Stone] = Maxstone;
        _capacities[(int)ResourceType.Iron] = Maxiron;
    }

    private static void ValidateResourceType(ResourceType resourceType)
{
    if (!Enum.IsDefined(resourceType))
    {
        throw new ArgumentOutOfRangeException(nameof(resourceType));
    }
}

    public void SetCapacity(ResourceType resourceType, int capacity)
    {
        ValidateResourceType(resourceType);
        ArgumentOutOfRangeException.ThrowIfNegative(capacity, nameof(capacity));

        _capacities[(int)resourceType] = capacity;

        if (_resources[(int)resourceType] > capacity)
        {
            _resources[(int)resourceType] = capacity;
        }
    }

    public int GetResourceAmount(ResourceType resourceType)
    {
        ValidateResourceType(resourceType);

        return _resources[(int)resourceType];
        
    }

    public int GetMaxResourceAmount(ResourceType resourceType)
    {
        ValidateResourceType(resourceType);

        return _capacities[(int)resourceType];
    }

    public void AddResource(ResourceType resourceType, int amount)
    {
        ValidateResourceType(resourceType);
        
        ArgumentOutOfRangeException.ThrowIfNegative(amount, nameof(amount));

        int currentAmount = _resources[(int)resourceType];
        int maxAmount = _capacities[(int)resourceType];

        if (currentAmount + amount > maxAmount)
        {
            _resources[(int)resourceType] = maxAmount;
        }
        else
        {
            _resources[(int)resourceType] += amount;
        }
    }

    public void RemoveResource(ResourceType resourceType, int amount)
    {
        ValidateResourceType(resourceType);
        ArgumentOutOfRangeException.ThrowIfNegative(amount, nameof(amount));

        int currentAmount = GetResourceAmount(resourceType);

        if (currentAmount - amount < 0)
        {
            throw new InvalidOperationException($"Cannot remove {amount} of {resourceType} from stockpile. Current amount: {currentAmount}");
        }

        _resources[(int)resourceType] -= amount;
        
    }

    public bool IsFull(ResourceType resourceType)
    {
        ValidateResourceType(resourceType);

        return _resources[(int)resourceType] >= _capacities[(int)resourceType];
    }

    public int SumResources => _resources.Sum();
    
}