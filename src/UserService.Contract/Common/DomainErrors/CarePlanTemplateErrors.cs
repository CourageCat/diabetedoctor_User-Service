using UserService.Contract.Common.Messages;

namespace UserService.Contract.Common.DomainErrors;

public static class CarePlanTemplateErrors
{
    public static readonly Error DuplicatedCarePlanTemplate = Error.Conflict(CarePlanTemplateMessages.DuplicatedCarePlanTemplate.GetMessage().Code,
        CarePlanTemplateMessages.DuplicatedCarePlanTemplate.GetMessage().Message);
    public static readonly Error CarePlanTemplateNotExist = Error.NotFound(CarePlanTemplateMessages.CarePlanTemplateNotExist.GetMessage().Code,
        CarePlanTemplateMessages.CarePlanTemplateNotExist.GetMessage().Message);
    public static readonly Error CarePlanTemplateNotBelongToPatient = Error.NotFound(CarePlanTemplateMessages.CarePlanTemplateNotBelongToPatient.GetMessage().Code,
        CarePlanTemplateMessages.CarePlanTemplateNotBelongToPatient.GetMessage().Message);
}