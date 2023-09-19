namespace SelfService.Domain.Enum.EMS
{
    public enum PlanType
    {
        Rotation,
        Swapping
    }

    public enum RotationPeriodType
    {
        Long,
        Short
    }

    public enum EmployeesToBeRotatedType
    {
        Auto,
        Upload
    }

    public enum EmployeesToBeRotatedSpecification
    {
        All,
        Location,
        Grade,
        JobTitle
    }
}
