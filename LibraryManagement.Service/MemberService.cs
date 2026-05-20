using LibraryManagement.Models;
using LibraryManagement.Models.DTOs;
using LibraryManagement.Repositories;
namespace LibraryManagement.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public IEnumerable<Member> GetAllMembers()
        {
            return _memberRepository.GetAllMembers();
        }

        public Member? GetMemberByIdAsync(int id)
        {
            return _memberRepository.GetMemberByIdAsync(id);
        }

        public void AddMember(AddMemberRequest member)
        {
            var newMember = new Member
            {
                FullName = member.FullName,
                Email = member.Email,
                PhoneNumber = member.PhoneNumber,
                MembershipDate = DateTime.SpecifyKind(member.MembershipDate, DateTimeKind.Utc)
            };
            newMember.MemberId = generateMemberId();
            _memberRepository.AddMember(newMember);
        }

        public void UpdateMember(int id, Member member)
        {
            _memberRepository.UpdateMember(id, member);
        }

        public void DeleteMember(int id)
        {
            _memberRepository.DeleteMember(id);
        }

        public int generateMemberId()
        {
            var members = _memberRepository.GetAllMembers();
            if (members.Any())
            {
                return members.Max(m => m.MemberId) + 1;
            }
            else
            {
                return 1; // Start with 1 if there are no members
            }
        }
    }
}