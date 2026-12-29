using System;
using System.Collections.Generic;
using System.Linq;
namespace Concert {
    sealed partial class Panel {
        public int Buffer,Exiting,Reserved,Electors;
        internal LoanBook109 LoanBook109(int portrait=-1)=>new LoanBook109(this,portrait);
        internal long Owed=>LoanBook109().Owed;
        internal long Lent=>LoanBook109().Lent;
        internal int[] Credits(int group)=>LoanBook109().Rows(group);
    }
    sealed class CreditPoint {
        public int Turn,Principal,Interest,Balance;
        public bool Historical;
        internal int Value=>Principal+Interest;
        // The initial disbursement goes in the opposite direction to repayments.
        internal int Flow(Loan a,bool owe)=>(Turn==a.Start?-a.Amount:Value)*(owe?-1:1);
    }
    // Never import a bank balance or another seat's receipts into a chart.
    sealed class CreditCurve {
        internal readonly CreditPoint[] Points;
        internal readonly int Current;
        internal int LastPaid=>Points[Current].Value;
        internal int PaidAt=>Points[Current].Turn;
        internal int Upcoming=>Points[Current+1].Value;
        CreditCurve(CreditPoint[] points,int current){Points=points;Current=current;}
        internal static CreditCurve Build(Loan a,int now,IEnumerable<Receipt> receipts){
            if(a==null || a.Start<0 || a.Start>now || a.Next<=now || a.Length<1 || a.Amount<a.Length ||
                a.Next>int.MaxValue-a.Length || Dispatches.Forecast(a).Length==0)return null;
            var paid=receipts.OrderBy(r=>r.Turn).ToArray();
            if(paid.Length!=a.Period)return null;
            var items=new CreditPoint[a.Length+1];
            int rest=a.Amount,total=0;
            items[0]=new CreditPoint{Turn=a.Start,Balance=rest,Historical=true};
            for(int k=0;k<a.Length;k++){
                int principal=k==a.Length-1?rest:a.Amount/a.Length;
                int interest=a.Coupon(k,rest),turn;
                bool recorded=k<a.Period;
                if(recorded){
                    var e=paid[k];
                    if(e.Turn<=items[k].Turn || e.Turn>now || e.Amount!=principal+interest || e.Id!="due-"+a.Id ||
                        e.From!=a.Debtor || e.To!=a.Creditor)return null;
                    turn=e.Turn;total+=interest;
                }else turn=a.Next+k-a.Period;
                rest-=principal;
                items[k+1]=new CreditPoint{Turn=turn,Balance=rest,Principal=principal,Interest=interest,Historical=recorded};
            }
            if(items[a.Period].Balance!=a.Balance || a.Amount-a.Balance!=a.PrincipalPaid || total!=a.InterestPaid)return null;
            return new CreditCurve(items,a.Period);
        }
    }
    // Repère local unique pour la courbe, ses graduations et les zones de survol.
    // Les ordonnées partent du bas de la texture RGBA. Deux pixels de marge
    // empêchent le dernier trait à zéro de déborder sur le libellé du tour.
    sealed class CreditTrace {
        internal const int Width=703,Height=66,Margin=2;
        readonly int[] balances;
        readonly bool[] paid;
        readonly int offset;
        internal CreditTrace(CreditPoint[] points,int first,int count){
            if(count<2 || count>8 || first<0 || first>points.Length-count)throw new ArgumentOutOfRangeException();
            balances=new int[count];paid=new bool[count];offset=first;
            for(int i=0;i<count;i++){
                balances[i]=points[first+i].Balance;paid[i]=points[first+i].Historical;
            }
        }
        internal bool Matches(CreditPoint[] points,int first,int count){
            if(first!=offset || count!=balances.Length)return false;
            for(int i=0;i<count;i++)
                if(balances[i]!=points[first+i].Balance || paid[i]!=points[first+i].Historical)return false;
            return true;
        }
        internal float X(int i)=>Width*(float)i/(balances.Length-1);
        internal float Rise(int i)=>(Height-2*Margin)*(float)balances[i]/Math.Max(1,balances[0]);
        // Un seul dessin par changement de données, sans rotation de la matrice Unity.
        internal byte[] Pixels(){
            var pixels=new byte[Width*Height*4];
            for(int i=0;i<balances.Length-1;i++){
                float x0=X(i),x1=X(i+1),y0=Rise(i),slope=(Rise(i+1)-y0)/(x1-x0);
                float factor=(float)Math.Sqrt(1+slope*slope);
                bool confirmed=paid[i+1];
                for(int x=(int)Math.Round(x0);x<(int)Math.Round(x1);x++){
                    float dx=x+.5f-x0,top=y0+slope*dx+Margin;
                    bool dash=confirmed || (dx*factor%10)<5.4f;
                    for(int y=0;y<Height && y<top+2;y++){
                        float dy=y+.5f-top;
                        float opacity=dash?Math.Min(1,(confirmed?1.52f:1.28f)-Math.Abs(dy)/factor):0;
                        int k=(y*Width+x)*4;
                        if(opacity>0){
                            pixels[k]=confirmed?(byte)241:(byte)205;
                            pixels[k+1]=confirmed?(byte)244:(byte)220;
                            pixels[k+2]=confirmed?(byte)249:(byte)234;
                            pixels[k+3]=(byte)(opacity*(confirmed?255:224));
                        }else if(dy<0 && y>=Margin){
                            pixels[k]=153;pixels[k+1]=187;pixels[k+2]=222;
                            pixels[k+3]=(byte)(4+68*(y-Margin)/Math.Max(1f,top-Margin));
                        }
                    }
                }
            }
            return pixels;
        }
    }
}
