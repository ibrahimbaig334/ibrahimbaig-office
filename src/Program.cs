using System;
using System.Reflection;
using System.Windows;
using System.IO;

[assembly:AssemblyTitle("Ibrahim Baig Office")]
[assembly:AssemblyProduct("Ibrahim Baig Office")]
[assembly:AssemblyVersion("1.1.0.0")]

namespace IbrahimBaigOffice {
    static class Program {
        [STAThread] public static int Main(string[] args){
            try{
                var lib=Library.Load();
                var app=new Application();
                int initial=0;
#if WRITE
                if(args.Length==0)args=new[]{"--write"};
#elif SHEETS
                if(args.Length==0)args=new[]{"--sheets"};
#elif SLIDES
                if(args.Length==0)args=new[]{"--slides"};
#endif
                if(args.Length>0){
                    int kind=Array.IndexOf(new[]{"--write","--sheets","--slides"},args[0]);
                    if(kind>=0){
                        if(!lib.Fonts[kind].Custom){Files.Run(Files.Commands[kind]);return 0;}
                        var home=new Home(lib,kind+3);
                        EventHandler create=null;
                        create=delegate{
                            home.ContentRendered-=create;
                            try{home.New(kind);}catch(Exception e){MessageBox.Show(home,e.Message,"Ibrahim Baig Office");}
                        };
                        home.ContentRendered+=create;
                        return app.Run(home);
                    }
                    if(args[0]=="--fonts")initial=6;
                    else if(args[0]=="--templates")initial=2;
                    else {
                        foreach(string file in args){var path=Path.GetFullPath(file);Files.Open(path);lib.Remember(path);}
                        return 0;
                    }
                }
                return app.Run(new Home(lib,initial));
            }catch(Exception e){
                MessageBox.Show(e.Message,"Ibrahim Baig Office",MessageBoxButton.OK,MessageBoxImage.Error);return 1;
            }
        }
    }
}
