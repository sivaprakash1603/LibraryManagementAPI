using LibraryManagement.Models;
using LibraryManagement.Models.DTOs;
namespace LibraryManagement.Services
{
    public interface IMemberService
    {
        public IEnumerable<Member> GetAllMembers();
        public Member? GetMemberByIdAsync(int id);
        public void AddMember(AddMemberRequest member);
        public void UpdateMember(int id, Member member);
        public void DeleteMember(int id);
    }
}