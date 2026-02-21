namespace Blog.Application.Common.Exceptions;

public static class ErrorCodes
{
    public const string ValidationFailed = "validation_failed";
    public const string Forbidden = "forbidden";
    public const string Unauthorized = "unauthorized";
    public const string NotFound = "not_found";
    public const string Conflict = "conflict";
    public const string InvalidOperation = "invalid_operation";
    public const string UnexpectedError = "unexpected_error";

    public const string AuthenticationRequired = "authentication_required";
    public const string LoginRequired = "login_required";
    public const string UserNotFound = "user_not_found";
    public const string EmailAlreadyInUse = "email_already_in_use";
    public const string CurrentPasswordIncorrect = "current_password_incorrect";
    public const string GoogleSignInOnly = "google_sign_in_only";
    public const string InvalidToken = "invalid_token";

    public const string InvalidCredentials = "invalid_credentials";
    public const string AccountLocked = "account_locked";
    public const string EmailNotVerified = "email_not_verified";
    public const string RefreshTokenRequired = "refresh_token_required";
    public const string InvalidRefreshToken = "invalid_refresh_token";
    public const string TwoFactorRequired = "two_factor_required";
    public const string TwoFactorInvalid = "two_factor_invalid";
    public const string TwoFactorNotInitialized = "two_factor_not_initialized";

    public const string PostNotFound = "post_not_found";
    public const string PostNotPublished = "post_not_published";
    public const string PostSlugExists = "post_slug_exists";
    public const string PostCreateForbidden = "post_create_forbidden";
    public const string PostEditForbidden = "post_edit_forbidden";
    public const string PostDeleteForbidden = "post_delete_forbidden";

    public const string CategoryNotFound = "category_not_found";
    public const string CategorySlugExists = "category_slug_exists";
    public const string CategoryHasPosts = "category_has_posts";

    public const string CommentNotFound = "comment_not_found";
    public const string CommentNotApproved = "comment_not_approved";
    public const string InvalidStatus = "invalid_status";
    public const string ParentCommentNotFound = "parent_comment_not_found";
    public const string ParentCommentPostMismatch = "parent_comment_post_mismatch";
    public const string ReplyDepthLimitExceeded = "reply_depth_limit_exceeded";

    public const string AuthorProfileNotFound = "author_profile_not_found";
    public const string AuthorNotFound = "author_not_found";
    public const string SettingsNotInitialized = "settings_not_initialized";
    public const string InvalidBase32 = "invalid_base32";
}
