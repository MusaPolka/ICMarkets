using FluentValidation;

namespace ICMarkets.Application.Commands.FetchLatestSnapshot;

public class FetchLatestSnapshotCommandValidator : AbstractValidator<FetchLatestSnapshotCommand>
{
    public FetchLatestSnapshotCommandValidator()
    {
        RuleFor(x => x.Network)
            .IsInEnum()
            .WithMessage("Invalid network type.");
    }
}