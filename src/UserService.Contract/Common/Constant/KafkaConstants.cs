namespace UserService.Contract.Common.Constant;

public static class KafkaConstants
{
    public const string PatientChangedTopic = "patient-changed";
    public const string UserServicePatientConsumerGroup = "user_service-patient_group";

    public const string HospitalChangedTopic = "hospital-changed";
    public const string UserServiceHospitalConsumerGroup = "user_service-hospital_group";
}
