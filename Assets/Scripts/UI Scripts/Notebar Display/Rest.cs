using System;

public struct Rest : IEquatable<Rest>
{
    public int duration;

    public Rest(WeaponType weaponType)
    {
        this.duration = 1 << (4 - (int)weaponType);
    }
    public bool Equals(Rest other)
    {
        return this.duration == other.duration;
    }

    public override bool Equals(object obj)
    {
        return obj is Rest other && this.Equals(other);
    }

    public override int GetHashCode()
    {
        return this.duration;
    }

    public static bool operator ==(Rest left, Rest right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Rest left, Rest right)
    {
        return !left.Equals(right);
    }

    public static Rest Sentinel => new Rest {duration = -1,};
}