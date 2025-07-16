using UserService.Contract.Common.DomainErrors;
using UserService.Contract.Enums.Doctor;
using UserService.Contract.Services.Doctors.Filters;
using UserService.Contract.Services.Doctors.Queries;
using UserService.Contract.Services.Doctors.Responses;

namespace UserService.Application.UseCases.V1.Queries.Doctors;

public sealed class GetAllDoctorsByStaffQueryHandler(ApplicationDbContext context) : IQueryHandler<GetAllDoctorsByStaffQuery, Success<PagedResult<DoctorResponse>>>
{
    public async Task<Result<Success<PagedResult<DoctorResponse>>>> Handle(GetAllDoctorsByStaffQuery request, CancellationToken cancellationToken)
    {
        var staffFound = await context.HospitalStaffs.Where(staff => staff.UserId == request.HospitalStaffId && staff.IsDeleted == false).FirstOrDefaultAsync(cancellationToken: cancellationToken);
        if (staffFound is null)
        {
            return Result.Failure<Success<PagedResult<DoctorResponse>>>(HospitalStaffErrors
                .HospitalStaffNotFound);
        }
        
        var doctorQuery = context.DoctorProfiles
            .Include(doctor => doctor.User)
            .Include(doctor => doctor.HospitalProfile)
            .AsSplitQuery();
        doctorQuery = ApplyFilter(doctorQuery, request.Filters, staffFound.HospitalProfileId);
        
        var totalCount = await doctorQuery.CountAsync(cancellationToken: cancellationToken);
        if (totalCount == 0)
        {
            var emptyResult = PagedResult<DoctorResponse>.CreateEmpty(request.Pagination.PageIndex, request.Pagination.PageSize);
            return Result.Success(new Success<PagedResult<DoctorResponse>>(
                DoctorMessages.GetAllDoctorsSuccessfully.GetMessage().Code,
                DoctorMessages.GetAllDoctorsSuccessfully.GetMessage().Message, 
                emptyResult));
        }
        
        doctorQuery = ApplySorting(doctorQuery, request.Filters);
        var doctorQueryProjection = ApplyProjection(doctorQuery);
        
        var result = await PagedResult<DoctorResponse>.CreateAsync(doctorQueryProjection, request.Pagination.PageIndex, request.Pagination.PageSize, totalCount);
        return Result.Success(new Success<PagedResult<DoctorResponse>>(
            DoctorMessages.GetAllDoctorsSuccessfully.GetMessage().Code,
            DoctorMessages.GetAllDoctorsSuccessfully.GetMessage().Message,
            result));
    }
    
    private IQueryable<DoctorProfile> ApplyFilter(IQueryable<DoctorProfile> query, GetAllDoctorsByStaffFilters filters, Guid hospitalId)
    {
        // Always filter out deleted doctors
        query = query.Where(x => 
            x.HospitalProfileId == hospitalId
            && x.User.IsDeleted == false 
            && x.IsDeleted == false);

        // Search by name or introduction
        if (!string.IsNullOrEmpty(filters.Search))
        {
            query = query.Where(x =>
                x.User.DisplayName.ToLower().Contains(filters.Search.ToLower()) 
                || x.User.DoctorProfile.Introduction.Contains(filters.Search));
        }
        
        // Filter by Gender
        if (filters.Gender != null)
        {
            var genderFilter = filters.Gender.Value.ToEnum<GenderEnum, GenderType>();
            query = query.Where(x => x.User.Gender == genderFilter);
        }
        
        // Filter by Position
        if (filters.Position != null)
        {
            var position = filters.Position.Value.ToEnum<DoctorPositionEnum, DoctorPositionType>();
            query = query.Where(x => x.Position == position);
        }
        
        return query;
    }
    
    private IQueryable<DoctorProfile> ApplySorting(IQueryable<DoctorProfile> query, GetAllDoctorsByStaffFilters filters)
    {
        var isAsc = filters.SortDirection == SortDirectionEnum.Asc;
        query = filters.SortBy.ToLower() switch
        {
            "experiences" => isAsc 
                ? query.OrderBy(x => x.NumberOfExperiences).ThenByDescending(x => x.Id)
                : query.OrderByDescending(x => x.NumberOfExperiences).ThenByDescending(x => x.Id),
            "position" => isAsc 
                ? query.OrderByDescending(x => x.Position).ThenByDescending(x => x.Id)
                : query.OrderBy(x => x.Position).ThenByDescending(x => x.Id),
            "date" => isAsc 
                ? query.OrderBy(x => x.CreatedDate).ThenByDescending(x => x.Id) 
                : query.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id),
            _ => isAsc
                ? query.OrderBy(x => x.User.FullName.FirstName).ThenByDescending(x => x.Id)
                : query.OrderByDescending(x => x.User.FullName.FirstName).ThenByDescending(x => x.Id),
        };

        return query;
    }
    
    private IQueryable<DoctorResponse> ApplyProjection(IQueryable<DoctorProfile> query)
    {
        return query
            .Select(doctor => new DoctorResponse
            {
                Id = doctor.UserId.ToString(),
                PhoneNumber = doctor.User.PhoneNumber!,
                Avatar = doctor.User.Avatar.Url,
                Name = doctor.User.DisplayName,
                DateOfBirth = doctor.User.DateOfBirth,
                Gender = (GenderEnum)doctor.User.Gender,
                NumberOfExperiences = doctor.NumberOfExperiences,
                Position = (DoctorPositionEnum)doctor.Position
            });
    }
}