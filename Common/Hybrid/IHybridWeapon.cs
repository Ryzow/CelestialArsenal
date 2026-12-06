namespace CelestialArsenal.Common.Hybrid
{
    // Senjata hybrid yang mengubah seberapa banyak Celestial Energy yang didapat per hit
    // (senjata berat > 1, senjata cepat < 1).
    public interface IHybridWeapon
    {
        float EnergyMultiplier { get; }
    }
}
