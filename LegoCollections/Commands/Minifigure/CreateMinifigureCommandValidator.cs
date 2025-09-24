using FluentValidation;

namespace LegoCollections.Commands.Minifigure
{
    public class CreateMinifigureCommandValidator: AbstractValidator<CreateMinifigureCommand>
    {
      public CreateMinifigureCommandValidator()
      {
         RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");
         RuleFor(x => x.BrickLinkCode)
            .NotEmpty().WithMessage("BrickLinkCode is required.")
            .MaximumLength(50).WithMessage("BrickLinkCode cannot exceed 50 characters.");
         RuleFor(x => x.Condition)
            .NotEmpty().WithMessage("Condition is required.")
            .MaximumLength(50).WithMessage("Condition cannot exceed 50 characters.");  
         RuleFor(x => x.LegoListId)
            .GreaterThan(0).WithMessage("LegoListId must be a positive integer.");                 
       } 
    }
}