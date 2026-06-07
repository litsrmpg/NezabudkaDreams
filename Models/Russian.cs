using Microsoft.AspNetCore.Identity;

namespace NezabudkaDreams.Models
{
    public class RussianIdentityErrorDescriber : IdentityErrorDescriber
    {
        public override IdentityError ConcurrencyFailure() =>
            new() { Code = nameof(ConcurrencyFailure), Description = "Конфликт параллельного доступа. Попробуйте ещё раз." };

        public override IdentityError DefaultError() =>
            new() { Code = nameof(DefaultError), Description = "Произошла неизвестная ошибка." };

        public override IdentityError DuplicateEmail(string email) =>
            new() { Code = nameof(DuplicateEmail), Description = $"Почта '{email}' уже используется." };

        public override IdentityError DuplicateRoleName(string role) =>
            new() { Code = nameof(DuplicateRoleName), Description = $"Роль '{role}' уже существует." };

        public override IdentityError DuplicateUserName(string userName) =>
            new() { Code = nameof(DuplicateUserName), Description = $"Имя пользователя '{userName}' уже занято." };

        public override IdentityError InvalidEmail(string email) =>
            new() { Code = nameof(InvalidEmail), Description = $"Почта '{email}' имеет неверный формат." };

        public override IdentityError InvalidRoleName(string role) =>
            new() { Code = nameof(InvalidRoleName), Description = $"Имя роли '{role}' недействительно." };

        public override IdentityError InvalidToken() =>
            new() { Code = nameof(InvalidToken), Description = "Неверный токен." };

        public override IdentityError InvalidUserName(string userName) =>
            new() { Code = nameof(InvalidUserName), Description = $"Имя пользователя '{userName}' недействительно." };

        public override IdentityError LoginAlreadyAssociated() =>
            new() { Code = nameof(LoginAlreadyAssociated), Description = "Этот логин уже связан с другим аккаунтом." };

        public override IdentityError PasswordMismatch() =>
            new() { Code = nameof(PasswordMismatch), Description = "Пароли не совпадают." };

        public override IdentityError PasswordRequiresDigit() =>
            new() { Code = nameof(PasswordRequiresDigit), Description = "Пароль должен содержать хотя бы одну цифру." };

        public override IdentityError PasswordRequiresLower() =>
            new() { Code = nameof(PasswordRequiresLower), Description = "Пароль должен содержать хотя бы одну строчную букву." };

        public override IdentityError PasswordRequiresNonAlphanumeric() =>
            new() { Code = nameof(PasswordRequiresNonAlphanumeric), Description = "Пароль должен содержать хотя бы один специальный символ." };

        public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
            new() { Code = nameof(PasswordRequiresUniqueChars), Description = $"Пароль должен содержать не менее {uniqueChars} уникальных символов." };

        public override IdentityError PasswordRequiresUpper() =>
            new() { Code = nameof(PasswordRequiresUpper), Description = "Пароль должен содержать хотя бы одну заглавную букву." };

        public override IdentityError PasswordTooShort(int length) =>
            new() { Code = nameof(PasswordTooShort), Description = $"Пароль должен быть не менее {length} символов." };

        public override IdentityError RecoveryCodeRedemptionFailed() =>
            new() { Code = nameof(RecoveryCodeRedemptionFailed), Description = "Не удалось применить код восстановления." };

        public override IdentityError UserAlreadyHasPassword() =>
            new() { Code = nameof(UserAlreadyHasPassword), Description = "У пользователя уже установлен пароль." };

        public override IdentityError UserAlreadyInRole(string role) =>
            new() { Code = nameof(UserAlreadyInRole), Description = $"Пользователь уже находится в роли '{role}'." };

        public override IdentityError UserNotInRole(string role) =>
            new() { Code = nameof(UserNotInRole), Description = $"Пользователь не входит в роль '{role}'." };
    }
}