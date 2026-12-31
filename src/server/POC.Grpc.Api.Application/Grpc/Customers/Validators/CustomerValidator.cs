using Google.Protobuf.WellKnownTypes;
using POC.Grpc.Client.Lib.Protos.Customers.Services;

namespace POC.Grpc.Api.Application.Grpc.Customers.Validators;

public static class CustomerValidator
{
    private const int MIN_NAME_LENGTH = 15;
    private const int MAX_NAME_LENGTH = 100;
    private const int MAX_NANOS = 999_999_999;
    private const int MAX_UTC_OFFSET_HOURS = 14;

    private static readonly long _minBirthSeconds = DateTime.SpecifyKind(DateTime.MinValue, DateTimeKind.Utc).ToTimestamp().Seconds;

    public static IReadOnlyList<string> Validate(this Customer customer)
    {
        string[] errors = [
            ValidateName(customer.Name),
            ValidateBirth(customer.Birth),
            ValidateGender(customer.Gender),
            ValidateCashBalance(customer.CashBalance)
        ];
        return [.. errors.Where(error => error != null)];
    }

    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return "Name is required.";

        if (name.Length < MIN_NAME_LENGTH)
            return $"Name must be at least {MIN_NAME_LENGTH} characters long.";

        if (name.Length > MAX_NAME_LENGTH)
            return $"Name must not exceed {MAX_NAME_LENGTH} characters.";

        return null;
    }

    private static string ValidateBirth(Timestamp birth)
    {
        if (birth == null)
            return "Birth date is required.";

        if (birth.Seconds < _minBirthSeconds || birth.Nanos is < 0 or > MAX_NANOS)
            return "Birth date is invalid.";

        var todayInMostAdvancedTimeZone = DateTime.UtcNow.AddHours(MAX_UTC_OFFSET_HOURS).ToTimestamp();

        if (birth.Seconds > todayInMostAdvancedTimeZone.Seconds)
            return "Birth date cannot be greater than today's date.";

        return null;
    }

    private static string ValidateGender(Gender gender)
    {
        if (gender == Gender.Unknown || !System.Enum.IsDefined(gender))
            return "Gender is required.";

        return null;
    }

    private static string ValidateCashBalance(double cashBalance)
    {
        if (!double.IsFinite(cashBalance))
            return "Cash balance is invalid.";

        return null;
    }
}
