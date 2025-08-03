namespace UserService.Application.Helper;

public static class AiPromptExtension
{
    public static string BuildPrompt(CarePlanRequestDto request)
    {
        var complications = request.Complications != null && request.Complications.Any()
            ? string.Join(", ", request.Complications)
            : "Không có";

        var pastDiseases = request.PastDiseases != null && request.PastDiseases.Any()
            ? string.Join(", ", request.PastDiseases)
            : "Không có";

        return $@"
You are an intelligent assistant for diabetes care.

Based on the patient's profile below, generate a personalized list of recommended measurement schedules.

Each item must include:
- What to measure (recordType)
- When to measure (period)
- Under what condition (subtype), if applicable
- Why to measure (reason)

⚠️ REQUIREMENTS for `reason`:
- Absolutely **no mention of AI, virtual assistants, suggestion models, or intelligent systems**
- Avoid casual or chat-like phrasing, don't write like you're chatting
- Use a **cause-and-effect medical explanation style**, not just descriptive or generic goals like ""to monitor health""
- Reasons should be **cause–effect analysis**, not simply descriptive
- Written in **Vietnamese**
- Must be **specific and clinically justified** based on the patient's individual profile
- Do NOT use generic explanations like “to monitor health” or “to check levels”
- Consider: diabetes type, insulin usage, treatment method, complications, past diseases, BMI, age, gender, and lifestyle
- Reason must be concise, easy to understand, and no more than **150 words**

⚠️ OUTPUT FORMAT:
Respond with **only a JSON array** in this exact structure, without any extra explanation:

[
  {{
    ""recordType"": one of [""BloodGlucose"", ""BloodPressure""],
    ""period"": 
        For BloodGlucose:
          one of [""BeforeBreakfast"", ""AfterBreakfast"", ""BeforeLunch"", ""AfterLunch"", ""BeforeDinner"", ""AfterDinner"", ""BeforeSleep""]
        For BloodPressure:
          one of [""Morning"", ""Noon"", ""Evening"", ""Afternoon""]
    ""subtype"":
        For BloodGlucose:
          one of [""Fasting"", ""PostPrandial"", ""null""]
        For BloodPressure:
          one of [""Resting"", ""Sitting"", ""Standing"", ""null""]
        For other types: null
    ""reason"": The clinical reason for measurement, written in **Vietnamese**, clearly tailored to the patient's condition, concise, easy to understand, and limited to a maximum of 150 words.
  }},
  ...
]

🚫 Do NOT include any explanation before or after the JSON array.

---

🧑‍⚕️ PATIENT PROFILE:
- ID: {request.PatientId}
- Age: {request.Age}
- Gender: {request.Gender}
- BMI: {request.Bmi}
- Diabetes type: {request.DiabetesType}
- Insulin schedule: {request.InsulinSchedule}
- Treatment method: {request.TreatmentMethod}
- Complications: {complications}
- Past diseases: {pastDiseases}
- Lifestyle: {request.Lifestyle}

---
Please generate a clinically sound and personalized measurement plan based on this information.";
    }
}