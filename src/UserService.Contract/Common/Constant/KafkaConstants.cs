namespace UserService.Contract.Common.Constant;

public static class KafkaConstants
{
    public const string PatientTopic = "patient_topic";
    public const string UserServicePatientConsumerGroup = "user_service-patient_group1";

    public const string HospitalTopic = "hospital_topic";
    public const string UserServiceHospitalConsumerGroup = "user_service-hospital_group";

    public const string UserTopic = "user_topic";
}