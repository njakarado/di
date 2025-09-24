using FluentValidation;

namespace CalConnect.Api.Meetings;

internal sealed class CreateMeetingValidator : AbstractValidator<CreateMeeting.Request>
{
    public CreateMeetingValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(1000);

        RuleFor(x => x.StartTime)
            .NotEmpty()
            .GreaterThan(DateTime.UtcNow);

        RuleFor(x => x.Duration)
            .NotEmpty()
            .GreaterThan(TimeSpan.Zero)
            .LessThanOrEqualTo(TimeSpan.FromHours(24));

        RuleFor(x => x.Location)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.Type)
            .IsInEnum();

        RuleFor(x => x.OrganizerId)
            .NotEmpty();

        //RuleFor(x => x.Participants)
        //    .NotNull()
        //    .Must(participants => participants is { Count: > 0 });

        RuleForEach(x => x.Participants)
            .SetValidator(new ParticipantRequestValidator());

        RuleFor(x => x.AgendaItems)
            .NotNull();

        RuleForEach(x => x.AgendaItems)
            .SetValidator(new AgendaItemRequestValidator());
    }
}

internal sealed class ParticipantRequestValidator : AbstractValidator<CreateMeeting.ParticipantRequest>
{
    public ParticipantRequestValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.Role)
            .IsInEnum();
    }
}

internal sealed class AgendaItemRequestValidator : AbstractValidator<CreateMeeting.AgendaItemRequest>
{
    public AgendaItemRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Duration)
            .NotEmpty()
            .GreaterThan(TimeSpan.Zero)
            .LessThanOrEqualTo(TimeSpan.FromHours(8));
    }
}
