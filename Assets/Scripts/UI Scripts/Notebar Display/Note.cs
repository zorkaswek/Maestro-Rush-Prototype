using UnityEngine;
using System;

public struct Note : IEquatable<Note>
{
    public int duration;
    public int pitch;

    public Note (WeaponType weaponType, int pitch)
    {
        this.duration = 1 << (4 - (int)weaponType);
        this.pitch = pitch;
    }

    public bool Equals(Note other)
    {
        return this.duration == other.duration && this.pitch == other.pitch;
    }

    public override bool Equals(object obj)
    {
        return obj is Note other && this.Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(this.duration, this.pitch);
    }

    public static bool operator ==(Note left, Note right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Note left, Note right)
    {
        return !left.Equals(right);
    }

    public static Note Sentinel => new Note {duration = -1,  pitch = -1,};
}
