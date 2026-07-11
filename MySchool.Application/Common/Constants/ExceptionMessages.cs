namespace MySchool.Application.Common.Constants;

public static class ExceptionMessages
{
    public const string EmailAlreadyExists = "Email already exists.";
    public const string InvalidEmailOrPassword = "Invalid email or password.";
    public const string AccountLockedOut = "Account is locked out.";
    public const string OldPasswordIncorrect = "Old password is incorrect.";
    public const string RefreshTokenNotFound = "Refresh token not found.";
    public const string RefreshTokenNotBelongToUser = "Refresh token does not belong to the current user.";

    public static string RolesDoNotExist(IEnumerable<string> roles) =>
        $"Role(s) '{string.Join(", ", roles)}' do not exist.";

    public static string StudentNotFound(Guid id) =>
        $"Student with Id {id} not found.";

    public static string TeacherNotFound(Guid id) =>
        $"Teacher with Id {id} not found.";

    public static string ClassRoomNotFound(Guid id) =>
        $"Class room with Id {id} not found.";

    public static string SubjectNotFound(Guid id) =>
        $"Subject with Id {id} not found.";

    public static string AssignmentNotFound(Guid id) =>
        $"Assignment with Id {id} not found.";

    public static string GradeNotFound(Guid id) =>
        $"Grade with Id {id} not found.";

    public static string FeeNotFound(Guid id) =>
        $"Fee with Id {id} not found.";

    public static string UserNotFound(Guid id) =>
        $"User with Id {id} not found.";

    public static string GuardianNotFound(Guid id) =>
        $"Guardian with Id {id} not found.";

    public static string EnrollmentNotFound(Guid id) =>
        $"Enrollment with Id {id} not found.";

    public static string AnnouncementNotFound(Guid id) =>
        $"Announcement with Id {id} not found.";

    public static string ConversationNotFound(Guid id) =>
        $"Conversation with Id {id} not found.";

    public static string MessageNotFound(Guid id) =>
        $"Message with Id {id} not found.";
}
