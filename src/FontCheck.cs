using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Threading.Tasks;
using System.Xml;
using Microsoft.Win32;

namespace IbrahimBaigOffice {
    static class FontCheck {
        // Stream the XML. No unpacking, external relationships, macros or embedded code.
        public static SortedDictionary<string,int> Inspect(string path) {
            var result=new SortedDictionary<string,int>(StringComparer.OrdinalIgnoreCase);
            Action<string> count=name=>{
                if(String.IsNullOrWhiteSpace(name)||name.StartsWith("+")||name.Length>200)return;
                if(!result.ContainsKey(name))result[name]=0;
                result[name]++;
            };
            using(var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite))
            using(var package=new ZipArchive(stream,ZipArchiveMode.Read)){
                long total=0;
                foreach(var entry in package.Entries){
                    var key=entry.FullName;
                    if(!key.EndsWith(".xml") || !(key.StartsWith("word/")||key.StartsWith("ppt/")||key.StartsWith("xl/")))continue;
                    if(key.EndsWith("/fontTable.xml"))continue;
                    total+=entry.Length;
                    if(total>268435456)throw new InvalidDataException("This file is too large for a font check.");
                    var settings=new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=268435456};
                    using(var part=entry.Open())
                    using(var xml=XmlReader.Create(part,settings)){
                        while(xml.Read()){
                            if(xml.NodeType!=XmlNodeType.Element)continue;
                            switch(xml.LocalName){
                                case "rFonts":
                                    foreach(var n in new[]{"ascii","hAnsi","eastAsia","cs"})count(xml.GetAttribute(n,xml.NamespaceURI));break;
                                case "rFont":case "name":
                                    if(key.StartsWith("xl/"))count(xml.GetAttribute("val"));break;
                                case "latin":case "ea":case "cs":case "sym":case "buFont":
                                    count(xml.GetAttribute("typeface"));break;
                            }
                        }
                    }
                }
            }
            return result;
        }
    }
    partial class Home {
        async void CheckFonts(string path=null){
            Window dialog=null;
            try{
                if(path==null){
                    var picker=new OpenFileDialog{Title="Check file fonts",Filter="Office Open XML files|*.docx;*.xlsx;*.pptx"};
                    if(picker.ShowDialog(this)!=true)return;
                    path=picker.FileName;
                }
                dialog=new Window{Title="Font check",Owner=this,Width=560,Height=480,MinWidth=420,MinHeight=330,
                    WindowStartupLocation=WindowStartupLocation.CenterOwner,Background=B("#F7F9FC"),FontFamily=FontFamily};
                var layout=M(new DockPanel(),22,20,22,22);dialog.Content=layout;
                var header=new StackPanel();
                header.Children.Add(T(Path.GetFileName(path),20,Ink,true));
                var summary=M(T("Reading font references…",14,Muted),0,8,0,14);header.Children.Add(summary);
                DockPanel.SetDock(header,Dock.Top);layout.Children.Add(header);
                var detail=T("Checks named fonts in text, styles and theme defaults against Windows and bundled fonts. Embedded fonts and language-specific theme mappings are excluded. A listed font may be unused.",13,Muted);
                detail.TextWrapping=TextWrapping.Wrap;detail.TextTrimming=TextTrimming.None;
                DockPanel.SetDock(detail,Dock.Bottom);layout.Children.Add(M(detail,0,14));
                var lines=new StackPanel();
                layout.Children.Add(Box(new ScrollViewer{Content=lines,VerticalScrollBarVisibility=ScrollBarVisibility.Auto},"White",8,Line));
                dialog.Show();
                var matches=await Task.Run(()=>FontCheck.Inspect(path));
                if(!dialog.IsVisible)return;
                var installed=new HashSet<string>(Fonts.SystemFontFamilies.SelectMany(f=>f.FamilyNames.Values.Concat(new[]{f.Source})),StringComparer.OrdinalIgnoreCase);
                if(Urdu.Bundled)installed.Add(Urdu.Noto);
                var missing=matches.Keys.Count(k=>!installed.Contains(k));
                summary.Text=matches.Count+" font families referenced    /    "+missing+" unavailable";
                foreach(var name in matches.Keys.OrderBy(n=>installed.Contains(n))){
                    bool ok=installed.Contains(name);
                    var face=T(name,16,Ink,true);
                    if(ok)face.FontFamily=Urdu.Resolve(name);
                    string availability=ok?(name==Urdu.Noto&&Urdu.Bundled?"Bundled":"Installed"):"Missing";
                    lines.Children.Add(M(Pair(face,T(availability,13,ok?"#107453":"#B33722",true)),16,9,16,9));
                }
            }catch(Exception e){
                if(dialog!=null&&dialog.IsVisible)dialog.Close();
                if(IsVisible)MessageBox.Show(this,e.Message,"Font check",MessageBoxButton.OK,MessageBoxImage.Warning);
            }
        }
    }
}
