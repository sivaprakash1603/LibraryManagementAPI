using LibraryManagement.Data;
using LibraryManagement.Models;
namespace LibraryManagement.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly LibraryDBContext _context;

        public MemberRepository(LibraryDBContext context)
        {
            _context = context;
        }

        public IEnumerable<Member> GetAllMembers()
        {
            return _context.Members.ToList();
        }

        public Member? GetMemberByIdAsync(int id)
        {
            return _context.Members.Find(id);
        }

        public void AddMember(Member member)
        {
            _context.Members.Add(member);
            _context.SaveChanges();
        }

        public void UpdateMember(int id, Member member)
        {
            var existingMember = _context.Members.Find(id);
            if (existingMember != null)
            {
                existingMember.FullName = member.FullName;
                existingMember.Email = member.Email;
                existingMember.PhoneNumber = member.PhoneNumber;
                existingMember.MembershipDate = member.MembershipDate;
                _context.SaveChanges();
            }
        }

        public void DeleteMember(int id)
        {
            var member = _context.Members.Find(id);
            if (member != null)
            {
                _context.Members.Remove(member);
                _context.SaveChanges();
            }
        }
    }
}