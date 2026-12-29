using System;
using System.IO;
using System.Text;
namespace Concert {
    static class Journal {
        internal const string Entry="Concert.Nations.json";
        internal const string Presence="Concert.Nations.actif";
        internal const string Invalid="Concert.Nations.interrompu";
        static readonly UTF8Encoding utf8=new UTF8Encoding(false,true);
        static string ReadUtf8(Stream stream){
            if(stream.CanSeek && stream.Length>Records.MaxBytes)throw new InvalidDataException("Journal volumineux");
            var buffer=new byte[16384];
            using(var data=new MemoryStream()){
                int remaining=Records.MaxBytes;
                while(true){
                    int n=stream.Read(buffer,0,Math.Min(remaining+1,buffer.Length));
                    if(n==0)break;
                    if(n>remaining)throw new InvalidDataException("Journal volumineux");
                    data.Write(buffer,0,n);
                    remaining-=n;
                }
                var bytes=data.GetBuffer();
                int size=(int)data.Length;
                int skip=size>=3 && bytes[0]==0xef && bytes[1]==0xbb && bytes[2]==0xbf?3:0;
                try{return utf8.GetString(bytes,skip,size-skip);}
                catch(DecoderFallbackException e){throw new InvalidDataException("Journal UTF-8 illisible",e);}
            }
        }
        internal static Records Read(Func<string,bool> exists,Func<string,Stream> open,string game,int count,int turn){
            if(exists(Invalid))throw new InvalidDataException("Écriture ou chargement interrompu dans cette partie");
            if(!exists(Entry)){
                if(exists(Presence))throw new InvalidDataException("Registre Concert absent. Reprenez une copie intacte.");
                return null;
            }
            string text;
            using(var stream=open(Entry))text=ReadUtf8(stream);
            var records=Records.Open(text,game,count,turn);
            if(records.Cash.Frozen)throw new InvalidDataException("Trésorerie suspendue");
            return records;
        }
        // Never allow a failed load or save to silently become an unactivated campaign.
        // This is a separate entry because writing the main entry itself may have failed.
        internal static void Write(Records records,Action<string,byte[]> write,int? nativeStamp=null,bool presence=false){
            if(records!=null){
                try{
                    // The native snapshot may have finished well before this callback.
                    // A fresh stamp would miss a whole intervening settlement.
                    int stamp=nativeStamp??records.SnapshotSequence;
                    if(!records.CanStore(stamp))throw new InvalidDataException("Trésorerie suspendue");
                    byte[] data=utf8.GetBytes(records.Pack());
                    if(!records.CanStore(stamp))throw new InvalidDataException("Règlement avant l’écriture du journal");
                    // Independent presence flag, even if the primary entry is lost.
                    if(presence)write(Presence,new byte[]{1});
                    write(Entry,data);
                    if(!records.CanStore(stamp))throw new InvalidDataException("Écriture financière pendant la sauvegarde");
                    return;
                }catch(Exception e){
                    try{Mark(write);}catch(Exception other){throw new AggregateException(e,other);}
                    throw;
                }
            }
            Mark(write);
        }
        static void Mark(Action<string,byte[]> write){
            write(Invalid,utf8.GetBytes("Concert interrompu. Reprenez une sauvegarde antérieure."));
        }
    }
}
