namespace UserService.Domain.ValueObjects;

public sealed class BloodGlucoseSchedule : ValueObject
{
    public bool MorningBefore { get; }
    public bool MorningAfter { get; }
    public bool NoonBefore { get; }
    public bool NoonAfter { get; }
    public bool AfternoonBefore { get; }
    public bool AfternoonAfter { get; }
    public bool BeforeSleep { get; }

    public BloodGlucoseSchedule(
        bool morningBefore,
        bool morningAfter,
        bool noonBefore,
        bool noonAfter,
        bool afternoonBefore,
        bool afternoonAfter,
        bool beforeSleep)
    {
        MorningBefore = morningBefore;
        MorningAfter = morningAfter;
        NoonBefore = noonBefore;
        NoonAfter = noonAfter;
        AfternoonBefore = afternoonBefore;
        AfternoonAfter = afternoonAfter;
        BeforeSleep = beforeSleep;
    }

    public static BloodGlucoseSchedule Of(bool morningBefore,
        bool morningAfter,
        bool noonBefore,
        bool noonAfter,
        bool afternoonBefore,
        bool afternoonAfter,
        bool beforeSleep)
    {
        var schedule = new BloodGlucoseSchedule
             (morningBefore, morningAfter, noonBefore, noonAfter, afternoonBefore, afternoonAfter, beforeSleep);

        return schedule;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return MorningBefore;
        yield return MorningAfter;
        yield return NoonBefore;
        yield return NoonAfter;
        yield return AfternoonBefore;
        yield return AfternoonAfter;
        yield return BeforeSleep;
    }
}
