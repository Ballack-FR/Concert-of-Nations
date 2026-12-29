using System.Linq;
namespace Concert {
    static class Defence109 {
        internal static Pact Shared(Panel p,int other)=>p.Treaties.FirstOrDefault(t=>
            t.Contains(p.Who) && (other<0 || t.Contains(other)));

        // A cosignatory is context, never the sender of someone else's invitation.
        internal static bool Asked(Panel p,Pact t,int other)=>t.Asked(p.Who) && p.Turn<t.Due &&
            (other<0 || t.Proposer==other);
        internal static bool Pending(Panel p,int other)=>p.Treaties.Any(t=>Asked(p,t,other));
        internal static Pact Ballot(Panel p,int other)=>p.Treaties.FirstOrDefault(t=>Asked(p,t,other)) ??
            p.Treaties.FirstOrDefault(t=>t.Voting && t.Voters.Contains(p.Who) && p.Turn<t.Due &&
                (other<0 || t.Proposer==other || t.Proposer==p.Who && t.Voters.Contains(other) &&
                    (t.Applicant<0 || t.Applicant==other)));
        internal static bool CanInvite(Panel p,int id,int other)=>p.Treaties.Any(t=>t.Id==id &&
            t.Contains(p.Who) && !t.Voting && t.Members.Length<10 && !t.Contains(other)) &&
            p.Links.Any(l=>l.Empire==other && l.Relation!=7);
    }
}
