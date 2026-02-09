using FluentValidation;

namespace ICMarkets.Application.Queries.GetSnapshotHistory;

public class GetSnapshotHistoryQueryValidator : AbstractValidator<GetSnapshotHistoryQuery>
{
    public GetSnapshotHistoryQueryValidator()
    {
        RuleFor(x => x.Network)
            .IsInEnum()
            .WithMessage("Invalid network type.");

        RuleFor(x => x.Skip)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Skip must be greater than or equal to 0.");

        RuleFor(x => x.Take)
            .InclusiveBetween(1, 100)
            .WithMessage("Take must be between 1 and 100.");
    }
}