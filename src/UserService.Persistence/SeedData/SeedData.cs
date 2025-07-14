using System.Drawing;
using UserService.Contract.Helpers;
using UserService.Domain.ValueObjects;
using Image = UserService.Domain.ValueObjects.Image;

namespace UserService.Persistence.SeedData;

public static class SeedData
{
    public static void Seed(ApplicationDbContext context, IConfiguration configuration)
    {
        var moderatorId = new UuidV7().Value;
        var moderatorGuidId = Guid.Parse("83f040ab-1d35-42a1-b081-0df2b660eba6");
        var adminId = new UuidV7().Value;
        var adminGuidId = Guid.Parse("0f51cb9e-ec33-47e0-9af1-34a1182fe56d");
        var hospitalId = new UuidV7().Value;
        var hospitalStaffId = new UuidV7().Value;
        var hospitalStaffGuidId = Guid.Parse("785d54e6-92f6-4d06-9271-d2509a2c1e80");
        var doctorId = new UuidV7().Value;
        var doctorGuidId = Guid.Parse("9554b171-acdc-42c3-8dec-5d3aba44ca99");
        var patientId = new UuidV7().Value;
        var patientGuidId = Guid.Parse("83cc8e98-9a98-4c4b-93bd-fe6d2dc7f99c");
        var template1Id = Guid.NewGuid();
        var template2Id = Guid.NewGuid();
        var template1 = CarePlanMeasurementTemplate.CreateEmpty();
        var template2 = CarePlanMeasurementTemplate.CreateEmpty();
        var instance1Id = Guid.NewGuid();
        var instance2Id = Guid.NewGuid();

        if (!context.UserInfos.Any())
        {
            context.UserInfos.AddRange(
                UserInfo.Create(moderatorGuidId, "moderator@diabetesdoctor.com", null,
                    Image.Of("professional-service-manager-vector-bicolor-icon-image_1322553-61939_wfhrfn",
                        "https://res.cloudinary.com/dc4eascme/image/upload/v1750172946/diabetesdoctor/professional-service-manager-vector-bicolor-icon-image_1322553-61939_wfhrfn.avif"),
                    FullName.Create("viên", "trị", "Quản"), DateTime.UtcNow.AddYears(-30), GenderType.Male,
                    RoleType.Moderator),
                UserInfo.Create(adminGuidId, "admin@diabetesdoctor.com", null,
                    Image.Of("admin_person_user_man_2839_tdcvdj",
                        "https://res.cloudinary.com/dc4eascme/image/upload/v1751550137/diabetesdoctor/admin_person_user_man_2839_tdcvdj.webp"),
                    FullName.Create("1", "", "Admin"), DateTime.UtcNow.AddYears(-30), GenderType.Male,
                    RoleType.SystemAdmin),
                UserInfo.Create(hospitalStaffGuidId, "nhanvienA@diabetesdoctor.com", null,
                    Image.Of("professional-service-manager-vector-bicolor-icon-image_1322553-61939_wfhrfn",
                        "https://res.cloudinary.com/dc4eascme/image/upload/v1750172946/diabetesdoctor/professional-service-manager-vector-bicolor-icon-image_1322553-61939_wfhrfn.avif"),
                    FullName.Create("A", "viên", "Nhân"), DateTime.UtcNow.AddYears(-30), GenderType.Male,
                    RoleType.HospitalStaff),
                UserInfo.Create(doctorGuidId, null, "0987654321",
                    Image.Of(
                        "vector-illustration-doctor-avatar-photo-doctor-fill-out-questionnaire-banner-set-more-doctor-health-medical-icon_469123-417_nvqosc",
                        "https://res.cloudinary.com/dc4eascme/image/upload/v1750172946/diabetesdoctor/vector-illustration-doctor-avatar-photo-doctor-fill-out-questionnaire-banner-set-more-doctor-health-medical-icon_469123-417_nvqosc.avif"),
                    FullName.Create("A", "sĩ", "Bác"), DateTime.UtcNow.AddYears(-30), GenderType.Male, RoleType.Doctor),
                UserInfo.Create(patientGuidId, null, "+84999999998",
                    Image.Of(
                        "1430453_lso7fr",
                        "https://res.cloudinary.com/dc4eascme/image/upload/v1752100066/diabetesdoctor/1430453_lso7fr.png"),
                    FullName.Create("Quý", "Đỗ Chung", "Nguyễn"), DateTime.UtcNow.AddYears(-30), GenderType.Male,
                    RoleType.Patient)
            );
        }

        if (!context.PatientProfiles.Any())
        {
            var patientProfile = PatientProfile.Create(patientId, patientGuidId, DiabetesType.Type1,
                DiagnosisInfo.Of(DiagnosisRecencyType.OVER_1_YEAR, 10), DiabetesCondition.Of(DiabetesType.Type1,
                    InsulinInjectionFrequencyType.OncePerDay, TreatmentMethodType.InsulinInjection,
                    ControlLevelType.GoodControl, true,
                    new List<ComplicationType> { ComplicationType.Eye, ComplicationType.Other }, "Không có",
                    ExerciseFrequencyType.None, EatingHabitType.Normal, false));
            var medicalHistories = new List<MedicalHistoryForDiabetesType>
            {
                MedicalHistoryForDiabetesType.HYPERTENSION,
                MedicalHistoryForDiabetesType.CHRONIC_LIVER_DISEASE,
                MedicalHistoryForDiabetesType.CARDIOVASCULAR_DISEASE,
                MedicalHistoryForDiabetesType.DYSPLIPIDEMIA
            };
            foreach (var medicalHistory in medicalHistories)
            {
                patientProfile.AddMedicalHistory(medicalHistory);
            }
            
            context.PatientProfiles.AddRange(patientProfile);
        }

        if (!context.HealthRecords.Any())
        {
            context.HealthRecords.AddRange(
                HealthRecord.Create(patientId, RecordType.Weight, WeightValue.Of(60, "kg"), DateTime.UtcNow.AddDays(-3)),
                HealthRecord.Create(patientId, RecordType.Weight, WeightValue.Of(61, "kg"), DateTime.UtcNow),
                HealthRecord.Create(patientId, RecordType.Height, HeightValue.Of(172.5, "cm"), DateTime.UtcNow)
            );
        }
        
        if (!context.CarePlanMeasurements.Any())
        {
            template1 = CarePlanMeasurementTemplate.Create(template1Id, patientId, RecordType.BloodGlucose, "buổi sáng",
                "nhanh", "Theo dõi mức đường huyết khi đói");
            template2 = CarePlanMeasurementTemplate.Create(template2Id, patientId, RecordType.BloodPressure, "trước khi ngủ",
                null, "Kiểm tra huyết áp hàng ngày trước khi ngủ");
            context.CarePlanMeasurements.AddRange(template1, template2);
        }
        
        if (!context.CarePlanMeasurementInstances.Any())
        {
            context.CarePlanMeasurementInstances.AddRange(
                CarePlanMeasurementInstance.Create(instance1Id, patientId, template1, DateTime.UtcNow.Date.AddHours(8)),
                CarePlanMeasurementInstance.Create(instance2Id, patientId, template2, DateTime.UtcNow.Date.AddHours(22))
            );
        }

        if (!context.ModeratorProfiles.Any())
        {
            context.ModeratorProfiles.AddRange(
                ModeratorProfile.Create(moderatorId, moderatorGuidId)
            );
        }

        if (!context.AdminProfiles.Any())
        {
            context.AdminProfiles.AddRange(
                AdminProfile.Create(adminId, adminGuidId));
        }

        if (!context.HospitalProfiles.Any())
        {
            context.HospitalProfiles.AddRange(
                HospitalProfile.Create(hospitalId, "Bệnh viện A", "benhvienA@diabetesdoctor.com", "0123123456",
                    "https://benhvienA.com", "Thu Duc District, Ho Chi Minh City",
                    "Bệnh viện A là cơ sở y tế hiện đại với đội ngũ y bác sĩ chuyên môn cao.",
                    Image.Of("1116_upfront_microhospital_BSW_n6a1ex",
                        "https://res.cloudinary.com/dc4eascme/image/upload/v1752342971/diabetesdoctor/1116_upfront_microhospital_BSW_n6a1ex.webp"),
                    adminId));
        }

        if (!context.HospitalStaffs.Any())
        {
            context.HospitalStaffs.AddRange(
                HospitalStaff.Create(hospitalStaffId, hospitalStaffGuidId, hospitalId, adminId));
        }

        if (!context.DoctorProfiles.Any())
        {
            context.DoctorProfiles.AddRange(
                DoctorProfile.CreateForSeedData(doctorId, doctorGuidId, hospitalId, hospitalStaffId, 10,
                    DoctorPositionType.Doctor,
                    "Bác sĩ A là chuyên gia trong lĩnh vực nội tiết, với hơn 10 năm kinh nghiệm điều trị các bệnh tiểu đường."));
        }

        if (!context.Medias.Any())
        {
            context.Medias.AddRange(
                Media.CreateForUserInfoForSeedData(new UuidV7().Value,
                    "professional-service-manager-vector-bicolor-icon-image_1322553-61939_wfhrfn",
                    "https://res.cloudinary.com/dc4eascme/image/upload/v1750172946/diabetesdoctor/professional-service-manager-vector-bicolor-icon-image_1322553-61939_wfhrfn.avif",
                    MediaType.Image, adminGuidId, moderatorGuidId),
                Media.CreateForUserInfoForSeedData(new UuidV7().Value,
                    "admin_person_user_man_2839_tdcvdj",
                    "https://res.cloudinary.com/dc4eascme/image/upload/v1751550137/diabetesdoctor/admin_person_user_man_2839_tdcvdj.webp",
                    MediaType.Image, adminGuidId, adminGuidId),
                Media.CreateForUserInfoForSeedData(new UuidV7().Value,
                    "professional-service-manager-vector-bicolor-icon-image_1322553-61939_wfhrfn",
                    "https://res.cloudinary.com/dc4eascme/image/upload/v1750172946/diabetesdoctor/professional-service-manager-vector-bicolor-icon-image_1322553-61939_wfhrfn.avif",
                    MediaType.Image, adminGuidId, hospitalStaffGuidId),
                Media.CreateForUserInfoForSeedData(new UuidV7().Value,
                    "vector-illustration-doctor-avatar-photo-doctor-fill-out-questionnaire-banner-set-more-doctor-health-medical-icon_469123-417_nvqosc",
                    "https://res.cloudinary.com/dc4eascme/image/upload/v1750172946/diabetesdoctor/vector-illustration-doctor-avatar-photo-doctor-fill-out-questionnaire-banner-set-more-doctor-health-medical-icon_469123-417_nvqosc.avif",
                    MediaType.Image, hospitalStaffGuidId, doctorGuidId),
                Media.CreateForDoctorForSeedData(new UuidV7().Value,
                    "1000_F_304453347_jLMpnPnZGKJDREdqg18lQszNOlAXjRkJ_wpnays",
                    "https://res.cloudinary.com/dc4eascme/image/upload/v1752342971/diabetesdoctor/1000_F_304453347_jLMpnPnZGKJDREdqg18lQszNOlAXjRkJ_wpnays.jpg",
                    MediaType.Image, hospitalStaffGuidId, doctorId),
                Media.CreateForDoctorForSeedData(new UuidV7().Value,
                    "ten-reasons-you-must-have-a-primary-care-doctor-1024x585_clv14g",
                    "https://res.cloudinary.com/dc4eascme/image/upload/v1752353270/diabetesdoctor/ten-reasons-you-must-have-a-primary-care-doctor-1024x585_clv14g.webp",
                    MediaType.Image, hospitalStaffGuidId, doctorId),
                Media.CreateForHospitalForSeedData(new UuidV7().Value,
                    "1116_upfront_microhospital_BSW_n6a1ex",
                    "https://res.cloudinary.com/dc4eascme/image/upload/v1752342971/diabetesdoctor/1116_upfront_microhospital_BSW_n6a1ex.webp",
                    MediaType.Image, adminGuidId, hospitalId),
                Media.CreateForHospitalForSeedData(new UuidV7().Value,
                    "sw_Hospital-patient-room-headwall-designed-by-white-HIMACS-solid-surface-material-1024x724_yhdbaf",
                    "https://res.cloudinary.com/dc4eascme/image/upload/v1752342971/diabetesdoctor/sw_Hospital-patient-room-headwall-designed-by-white-HIMACS-solid-surface-material-1024x724_yhdbaf.jpg",
                    MediaType.Image, adminGuidId, hospitalId),
                Media.CreateForHospitalForSeedData(new UuidV7().Value,
                    "ooking-ahead-the-outlook-for-australias-private-hospitals_x8fzws",
                    "https://res.cloudinary.com/dc4eascme/image/upload/v1752342972/diabetesdoctor/ooking-ahead-the-outlook-for-australias-private-hospitals_x8fzws.jpg",
                    MediaType.Image, adminGuidId, hospitalId));
        }

        context.SaveChanges();
    }
}