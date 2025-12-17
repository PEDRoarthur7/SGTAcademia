using FluentValidation;
using SGTAcademia.Domain.Entities;

namespace SGTAcademia.Services.Validators
{
    public class MensalidadeValidator : AbstractValidator<Mensalidade>
    {
        public MensalidadeValidator()
        {
            RuleFor(m => m.Valor)
                .NotEmpty().WithMessage("O valor da mensalidade é obrigatório!")
                .GreaterThan(0).WithMessage("O valor deve ser maior que zero.");

            RuleFor(m => m.DataVencimento)
                .NotEmpty().WithMessage("A data de vencimento é obrigatória!");

            // Valida se o ID do aluno foi preenchido corretamente pelo mapeamento
            RuleFor(m => m.AlunoId)
                .GreaterThan(0).WithMessage("A mensalidade deve estar vinculada a um aluno!");
        }
    }
}