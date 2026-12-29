using System;
using System.IO;
using System.Security.Cryptography;
namespace Concert {
    // Independent of the financial journal. Null means no choice in a legacy
    // save, None is an explicit choice and must never offer activation.
    static class Settings109 {
        internal const string Entry="Concert.Nations.options";
        const string Presence="Concert.Nations.options.actif";
        const byte Version=1;
        const int Size=36;

        // Version, nine option bits (little endian), activation flag, then
        // SHA-256 over this header and the native campaign GUID.
        static byte[] Encode(string game,Modules109 modules,bool active){
            if(!Guid.TryParse(game,out var id) || id==Guid.Empty || (modules & ~Modules109.All)!=0 ||
               (modules==Modules109.None && active))throw new InvalidDataException("Configuration Concert incompatible");
            var content=new byte[20];
            content[0]=Version;
            content[1]=(byte)((int)modules & 255);
            content[2]=(byte)((int)modules>>8);
            content[3]=(byte)(active?1:0);
            id.ToByteArray().CopyTo(content,4);
            var bytes=new byte[Size];
            Array.Copy(content,bytes,4);
            using(var sha=SHA256.Create())sha.ComputeHash(content).CopyTo(bytes,4);
            return bytes;
        }

        internal static Modules109? Read(Func<string,bool> exists,Func<string,Stream> open,string game,bool active){
            if(exists(Journal.Invalid))throw new InvalidDataException("Enregistrement Concert interrompu");
            if(!exists(Entry)){
                if(exists(Presence))throw new InvalidDataException("Configuration Concert perdue");
                return active?(Modules109?)Modules109.All:null;
            }
            using(var stream=open(Entry))
            using(var reader=new BinaryReader(stream)){
                var bytes=reader.ReadBytes(Size+1);
                if(bytes.Length!=Size || bytes[0]!=Version)throw new InvalidDataException("Format des options Concert inconnu");
                var modules=(Modules109)(bytes[1] | (bytes[2]<<8));
                var expected=Encode(game,modules,active);
                for(int i=0;i<Size;i++)if(bytes[i]!=expected[i])
                    throw new InvalidDataException("Configuration Concert altérée ou incohérente avec le journal");
                return modules;
            }
        }

        const string Consent=Entry+".choix";
        internal static bool Confirmed(Func<string,bool> exists,Func<string,Stream> open,
            string game,Modules109? options){
            if(!options.HasValue || options==Modules109.None || !exists(Consent))return false;
            var expected=Encode(game,options.Value,false);
            using(var stream=open(Consent))
            using(var reader=new BinaryReader(stream)){
                var receipt=reader.ReadBytes(Size+1);
                if(receipt.Length!=Size)return false;
                for(int i=0;i<Size;i++)if(receipt[i]!=expected[i])return false;
                return true;
            }
        }

        internal static void Write(string game,Modules109 modules,Records state,Action<string,byte[]> write,int stamp,bool presence,bool confirmed=false){
            try{
                var bytes=Encode(game,modules,state!=null);
                write(Presence,new byte[]{Version});
                write(Entry,bytes);
                if(state==null && confirmed && modules!=Modules109.None)write(Consent,bytes);
            }catch(Exception e){
                try{Journal.Write(null,write);}catch(Exception other){throw new AggregateException(e,other);}
                throw;
            }
            // Journal.Write checks the original cash snapshot again and marks
            // any failure itself. No journal (or active marker) before consent.
            if(state!=null)Journal.Write(state,write,stamp,presence);
        }
    }
}
