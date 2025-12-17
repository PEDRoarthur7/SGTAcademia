using FluentValidation;
using SGTAcademia.Domain.Entities;

namespace SGTAcademia.Services.Validators
{
    public class AlunoValidator : AbstractValidator<Aluno>
    {
        public AlunoValidator()
        {
            RuleFor(a => a.Nome)
                .NotEmpty().WithMessage("Nome do aluno é obrigatório!")
                .Length(2, 100).WithMessage("O nome deve ter entre 2 e 100 caracteres.");

            RuleFor(a => a.CPF)
                .NotEmpty().WithMessage("O CPF é obrigatório!")
                .Must(ValidarCPF).WithMessage("CPF informado é inválido.");

            RuleFor(a => a.Email)
                .NotEmpty().WithMessage("O e-mail é obrigatório!")
                .EmailAddress().WithMessage("E-mail em formato inválido.");
        }

        private bool ValidarCPF(string? cpf)
        {
            if (string.IsNullOrEmpty(cpf)) return false;
            return cpf.Length >= 11;
        }
    }
}