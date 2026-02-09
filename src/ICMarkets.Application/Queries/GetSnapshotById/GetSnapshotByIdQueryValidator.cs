using FluentValidation;

namespace ICMarkets.Application.Queries.GetSnapshotById;

public class GetSnapshotByIdQueryValidator : AbstractValidator<GetSnapshotByIdQuery>
{
    public GetSnapshotByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Snapshot ID is required.");
    }
}