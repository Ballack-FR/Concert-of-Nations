using System;
using System.Linq;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        int importSeller=-1;
        static string ImportPrice99(long raw)=>(raw/1000m).ToString("0.###",L.Culture);
        static string ImportQuote99(Freight row)=>row.Bought<=0?"":L.F("Estimate",
            row.Bought+" × "+ImportPrice99(row.UnitCostRaw)+" = "+ImportPrice99(TradeImports99.Cost(row)));
        void ImportDesk(Panel p,int supplier,TradeImports99 list){
            if(viaDiplomacy && supplier!=visit.Target){ChangeSheet();importSeller=-1;accessPage=0;return;}
            if(!EmbassyVisit.Known(p,supplier)){FriseMarchande134(13,46,418,false);EmptyCommerce(4,L.F("C054"),L.F("NavImports96"));return;}
            if(!Bilateral(p,supplier))return;
            if(importSeller!=supplier){
                ChangeSheet();importSeller=supplier;page=accessPage=0;
            }
            if(details){
                // A refresh may reorder the list or remove a purchase altogether.
                var line=list.Rows.FirstOrDefault(f=>f.Seller==importSeller && f.Resource==page);
                if(line!=null){ImportDetail99(p,list,line);return;}
                ChangeSheet();page=0;
            }
            FriseMarchande134(13,46,410,!viaDiplomacy);
            if(!viaDiplomacy){
                int index=Array.FindIndex(p.Links,l=>l.Empire==supplier);
                Stepper(674,183,179,p.Links.Length,ref index);
                if(p.Links[index].Empire!=supplier){OpenImports99(p.Links[index].Empire);return;}
            }
            People(42,176,364,44,Mark(supplier),White,19,true);
            if(list.Rows.Length==0){EmptyCommerce(4,L.F("TradeNone99"),L.F("NavImports96"));return;}
            Rule(221);
            SingleLine(new Rect(49,223,265,30),L.F("X048"),regular,Quiet,14);
            void Column(int x,int width,string label){
                Legend(new Rect(x,223,width,30),label,plain??regular,Quiet,14,.32f,TextAnchor.MiddleCenter,11);
            }
            Column(321,146,L.F("TradeBought99"));
            Column(475,130,L.F("TradeDelivered99"));
            Column(613,209,L.F("TradeCost99"));
            accessPage=ScrollRows(accessPage,list.Rows.Length,6,new Rect(30,254,850,252));
            for(int j=0;j<6 && j+accessPage<list.Rows.Length;j++){
                var row=list.Rows[accessPage+j];
                int y=255+42*j;
                var area=new Rect(40,y,822,40);
                if(Tap(area,"import#"+supplier+"#"+row.Resource)){
                    ChangeSheet();details=true;page=row.Resource;return;
                }
                if(Event.current.type!=EventType.Repaint)continue;
                bool hover=area.Contains(Event.current.mousePosition);
                if(hover)Tile(area,new Color32(109,138,169,74),4);
                if(j>0)Rule(y-1);
                string product=Sector(p,row.Category,row.Resource);
                SingleLine(new Rect(49,y,265,40),product,plain??regular,Gold,16);
                Legend(new Rect(321,y,146,40),Units(row.Bought),plain??regular,White,16,.3f);
                Legend(new Rect(475,y,130,40),Units(row.Delivered),plain??regular,
                    row.Delivered<row.Bought?Rust:White,16,.3f);
                if(row.Bought>0){
                    Icon(2,new Rect(617,y+10,20,20),Gold);
                    Legend(new Rect(643,y,178,40),ImportPrice99(TradeImports99.Cost(row)),plain??regular,White,15,.3f,TextAnchor.MiddleRight,12);
                }else Legend(new Rect(613,y,209,40),"—",plain??regular,Quiet,15,.3f);
                Legend(new Rect(830,y,23,40),"›",plain??regular,hover?White:Gold,22,0);
                if(hover)Help(area,Tip16.Card(product,L.F("Supplies",row.Bought,row.Delivered,row.Supply),
                    L.F("TooltipCost16"),row.Bought>0?ImportQuote99(row):L.F("C082")));
            }
        }
        void ImportDetail99(Panel p,TradeImports99 list,Freight row){
            string name=Sector(p,row.Category,row.Resource);
            FriseMarchande134(13,53,470,true);
            TwinName(row.Seller,42,177,420,name);
            if(Back108(L.F("Imports",list.Rows.Length))){ChangeSheet();page=0;return;}
            Rule(229);
            SingleLine(new Rect(42,236,812,43),L.F("Supplies",row.Bought,row.Delivered,row.Supply),plain??regular,Gold,16);
            if(row.Bought>0)Text(42,284,812,61,ImportQuote99(row),White,15);
            Rule(348);
            var order=list.Drop(row.Resource);
            if(order==null){confirmKey="";Text(42,365,812,75,L.F("C082"),Quiet,15);return;}
            Text(42,360,812,65,L.F("C083"),Rust,15,true);
            string key="drop-"+order.Id+"-"+row.Seller+"-"+row.Resource+"-"+order.Estimate+"-"+row.Bought;
            if(Confirm(p,key,42,443,454,42,L.F("DropAccess",row.Bought)))SubmitOrder(p,order);
            Help(new Rect(42,443,454,42),Tip16.Card(name,L.F("C083"),L.F("TooltipCost16"),ImportQuote99(row)));
        }
    }
}
