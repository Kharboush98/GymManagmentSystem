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
        private readonly IMembershipRepository _membershipRepo;
        private readonly IAttachmentService _attachmentService;
        private readonly IMapper _mapper;

        private const string PhotosFolder = "MembersPictures";

        public MemberService(IMemberRepository memberRepo ,IMembershipRepository membershipRepo, IAttachmentService attachmentService , IMapper mapper)
        {
            _memberRepo = memberRepo;
            _membershipRepo = membershipRepo;
            _attachmentService = attachmentService;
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

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!isOldEnough)
                return false;

            var isPhoneExists = await _memberRepo.AnyAsync(M => M.Phone == model.Phone, ct);
            if (isPhoneExists)
                return false;
            
            var isEmailExist = await _memberRepo.AnyAsync(M => M.Email == model.Email, ct);
            if (isEmailExist)
                return false;

            await using var photoStream = model.PhotoFile.OpenReadStream();
            var photo = await _attachmentService.UploadAsync(photoStream, model.PhotoFile.FileName, PhotosFolder , ct);
            if(string.IsNullOrEmpty(photo))
                return false;

            var member = _mapper.Map<Member>(model);
            member.photo = photo;

            var res = await _memberRepo.AddAsync(member , ct);
            if (res == 0)
                _attachmentService.Delete(photo, PhotosFolder);

            return res > 0;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.FirstOrDefaultAsync(M => M.Id == id, false, ct);

            return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepo.FirstOrDefaultAsync(M => M.Id == id, true, ct);

            if (member is null)
                return false;

            var isPhoneExists = await _memberRepo.AnyAsync(M => M.Phone == model.Phone && M.Id != id, ct);
            if (isPhoneExists)
                return false;

            var isEmailExist = await _memberRepo.AnyAsync(M => M.Email == model.Email && M.Id != id, ct);
            if (isEmailExist)
                return false;

            _mapper.Map<UpdateMemberViewModel, Member>(model ,member);
            var result = await _memberRepo.UpdateAsync(ct);

            return result > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.FirstOrDefaultAsync(M => M.Id == id, false, ct);

            if (member is null)
                return false;

            var hasCurrentMemberships = await _membershipRepo.AnyAsync(Mb => Mb.MemberID == id && Mb.EndDate > DateTime.Now , ct);
            if (hasCurrentMemberships)
                return false;

            var res = await _memberRepo.DeleteAsync(member, ct) > 0;
            if (res)
                _attachmentService.Delete(member.photo, PhotosFolder);

            return res;
        }

        public async Task<string?> GetMemberPhotoAsync(int id, CancellationToken ct = default)
        {
            return await _memberRepo.GetPhotoAsync(id, ct);
        }
    }
}
