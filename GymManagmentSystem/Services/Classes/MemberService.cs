using AutoMapper;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Interfaces;
using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.Members;

namespace GymManagmentSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepo;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepo , IMapper mapper)
        {
            _memberRepo = memberRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepo.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<Member> , IEnumerable<MemberViewModel>>(members);

            //return members.Select(M => new MemberViewModel()
            //{
            //    Id = M.Id,
            //    Name = M.Name,
            //    Email = M.Email,
            //    Phone = M.Phone,
            //    Gender = M.Gender.ToString()
            //});
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.GetMemberWithMembershipAsync(id, ct);
            if (member is null)
                return null;

            return _mapper.Map<MemberDetailsViewModel>(member);

            //return _mapper.Map<Member, MemberDetailsViewModel>(member);

            //return new MemberDetailsViewModel()
            //{
            //    Id = member.Id,
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    Gender = member.Gender.ToString(),
            //    DateOfBirth = member.DateOfBirth.ToString(),
            //    Address = $"{member.Address.buildingNum}-{member.Address.street}-{member.Address.city}",

            //    PlanName = member.Memberships.FirstOrDefault()?.Plan.Name,
            //    MembershipStatus = member.Memberships.FirstOrDefault()?.Status,
            //    MembershipStartDate = member.Memberships.FirstOrDefault()?.StartDate.ToString(),
            //    MembershipEndDate = member.Memberships.FirstOrDefault()?.EndDate.ToString(),
            //};
        }
    }
}
