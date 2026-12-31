using System;
using System.IO;
class Tests {
    static int n;
    static void Check(bool expected,string title,string path){
        if(RoomieWindow.Matches(title,path)!=expected)throw new Exception("Failed: "+title);
        n++;
    }
    static void Main(){
        string path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),@"Programs\dohagi-tech\DOHAGI TECH.exe");
        foreach(string title in new[]{"RoomieHome — DOHAGI TECH","Roomiehome — DOHAGI TECH","roomiehome","ROOMIEHOME - dohagi tech","Roomie Home–DOHAGI TECH"," Roomiehome   |   DOHAGI TECH ","DOHAGI TECH : RoomieHome"})
            Check(true,title,path);
        foreach(string title in new[]{"","RoomieHome — DOHAGI TECH - Chrome","RoomieHomeX","Other RoomieHome","RoomieHome - Fake","RoomieHome.exe","DOHAGI TECH"})
            Check(false,title,path);
        Check(false,"RoomieHome",path.Replace("DOHAGI TECH.exe","example.exe"));
        Check(false,"Roomiehome",Path.Combine(Path.GetTempPath(),"DOHAGI TECH.exe"));
        Check(true,"Roomiehome",Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),@"RoomieHome\DOHAGI TECH.exe"));
        Console.WriteLine(n+" passed");
    }
}
