using System;
using EmailValidation;
using Microsoft.Extensions.Logging;
using Soenneker.Validators.Email.Syntax.Abstract;

namespace Soenneker.Validators.Email.Syntax;

/// <inheritdoc cref="IEmailSyntaxValidator" />
public sealed class EmailSyntaxValidator : Validator.Validator, IEmailSyntaxValidator
{
    private static readonly Action<ILogger, string, Exception?> _logInvalid =
        LoggerMessage.Define<string>(LogLevel.Debug, default, "Email ({email}) did not pass validation", new LogDefineOptions { SkipEnabledCheck = true });

    public EmailSyntaxValidator(ILogger<EmailSyntaxValidator> logger) : base(logger)
    {
    }

    public bool Validate(string email, bool allowInternational = true, bool allowTopLevelDomains = false, bool logOnInvalid = false)
    {
        bool result = EmailValidator.Validate(email, allowTopLevelDomains, allowInternational);

        if (!result && logOnInvalid && Logger.IsEnabled(LogLevel.Debug))
            _logInvalid(Logger, email, null);

        return result;
    }
}
