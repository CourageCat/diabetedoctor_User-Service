using UserService.Contract.Common.DomainErrors;
using UserService.Contract.DTOs.Doctor;
using UserService.Contract.Services.Doctors.Filters;
using UserService.Contract.Services.Doctors.Queries;
using UserService.Contract.Services.Doctors.Responses;

namespace UserService.Application.UseCases.V1.Queries.Doctors;

public sealed class GetAllDoctorsByStaffQueryHandler(ApplicationDbContext context) : IQueryHandler<GetAllDoctorsByStaffQuery, Success<PagedResult<DoctorResponse>>>
{
    public async Task<Result<Success<PagedResult<DoctorResponse>>>> Handle(GetAllDoctorsByStaffQuery request, CancellationToken cancellationToken)
    {
        var staffFound = await context.HospitalStaffs.Where(staff => staff.UserId == request.Filter.HospitalStaffId).FirstOrDefaultAsync(cancellationToken: cancellationToken);
        if (staffFound is null)
        {
            return Result.Failure<Success<PagedResult<DoctorResponse>>>(HospitalStaffErrors
                .HospitalStaffNotFoundException);
        }
        var doctorQuery = context.DoctorProfiles.Include(doctor => doctor.User).Include(doctor => doctor.HospitalProfile).AsQueryable();
        var filteredDoctors = ApplyFilter(doctorQuery, request.Filter, staffFound.Id);
        
        var totalCount = await filteredDoctors.CountAsync(cancellationToken: cancellationToken);
        if (totalCount == 0)
        {
            // Return empty List<PostResponse>
            return Result.Success(new Success<PagedResult<DoctorResponse>>(DoctorMessages.GetAllDoctorsSuccessfully.GetMessage().Code, DoctorMessages.GetAllDoctorsSuccessfully.GetMessage().Message, new PagedResult<DoctorResponse>(new List<DoctorResponse>(), request.PageIndex, request.PageSize, 0, 0)));
        }
        var totalPages = Math.Ceiling(totalCount / (double)request.PageSize);
        var sortingDoctors = ApplySorting(filteredDoctors, request.SortType, request.IsSortAsc);
        
        // Paging
        // Paging values
        var pageIndex = request.PageIndex <= 0 ? 1 : request.PageIndex;
        var pageSize = request.PageSize <= 0 ? 10 : request.PageSize;
        var skip = (pageIndex - 1) * pageSize;
        var doctorsFound = await sortingDoctors
            .Skip(skip)
            .Take(pageSize)
            .Select(doctor => new DoctorResponse
            {
                Id = doctor.UserId.ToString(),
                PhoneNumber = doctor.User.PhoneNumber!,
                Avatar = doctor.User.Avatar.Url,
                Name = doctor.User.DisplayName,
                DateOfBirth = doctor.User.DateOfBirth,
                Gender = doctor.User.Gender.ToEnum<GenderType, GenderEnum>(),
                NumberOfExperiences = doctor.NumberOfExperiences,
                Position = doctor.Position.ToEnum<DoctorPositionType, DoctorPositionEnum>(),
                Hospital = new HospitalDto
                {
                    Id = doctor.HospitalProfile.Id.ToString(),
                    Name = doctor.HospitalProfile.Name,
                    Thumbnail = doctor.HospitalProfile.Thumbnail.Url,
                    PhoneNumber = doctor.HospitalProfile.PhoneNumber,
                }
            }).ToListAsync(cancellationToken: cancellationToken);
        var result = PagedResult<DoctorResponse>.Create(doctorsFound.ToList(), request.PageIndex, request.PageSize, totalCount, totalPages);
        return Result.Success(new Success<PagedResult<DoctorResponse>>(
            DoctorMessages.GetAllDoctorsSuccessfully.GetMessage().Code,
            DoctorMessages.GetAllDoctorsSuccessfully.GetMessage().Message, result));
    }
    
    private IQueryable<Domain.Models.DoctorProfile> ApplyFilter(IQueryable<Domain.Models.DoctorProfile> query, Filter.DoctorFilter filter, Guid staffId)
    {
        // Always filter out deleted doctors
        query = query.Where(x => x.User.IsDeleted != null && !x.User.IsDeleted.Value);

        // Search by name or introduction
        if (!string.IsNullOrEmpty(filter.SearchContent))
        {
            query = query.Where(x =>
                x.User.DisplayName.Contains(filter.SearchContent) ||
                x.User.DoctorProfile.Introduction.Contains(filter.SearchContent));
        }
        // Filter by Gender
        if (filter.Gender != null)
        {
            var genderFilter = filter.Gender.Value.ToEnum<GenderEnum, GenderType>();
            query = query.Where(x => x.User.Gender == genderFilter);
        }
        
        // Filter by Position
        if (filter.Position != null)
        {
            var positionFilter = filter.Position.Value.ToEnum<DoctorPositionEnum, DoctorPositionType>();
            query = query.Where(x => x.Position == positionFilter);
        }

        // Filter by HospitalStaffId
        if (filter.HospitalStaffId != null)
        {
            query = query.Where(x => x.HospitalStaffId == staffId);
        }

        // Filter by HospitalId
        if (filter.HospitalId != null)
        {
            query = query.Where(x => x.HospitalProfileId == filter.HospitalId);
        }

        return query;
    }
    
    private IQueryable<DoctorProfile> ApplySorting(IQueryable<DoctorProfile> query, SortType sortType, bool isSortAsc)
    {

        query = sortType switch
        {
            SortType.Name => isSortAsc ? query.OrderBy(x => x.User.FullName.FirstName) : query.OrderByDescending(x => x.User.FullName.FirstName),
            SortType.NumberOfExperiences => isSortAsc ? query.OrderBy(x => x.NumberOfExperiences) : query.OrderByDescending(x => x.NumberOfExperiences),
            SortType.Position => isSortAsc ? query.OrderBy(x => x.Position) : query.OrderByDescending(x => x.Position),
            SortType.CreatedDate => isSortAsc ? query.OrderBy(x => x.CreatedDate) : query.OrderByDescending(x => x.CreatedDate),
            _ => isSortAsc ? query.OrderBy(x => x.User.FullName.FirstName) : query.OrderByDescending(x => x.User.FullName.FirstName),
        };

        return query;
    }
}