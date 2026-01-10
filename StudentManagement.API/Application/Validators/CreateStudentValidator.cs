using FluentValidation;
using StudentManagement.API.Application.DTOs;

namespace StudentManagement.API.Application.Validators;

/// <summary>
/// Validador para o DTO de criação de aluno
/// </summary>
public sealed class CreateStudentValidator : AbstractValidator<CreateStudentInputModel>
{
    public CreateStudentValidator()
    {
        // Validação do Nome
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("O nome é obrigatório.")
            .MinimumLength(3)
            .WithMessage("O nome deve ter pelo menos 3 caracteres.")
            .MaximumLength(200)
            .WithMessage("O nome deve ter no máximo 200 caracteres.");

        // Validação do Email
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("O e-mail é obrigatório.")
            .EmailAddress()
            .WithMessage("O e-mail deve ser válido.")
            .MaximumLength(150)
            .WithMessage("O e-mail deve ter no máximo 150 caracteres.");

        // Validação da Grade
        RuleFor(x => x.Grade)
            .NotEmpty()
            .WithMessage("A série é obrigatória.")
            .MaximumLength(50)
            .WithMessage("A série deve ter no máximo 50 caracteres.");
    }
}
