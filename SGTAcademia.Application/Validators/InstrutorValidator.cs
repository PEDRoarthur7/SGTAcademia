using FluentValidation;
using SGTAcademia.Domain.Entities;

namespace SGTAcademia.Services.Validators
{
    public class InstrutorValidator : AbstractValidator<Instrutor>
    {
        public InstrutorValidator()
        {
            RuleFor(i => i.Nome)
                .NotEmpty().WithMessage("Nome do instrutor é obrigatório!");

            RuleFor(i => i.Formacao)
                .NotEmpty().WithMessage("A formação acadêmica é obrigatória!");

            RuleFor(i => i.AnosExperiencia)
                .GreaterThanOrEqualTo(0).WithMessage("Anos de experiência não podem ser negativos.");
        }
    }
}