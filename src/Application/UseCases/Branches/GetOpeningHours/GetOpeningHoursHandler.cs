using Application.Messaging;
using Application.Repositories;
using FluentResults;

namespace Application.UseCases.Branches.GetOpeningHours;

internal sealed class GetOpeningHoursHandler
    : IRequestHandler<GetOpeningHoursRequest, Result<GetOpeningHoursResponse>>
{
    private readonly IBranchRepository _branchRepository;

    public GetOpeningHoursHandler(IBranchRepository branchRepository) =>
        _branchRepository = branchRepository;

    public async Task<Result<GetOpeningHoursResponse>> Handle(
        GetOpeningHoursRequest request,
        CancellationToken cancellationToken)
    {
        var getOpeningHoursResult = await _branchRepository.GetOpeningHoursAsync(
            request.BranchId,
            cancellationToken);

        return getOpeningHoursResult.Map(days =>
            new GetOpeningHoursResponse([.. days.OrderBy(day => day.DayOfWeek)]));
    }
}
