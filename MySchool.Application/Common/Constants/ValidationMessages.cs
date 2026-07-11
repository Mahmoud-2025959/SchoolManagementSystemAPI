namespace MySchool.Application.Common.Constants;

public static class ValidationMessages
{
    public const string IdRequired = "Id is required.";
    public const string NameRequired = "Name is required.";
    public const string NameMaxLength = "Name must not exceed 200 characters.";
    public const string EmailRequired = "Email is required.";
    public const string ValidEmailRequired = "A valid email address is required.";
    public const string PasswordRequired = "Password is required.";
    public const string PasswordMinLength = "Password must be at least 6 characters long.";
    public const string ConfirmPasswordRequired = "Confirm password is required.";
    public const string PasswordsNotMatch = "Passwords do not match.";
    public const string PhoneNumberRequired = "Phone number is required.";
    public const string PhoneNumberMaxLength = "Phone number must not exceed 15 characters.";
    public const string TitleRequired = "Title is required.";
    public const string TitleMaxLength = "Title must not exceed 200 characters.";
    public const string ContentRequired = "Content is required.";
    public const string DescriptionMaxLength = "Description must not exceed 500 characters.";
    public const string ClassRoomIdRequired = "Class room ID is required.";
    public const string StudentIdRequired = "Student ID is required.";
    public const string SubjectIdRequired = "Subject ID is required.";
    public const string TeacherIdRequired = "Teacher ID is required.";
    public const string GenderRequired = "Gender is required.";
    public const string MarkRange = "Mark must be between 0 and 100.";
    public const string TermNumberRange = "Term number must be either 1 or 2.";
    public const string PageMinValue = "Page must be at least 1.";
    public const string PageSizeRange = "Page size must be between 1 and 100.";
    public const string FilePathRequired = "File path is required.";
    public const string DeadlineRequired = "Deadline is required.";
    public const string AttendanceDateRequired = "Attendance date is required.";
    public const string AttendanceIdRequired = "Attendance ID is required.";
}
