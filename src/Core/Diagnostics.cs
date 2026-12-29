namespace Concert {
    using System;
    using System.IO;
    using System.Security.Cryptography;

    static class BuildReference {
        // Ne jamais transmettre le chemin d’installation ou l’exception système au journal.
        internal static string Error(string root,string relative,string expected){
            if(string.IsNullOrEmpty(relative))return "Manifeste invalide";
            string prefix="Version incompatible • "+Path.GetFileName(relative)+" • ";
            try{
                using(var file=File.OpenRead(Path.Combine(root,relative)))
                using(var sha=SHA256.Create()){
                    string actual=BitConverter.ToString(sha.ComputeHash(file)).Replace("-","");
                    return actual==expected ? null : prefix+"empreinte SHA-256 différente";
                }
            }catch(FileNotFoundException){return prefix+"fichier introuvable";}
            catch(DirectoryNotFoundException){return prefix+"fichier introuvable";}
            catch(IOException){return prefix+"lecture impossible";}
            catch(UnauthorizedAccessException){return prefix+"lecture impossible";}
            catch(System.Security.SecurityException){return prefix+"lecture impossible";}
        }
    }
}
