namespace UserService.Domain.ValueObjects;

public class DiagnosisInfo : ValueObject
{
    public int? Year { get; private set; }
    public DiagnosisRecencyType DiagnosisRecency { get; private set; }
    
    private DiagnosisInfo() { }

    public DiagnosisInfo(DiagnosisRecencyType diagnosisRecency, int? year)
    {
        DiagnosisRecency = diagnosisRecency;
        Year = year;
    }

    public static DiagnosisInfo Of(DiagnosisRecencyType diagnosisRecency, int? year)
    {
        return new DiagnosisInfo(diagnosisRecency, year);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Year;
        yield return DiagnosisRecency;
    }
}
