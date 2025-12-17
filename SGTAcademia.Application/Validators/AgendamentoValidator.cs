using FluentValidation;
using SGTAcademia.Domain.Entities;
using System;

namespace SGTAcademia.Services.Validators
{
    public class AgendamentoValidator : AbstractValidator<Agendamento>
    {
        public AgendamentoValidator()
        {
            RuleFor(a => a.DataHora)
                .NotEmpty().WithMessage("A data e hora do agendamento são obrigatórias!")
                .GreaterThan(DateTime.Now).WithMessage("O agendamento deve ser para uma data futura.");

            RuleFor(a => a.AlunoId)
                .GreaterThan(0).WithMessage("É necessário selecionar um aluno!");

            RuleFor(a => a.InstrutorId)
                .GreaterThan(0).WithMessage("É necessário selecionar um instrutor!");
        }
    }
}