using System;
using System.IO;
using System.IO.Compression;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace IbrahimBaigOffice {
    public class FontSpec {
        public string Family="Calibri", Color="000000", Underline="None";
        public double Size=11;
        public bool Bold, Italic, Strike, Custom;
        public string Case="Normal", Position="Normal";
        public double Tracking;
        public int Kern, Scale=100;
        public bool DoubleStrike;
    }
    public class Library {
        public List<string> Recent=new List<string>(), Pins=new List<string>();
        public List<string> Hidden=new List<string>();
        public static string EditorHistory=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ONLYOFFICE","DesktopEditors","data","recents.xml");
        public bool Sync(){
            if(!File.Exists(EditorHistory))return false;
            try{
                var entries=XElement.Load(EditorHistory).Elements("file")
                    .Where(e=>String.IsNullOrEmpty((string)e.Attribute("url")))
                    .Select(e=>(string)e.Attribute("path"))
                    .Where(p=>!String.IsNullOrWhiteSpace(p) && p.Length>3 && p[1]==':' && Path.IsPathRooted(p)
                        && Files.Kind(p)>=0 && !Hidden.Contains(p,StringComparer.OrdinalIgnoreCase))
                    .Take(100).ToList();
                var merged=entries.Concat(Recent).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                if(Recent.SequenceEqual(merged))return false;
                Recent=merged;return true;
            }catch(IOException){}catch(System.Xml.XmlException){}catch(UnauthorizedAccessException){}catch(ArgumentException){}
            return false;
        }
        public FontSpec[] Fonts={new FontSpec(),new FontSpec(),new FontSpec{Size=18}};
        static readonly string Local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        static readonly string Profile=Path.Combine(Local,"IbrahimBaigOffice","library.xml");
        public static string State=Profile;
        static XmlSerializer serializer=new XmlSerializer(typeof(Library));
        public static Library Load(){
            if(State==Profile && !File.Exists(State)){
                var prior=Path.Combine(Local,"FolioOffice","library.xml");
                if(File.Exists(prior)){
                    Directory.CreateDirectory(Path.GetDirectoryName(State));
                    try{File.Copy(prior,State,false);}catch(IOException){if(!File.Exists(State))throw;}
                }
            }
            if(!File.Exists(State))return new Library();
            using(var file=File.OpenRead(State))return (Library)serializer.Deserialize(file);
        }
        public void Remember(string path){
            Hidden.RemoveAll(s=>String.Equals(path,s,StringComparison.OrdinalIgnoreCase));
            var found=Recent.FirstOrDefault(s=>String.Equals(path,s,StringComparison.OrdinalIgnoreCase));
            if(found!=null){Recent.Remove(found);if(Pins.Remove(found))Pins.Add(path);}
            Recent.Insert(0,path);
            foreach(var s in Recent.Skip(100).Except(Pins).ToArray())Recent.Remove(s);
            Save();
        }
        public void Save(){
            Directory.CreateDirectory(Path.GetDirectoryName(State));
            string tmp=State+"."+Guid.NewGuid().ToString("N");
            using(var file=File.Create(tmp))serializer.Serialize(file,this);
            if(File.Exists(State))File.Replace(tmp,State,null);else File.Move(tmp,State);
        }
    }
    static class Files {
        public static string Root=AppDomain.CurrentDomain.BaseDirectory;
        public static string Engine=Path.Combine(Root,"Engine","DesktopEditors.exe");
        public static string[] Extensions={".docx",".xlsx",".pptx"};
        public static string[] Commands={"--new:word","--new:cell","--new:slide"};
        public static string[] Names={"Document","Workbook","Presentation"};
        public static string[] Formats={"docx docm dotx dotm doc dot odt ott rtf txt html htm epub","xlsx xls xlsm xlsb xltx xltm ods ots csv","pptx ppt pptm potx potm odp otp ppsx pps ppsm","pdf"};
        public static string Filter="Office files|"+String.Join(";",Formats.SelectMany(f=>f.Split(' ')).Select(f=>"*."+f));
        public static int Kind(string path){
            var ext=Path.GetExtension(path).TrimStart('.').ToLowerInvariant();
            return Array.FindIndex(Formats,f=>f.Split(' ').Contains(ext));
        }
        public static void Run(string args){
            if(!File.Exists(Engine))throw new FileNotFoundException("Keep the Engine folder alongside Ibrahim Baig Office.exe.");
            Process.Start(new ProcessStartInfo(Engine,args){UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(Engine)});
        }
        public static void Open(string path,string mode=""){
            path=Path.GetFullPath(path);
            if(Kind(path)<0 || !File.Exists(path))throw new IOException("This file is missing or its format is unsupported.\n"+path);
            Run(mode+"\""+path+"\"");
        }
        public static string Template(int kind,FontSpec font=null){
            string dir=Path.Combine(Root,"Engine","converter","empty");
            string locale=font!=null && Urdu.IsFamily(font.Family)?"ur-PK":CultureInfo.CurrentUICulture.Name;
            foreach(string lang in new[]{locale,"en-US","default"}){
                var file=Path.Combine(dir,lang,"new"+Extensions[kind]);
                if(File.Exists(file))return file;
            }
            throw new FileNotFoundException("The blank file template is missing.");
        }
        public static void Create(string source,string output,FontSpec font){
            // Only publish a completely closed package. File.Move fails if the name is taken.
            string tmp=output+"."+Guid.NewGuid().ToString("N")+".tmp";
            try {
                File.Copy(source,tmp,false);
                if(font!=null && font.Custom)using(var file=ZipFile.Open(tmp,ZipArchiveMode.Update)){
                    foreach(var entry in file.Entries.ToList()){
                        var name=entry.FullName;
                        bool theme=name.Contains("/theme/theme") && name.EndsWith(".xml");
                        if(!theme && name!="word/styles.xml" && name!="xl/styles.xml" &&
                           !(name.EndsWith(".xml") && (name.StartsWith("ppt/slide") || name=="ppt/presentation.xml")))continue;
                        XDocument doc;
                        using(var input=entry.Open())doc=XDocument.Load(input,LoadOptions.PreserveWhitespace);
                        if(theme){
                            foreach(var latin in doc.Descendants(a+"latin"))latin.SetAttributeValue("typeface",font.Family);
                            if(Urdu.IsFamily(font.Family)){
                                foreach(var cs in doc.Descendants(a+"cs"))cs.SetAttributeValue("typeface",font.Family);
                                foreach(var script in doc.Descendants(a+"font").Where(x=>(string)x.Attribute("script")=="Arab"))
                                    script.SetAttributeValue("typeface",font.Family);
                            }
                        }else if(name=="word/styles.xml")Word(doc,font);
                        else if(name=="xl/styles.xml")Sheet(doc,font);
                        else Slides(doc,font);
                        using(var stream=entry.Open()){stream.SetLength(0);doc.Save(stream,SaveOptions.DisableFormatting);}
                    }
                }
                File.Move(tmp,output);
            }finally{if(File.Exists(tmp))File.Delete(tmp);}
        }
        static void Word(XDocument doc,FontSpec f){
            var w=doc.Root.Name.Namespace;
            var r=doc.Descendants(w+"rPrDefault").First().Element(w+"rPr");
            var lang=r.Element(w+"lang");
            if(Urdu.IsFamily(f.Family)){
                if(lang==null)lang=new XElement(w+"lang");
                lang.SetAttributeValue(w+"bidi","ur-PK");
                var paragraph=doc.Descendants(w+"pPrDefault").Elements(w+"pPr").FirstOrDefault();
                if(paragraph!=null&&paragraph.Element(w+"bidi")==null)paragraph.AddFirst(new XElement(w+"bidi"));
            }
            r.ReplaceNodes(new XElement(w+"rFonts",new[]{"ascii","hAnsi","cs","eastAsia"}.Select(s=>new XAttribute(w+s,f.Family))),
                f.Bold?new XElement(w+"b"):null,f.Bold?new XElement(w+"bCs"):null,
                f.Italic?new XElement(w+"i"):null,f.Italic?new XElement(w+"iCs"):null,
                f.Case=="All caps"?new XElement(w+"caps"):null,
                f.Case=="Small caps"?new XElement(w+"smallCaps"):null,
                f.DoubleStrike?new XElement(w+"dstrike"):f.Strike?new XElement(w+"strike"):null,
                new XElement(w+"color",new XAttribute(w+"val",f.Color)),
                f.Tracking==0?null:new XElement(w+"spacing",new XAttribute(w+"val",(int)Math.Round(f.Tracking*20))),
                f.Scale==100?null:new XElement(w+"w",new XAttribute(w+"val",f.Scale)),
                f.Kern==0?null:new XElement(w+"kern",new XAttribute(w+"val",2*f.Kern)),
                new XElement(w+"sz",new XAttribute(w+"val",(int)(f.Size*2))),
                new XElement(w+"szCs",new XAttribute(w+"val",(int)(f.Size*2))),
                f.Underline=="None"?null:new XElement(w+"u",new XAttribute(w+"val",f.Underline=="Wavy"?"wave":f.Underline=="Dashed"?"dash":f.Underline.ToLowerInvariant())),
                f.Position=="Normal"?null:new XElement(w+"vertAlign",new XAttribute(w+"val",f.Position.ToLowerInvariant())),lang);
        }
        static void Sheet(XDocument doc,FontSpec f){
            var s=doc.Root.Name.Namespace;
            doc.Root.Element(s+"fonts").Element(s+"font").ReplaceNodes(
              new XElement(s+"name",new XAttribute("val",f.Family)),f.Bold?new XElement(s+"b"):null,
              f.Italic?new XElement(s+"i"):null,f.Strike?new XElement(s+"strike"):null,
              new XElement(s+"color",new XAttribute("rgb","FF"+f.Color)),
              new XElement(s+"sz",new XAttribute("val",f.Size)),
              f.Underline=="None"?null:new XElement(s+"u",new XAttribute("val",f.Underline.Replace(" accounting","Accounting").Replace("Double","double").Replace("Single","single"))),
              f.Position=="Normal"?null:new XElement(s+"vertAlign",new XAttribute("val",f.Position.ToLowerInvariant())));
        }
        static XNamespace a="http://schemas.openxmlformats.org/drawingml/2006/main";
        static void Slides(XDocument doc,FontSpec f){
            if(Urdu.IsFamily(f.Family)){
                foreach(var cs in doc.Descendants(a+"cs"))cs.SetAttributeValue("typeface",f.Family);
                foreach(var text in doc.Descendants(a+"defRPr"))text.SetAttributeValue("altLang","ur-PK");
            }
            foreach(var r in doc.Descendants(a+"defRPr").ToList()){
                double scale=((double?)r.Attribute("sz")??1800)/1800;
                r.SetAttributeValue("sz",(int)Math.Max(100,Math.Min(400000,Math.Round(f.Size*100*scale))));
                r.SetAttributeValue("b",f.Bold?"1":"0");r.SetAttributeValue("i",f.Italic?"1":"0");
                r.SetAttributeValue("strike",f.DoubleStrike?"dblStrike":f.Strike?"sngStrike":"noStrike");
                r.SetAttributeValue("u",f.Underline=="Double"?"dbl":f.Underline=="Single"?"sng":f.Underline=="Dashed"?"dash":f.Underline.ToLowerInvariant());
                r.SetAttributeValue("cap",f.Case=="Small caps"?"small":f.Case=="All caps"?"all":"none");
                if(f.Kern>0)r.SetAttributeValue("kern",100*f.Kern);
                if(f.Tracking!=0)r.SetAttributeValue("spc",(int)Math.Round(f.Tracking*100));
                if(f.Position!="Normal")r.SetAttributeValue("baseline",f.Position=="Superscript"?30000:-25000);
                r.Elements(a+"solidFill").Remove();
                var fill=new XElement(a+"solidFill",new XElement(a+"srgbClr",new XAttribute("val",f.Color)));
                if(r.Element(a+"ln")!=null)r.Element(a+"ln").AddAfterSelf(fill);else r.AddFirst(fill);
                foreach(var latin in r.Elements(a+"latin"))latin.SetAttributeValue("typeface",f.Family);
            }
        }
    }
}
