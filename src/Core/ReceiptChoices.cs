using System;
using System.Collections.Generic;
namespace Concert {
    static class ReceiptChoices {
        internal readonly struct Option {
            internal readonly FlowKind Kind;
            internal readonly int Partner,Count;
            internal Option(FlowKind kind,int partner,int count){Kind=kind;Partner=partner;Count=count;}
        }
        // Chaque compteur décrit la sélection après ce clic, en conservant
        // l'autre filtre et le sens des virements. Tous reste en tête.
        internal static Option[] Types(ReceiptIndex index,int partner,int direction){
            var result=new List<Option>();
            foreach(var kind in index.Kinds){
                int count=index.Select(kind,partner,direction).Indices.Length;
                if(kind==FlowKind.All || count>0)result.Add(new Option(kind,partner,count));
            }
            return result.ToArray();
        }
        internal static bool Known(Panel p,int partner,Func<int,bool> introduced){
            if(p.Institution<=0 || p.Revision<0)return false;
            if(partner<0)return partner==ReceiptIndex.AirportWorks;
            if(partner==p.Institution || partner==p.Institution+1)return true;
            if(p.Archived103(partner))return true;
            return partner<p.Institution && EmbassyVisit.Known(p,partner) && introduced(partner);
        }
        internal static Option[] Partners(ReceiptIndex index,FlowKind kind,int direction,Func<int,bool> introduced){
            var result=new List<Option>{new Option(kind,-1,index.Select(kind,-1,direction).Indices.Length)};
            foreach(int partner in index.Partners){
                if(!Known(index.Source,partner,introduced))continue;
                int count=index.Select(kind,partner,direction).Indices.Length;
                if(count>0)result.Add(new Option(kind,partner,count));
            }
            return result.ToArray();
        }
    }
}
