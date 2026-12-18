using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

internal sealed class KeyStore {
    readonly string path;
    static readonly byte[] Purpose=Encoding.UTF8.GetBytes(LocalData.S_KeyStore_Purpose_1);
    public static readonly KeyStore User=new KeyStore(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),LocalData.S_KeyStore_User_1,"DeepSeek.dpapi"));
    internal KeyStore(string file){path=file;}
    internal bool Exists{get{return File.Exists(path);}}
    internal string Read(){
        if(!Exists)return "";
        byte[] plain=null;
        try{
            if(new FileInfo(path).Length>16384)throw new InvalidDataException();
            plain=ProtectedData.Unprotect(File.ReadAllBytes(path),Purpose,DataProtectionScope.CurrentUser);
            var token=Encoding.UTF8.GetString(plain);
            new DeepSeek(token);
            return token;
        }finally{if(plain!=null)Array.Clear(plain,0,plain.Length);}
    }
    public static bool Unavailable;
    public static string Startup(){
        try{
            var token=User.Read();
            if(token!="")return token;
        }catch{Unavailable=true;return "";}
        return Environment.GetEnvironmentVariable("DEEPSEEK_API_KEY")??"";
    }
    internal void Forget(){
        if(Exists)File.Delete(path);
        if(Exists)throw new IOException();
    }
    internal void Save(string token){
        token=(token??"").Trim();
        new DeepSeek(token);
        byte[] plain=Encoding.UTF8.GetBytes(token);
        string tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{
            var encrypted=ProtectedData.Protect(plain,Purpose,DataProtectionScope.CurrentUser);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            using(var stream=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                stream.Write(encrypted,0,encrypted.Length);stream.Flush(true);
            }
            if(new KeyStore(tmp).Read()!=token)throw new CryptographicException();
            if(Exists)File.Replace(tmp,path,null);else File.Move(tmp,path);
        }finally{
            Array.Clear(plain,0,plain.Length);
            if(File.Exists(tmp))File.Delete(tmp);
        }
    }
}
