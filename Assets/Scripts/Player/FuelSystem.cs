using UnityEngine;
using System;

public class FuelSystem : MonoBehaviour
{
    [SerializeField] private float maxFuel = 100f;
    [SerializeField] private float fuelCostPerThrust = 1f;

    public float CurrentFuel { get; private set; }
    public float MaxFuel => maxFuel;
    public bool IsEmpty => CurrentFuel <= 0f;

    public event Action<float, float> OnFuelChanged;
    public event Action OnFuelEmpty;

    void Awake()
    {
        CurrentFuel = maxFuel;
    }

    public bool TryConsumeFuel(float amount)
    {
        if (CurrentFuel <= 0f) return false;

        CurrentFuel = Mathf.Max(0f, CurrentFuel - amount);
        OnFuelChanged?.Invoke(CurrentFuel, maxFuel);

        if (CurrentFuel <= 0f)
            OnFuelEmpty?.Invoke();

        return true;
    }

    public void SetMaxFuel(float value)
    {
        maxFuel = value;
        CurrentFuel = value;
        OnFuelChanged?.Invoke(CurrentFuel, maxFuel);
    }

    public float GetFuelCostPerThrust() => fuelCostPerThrust;
}
