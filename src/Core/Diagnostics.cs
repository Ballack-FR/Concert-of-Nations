namespace Concert {
    using System;
    using System.IO;
    using System.Reflection;
    using System.Security.Cryptography;

    static class BuildReference {
        internal const string Bep="BepInEx/core/BepInEx.dll";
        internal const string Patch="BepInEx/core/0Harmony.dll";

        sealed class Loader {
            internal readonly string Version,Hash;
            internal readonly Guid Module;
            internal Loader(string version,string module,string hash){
                Version=version;Module=new Guid(module);Hash=hash;
            }
        }
        // Official BepInEx Windows x64 releases. All ship the same HarmonyX binary.
        static readonly Loader[] tested={
            new Loader("5.4.21.0","fe49c90f-e8e2-4102-b424-89c11910c71c","475F794330FF7DA4E70F892694498CF516D41EB9B064FAA5797E09A1DD546B33"),
            new Loader("5.4.22.0","5e471ddb-eb97-4684-bff4-3bc61f1b58cb","2674D3AECF3097BEE817ABE7E8BBCC42BF583DF51402069D5FCD4FBED55017CE"),
            new Loader("5.4.23.2","9185a461-e2a5-4cd9-9ed3-b83eace57b3d","C65B42034BC8FFB9F0B336E416DC3884E3F99FC5A5A89EB1F2FF7868412322CD"),
            new Loader("5.4.23.3","c4acbe76-4648-42e2-9d51-233bb0dc3c11","9FE4A88D4F949FCDB3222A05C1902FEC94F99655501E5EB60408543492CE9884"),
            new Loader("5.4.23.4","cebe69d7-792f-4abc-a78b-685257766c60","A64AC503266928D4A939821FBA912B0510BA4AF50A9649072F0C408146ABAD63"),
            new Loader("5.4.23.5","d1b92069-86c2-41dc-ad96-bb21eee55a97","8255B28902886085C578B9E427D3073C97002DB85176D2090CDEDA90EF14CE70"),
            new Loader("5.4.23.6","83313e36-e388-498e-a597-9931cf0d08bb","780F175821781C14FDC349BF214603B7BAB594AC556AECB1F6679B80248133F0"),
        };
        static readonly Guid harmonyModule=new Guid("474744d6-5d8e-460f-a08c-d5fd82b5d65f");

        internal static string Error(string root,string relative,string expected,Assembly loaded){
            if(String.IsNullOrEmpty(relative))return "Invalid build manifest";
            string file=Path.GetFileName(relative);
            try{
                string actual;
                using(var stream=File.OpenRead(Path.Combine(root,relative)))
                using(var sha=SHA256.Create())
                    actual=BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","");
                if(relative!=Bep && relative!=Patch)
                    return actual==expected?null:file+" does not match the supported game build";
                if(loaded==null)return file+" is not loaded";
                return CheckLoader(relative,expected,actual,loaded.GetName(),loaded.ManifestModule.ModuleVersionId);
            }catch(FileNotFoundException){return file+" is missing";}
            catch(DirectoryNotFoundException){return file+" is missing";}
            catch(IOException){return file+" could not be read";}
            catch(UnauthorizedAccessException){return file+" could not be read";}
            catch(System.Security.SecurityException){return file+" could not be read";}
        }

        // Check the assembly actually bound by Mono too. Memory-loaded assemblies can have no Location.
        internal static string CheckLoader(string relative,string expected,string actual,AssemblyName identity,Guid module){
            string version=identity.Version.ToString();
            if(relative==Bep){
                if(expected!=tested[0].Hash)return "Invalid BepInEx build reference";
                foreach(var entry in tested){
                    if(entry.Hash!=actual)continue;
                    if(identity.Name=="BepInEx" && entry.Version==version && entry.Module==module)return null;
                    return "Loaded BepInEx "+version+" differs from BepInEx.dll on disk";
                }
                return "Unverified BepInEx.dll (loaded "+version+"). Check the supported Windows x64 releases in INSTALL.md";
            }
            if(relative!=Patch)return "Invalid loader reference";
            if(actual!=expected || actual!="1A21CC03424FC82C3DD1346905D16494536B9595AE4162228D99FB7C285C1031" || identity.Name!="0Harmony" || version!="2.9.0.0" || module!=harmonyModule)
                return "Unverified 0Harmony.dll (loaded "+version+"). Concert expects HarmonyX bundled with a supported BepInEx release";
            return null;
        }
    }
}
