namespace UserService.Domain.Models;

public class DiabetesCondition : DomainEntity<Guid>
{
    public Guid PatientProfileId { get; set; }
    public DiabetesType DiabetesType { get; set; }

    // Tuýp 1
    public InsulinInjectionFrequencyType? InsulinFrequency { get; set; } // Tần suất tiêm Insulin

    // Tuýp 2
    public TreatmentMethodType? Type2TreatmentMethod { get; set; } // Phân loại đang điều trị
    public ControlLevelType? ControlLevel { get; set; } // Kiểm soát hbA1c

    // Biến chứng chung
    public bool HasComplications { get; set; }
    public List<ComplicationType> Complications { get; set; } = [];
    public string? OtherComplicationDescription { get; set; }

    // Hành vi sức khỏe lâu dài
    public ExerciseFrequencyType? ExerciseFrequency { get; set; }
    public EatingHabitType? EatingHabit { get; set; }
    public bool? UsesAlcoholOrTobacco { get; set; }
}
