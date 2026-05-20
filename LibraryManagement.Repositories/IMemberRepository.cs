using LibraryManagement.Models;
namespace LibraryManagement.Repositories
{
    public interface IMemberRepository
    {
        public IEnumerable<Member> GetAllMembers();
        public Member? GetMemberByIdAsync(int id);
        public void AddMember(Member member);
        public void UpdateMember(int id, Member member);
        public void DeleteMember(int id);
    }
    
}