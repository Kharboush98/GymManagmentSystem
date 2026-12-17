using AutoMapper;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Interfaces;
using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.Memberships;

namespace GymManagmentSystem.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepo;
        private readonly IMemberRepository _memberRepo;
        private readonly IPlanRepository _planRepo;
        private readonly IMapper _mapper;

        public MembershipService(IMembershipRepository membershipRepo ,IMemberRepository memberRepo , IPlanRepository planRepo , IMapper mapper)
        {
            _membershipRepo = membershipRepo;
            _memberRepo = memberRepo;
            _planRepo = planRepo;
            _mapper = mapper;
        }

        public async Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default)
        {
            var membership = await _membershipRepo.FirstOrDefaultAsync(M => M.MemberID == memberId && M.EndDate > DateTime.Now,true ,ct);

            if (membership is null)
                return false;

            if (membership.StartDate > DateTime.Now)
            {
                return await _membershipRepo.DeleteAsync(membership, ct) > 0;
            }
            else
            {
                membership.EndDate = DateTime.Now;
                membership.UpdatedAt = DateTime.Now;
                return await _membershipRepo.UpdateAsync(ct) > 0;
            }
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            var isMemberExists = await _memberRepo.AnyAsync(M => M.Id == model.MemberId, ct);
            if(!isMemberExists)
                return false;

            var plan = await _planRepo.GetByIdAsync(model.PlanId ,ct);
            if(plan is null || !plan.isActive)
                return false;

            var startDate = model.StartDate ?? DateTime.Now;
            if (startDate < DateTime.Now.Date)
                return false;

            var latestEndDate = await _membershipRepo.GetLatestEndDateAsync(model.MemberId, DateTime.Now, ct);
            if (latestEndDate.HasValue && startDate < latestEndDate.Value)
                startDate = latestEndDate.Value;

            var membership = new Membership()
            {
                MemberID = model.MemberId,
                PlanId = model.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays),
                CreatedAt = DateTime.Now,
            };

            return await _membershipRepo.AddAsync(membership , ct) > 0 ;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepo.GetMembershipsWithMemberAndPlanAsync(ct: ct);

            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await _memberRepo.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepo.GetAllAsync(P => P.isActive, ct);

            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }
}
