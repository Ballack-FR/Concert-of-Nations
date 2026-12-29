using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Concert {
    enum ChoixProjet29 { Aucun, Proposer, Accepter, Refuser, Retirer }
    sealed partial class Order {
        internal ChoixProjet29 ProjetChoix29;
        internal int CentreProjet29;
    }
    sealed partial class Panel {
        internal AirProject[] Projets29=Array.Empty<AirProject>();
        internal AirPlot[] Sites29=Array.Empty<AirPlot>();
        internal bool Projets29Lus;
    }
    sealed partial class Records {
        // Même devis que le civil, mais aucune durée de transit et aucun PortDeal.
        public List<AirProject> Projets29=new List<AirProject>();
        [Newtonsoft.Json.JsonIgnore] internal int ConsultationProjet29=-1;

        void CheckProjets29(){
            if(Projets29==null || Projets29.Count>10000)
                throw new InvalidDataException("Registre des aérodromes militaires invalide");
            var ids=new HashSet<int>(AirProjects.Select(a=>a.Id).Concat(Ports.Select(a=>a.Id)));
            var sites=new HashSet<int>(AirProjects.Where(a=>a.Pending(Turn)).Select(a=>a.Tile));
            var pistes=new HashSet<ulong>(Ports.Select(a=>a.Key));
            var reglements=Cash.Entries.Where(r=>r.Id.StartsWith("militaire-",StringComparison.Ordinal)).ToLookup(r=>r.Id);
            int attendus=0;
            foreach(var a in Projets29){
                if(a==null || a.Id<=0 || a.Id>Serial || !ids.Add(a.Id) || a.City==0 ||
                    a.Tile<0 || a.Center<0 || a.Tile==a.Center || a.Name==null || a.Name.Length>256 ||
                    a.Guest<0 || a.Guest>=Count || a.Host<0 || a.Host>=Count || a.Guest==a.Host ||
                    a.Duration!=0 || a.Countered || !AirProject.Terms(a.Cost,a.HostPercent,2) ||
                    !a.Supply.Valid || a.Supply.Source==a.City || a.Opened<0 || a.Opened>Turn ||
                    a.Opened>int.MaxValue-3 || a.Signed< -1 || a.Signed>Turn || a.End< -1 || a.End>Turn ||
                    a.End>=0 && a.End<a.Opened || a.Pending(Turn) && !sites.Add(a.Tile))
                    throw new InvalidDataException("Offre militaire incohérente");
                if(a.Signed<0){
                    if(a.Key!=0)throw new InvalidDataException("Aérodrome sans signature");
                    continue;
                }
                bool Preuve(string id,int payeur,int prix,int avant){
                    var lignes=reglements[id];
                    if(prix==0)return !lignes.Any();
                    attendus++;
                    return lignes.Count()==1 && lignes.All(r=>r.From==payeur && r.To==Count+1 &&
                        r.Turn==a.Signed && r.Amount==prix && r.CreditBefore==avant);
                }
                if(a.End!=-1 || a.Signed<a.Opened || a.Signed-a.Opened>=3 || a.Key==0 || !pistes.Add(a.Key) ||
                    !Preuve("militaire-"+a.Id,a.Guest,a.GuestCost,0) ||
                    !Preuve("militaire-hote-"+a.Id,a.Host,a.HostCost,a.GuestCost*1000))
                    throw new InvalidDataException("Livraison militaire sans règlement exact");
            }
            if(attendus!=reglements.Sum(g=>g.Count()))
                throw new InvalidDataException("Règlement militaire sans livraison");
        }
    }
}
