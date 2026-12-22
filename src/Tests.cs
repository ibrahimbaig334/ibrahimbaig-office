using System;
using System.IO;
using System.IO.Compression;
using System.Xml.Linq;
using System.Linq;
using System.Diagnostics;
using System.Windows;

namespace IbrahimBaigOffice {
    partial class Home {
        internal void ExerciseNavigation(){
            foreach(int pageIndex in new[]{0,1,2,3,4,5,6,0}){
                ShowPage(pageIndex);
                if(pageIndex!=6){search.Text="project";search.Clear();RenderSearch();}
            }
        }
        internal void RenderPreview(string folder,int pageIndex,string fileName){
            ShowPage(pageIndex);
            var bounds=new Size(1140,810);
            var view=(System.Windows.Controls.Panel)Content;
            view.Background=Background;
            view.Measure(bounds);view.Arrange(new Rect(bounds));view.UpdateLayout();
            var frame=new System.Windows.Media.Imaging.RenderTargetBitmap((int)bounds.Width,(int)bounds.Height,
                96,96,System.Windows.Media.PixelFormats.Pbgra32);
            frame.Render(view);
            var png=new System.Windows.Media.Imaging.PngBitmapEncoder();
            png.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(frame));
            using(var stream=File.Create(Path.Combine(folder,fileName)))png.Save(stream);
        }
    }
    class Tests {
        static void Assert(bool value,string name){if(!value)throw new Exception("Failed: "+name);}
        [STAThread] static void Main(){
            string testPath=Path.Combine(Files.Root,"..",".build","tests",Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(testPath);
            Console.WriteLine(testPath);
            Library.State=Path.Combine(testPath,"test-library.xml");
            Library.EditorHistory=Path.Combine(testPath,"mock-history.xml");
            var lib=new Library();
            var watch=Stopwatch.StartNew();
            Assert(Urdu.Bundled,"bundled Urdu font");
            foreach(var family in new[]{Urdu.Microsoft,Urdu.Noto}){
                var face=Urdu.Resolve(family);
                var installed=System.Windows.Media.Fonts.SystemFontFamilies.Any(x=>x.Source==family);
                Console.WriteLine(family+" in Windows: "+installed);
                if(installed||family==Urdu.Noto){
                    foreach(var weight in new[]{FontWeights.Normal,FontWeights.Bold}){
                        var type=new System.Windows.Media.Typeface(face,FontStyles.Normal,weight,FontStretches.Normal);
                        System.Windows.Media.GlyphTypeface glyph;
                        Assert(type.TryGetGlyphTypeface(out glyph) && glyph.FamilyNames.Values.Contains(family),family+" family");
                        Assert("ٹڈڑںھہے".All(ch=>glyph.CharacterToGlyphMap.ContainsKey(ch)),family+" glyph coverage");
                        Console.WriteLine(weight+" "+glyph.FontUri);
                    }
                }
                var spec=new FontSpec{Family=family,Size=18,Custom=true};
                for(int i=0;i<3;i++){
                    var path=Path.Combine(testPath,family+Files.Extensions[i]);
                    Files.Create(Files.Template(i,spec),path,spec);
                    Assert(FontCheck.Inspect(path).ContainsKey(family),"Urdu style "+path);
                    using(var zip=ZipFile.OpenRead(path)){
                        var entry=new[]{"word/styles.xml","xl/worksheets/sheet1.xml","ppt/slideMasters/slideMaster1.xml"}[i];
                        using(var reader=new StreamReader(zip.GetEntry(entry).Open())){
                            var xml=reader.ReadToEnd();
                            Assert(xml.Contains(new[]{"<w:bidi","rightToLeft=\"1\"","rtl=\"1\""}[i]),"RTL "+path);
                            if(i==2)Assert(xml.Contains("<a:cs typeface=\""+family+"\""),"Slide complex script");
                        }
                    }
                }
            }
            for(int i=0;i<3;i++){
                var f=new FontSpec{Family="Cambria",Size=14.5,Bold=true,Underline="Double",Italic=true,Strike=true,Color="132BD8",Custom=true};
                f.Position="Superscript";
                if(i!=1){f.Case="Small caps";f.Tracking=0.5;f.Kern=12;f.DoubleStrike=true;f.Strike=false;}
                if(i==0)f.Scale=95;
                lib.Fonts[i]=f;
                string path=Path.Combine(testPath,"Typography"+Files.Extensions[i]);
                Files.Create(Files.Template(i),path,f);
                bool protectedFile=false;
                try{Files.Create(Files.Template(i),path,f);}catch(IOException){protectedFile=true;}
                Assert(protectedFile,"overwrite prevention");
                using(var zip=ZipFile.OpenRead(path)){
                    string entry=new[]{"word/styles.xml","xl/styles.xml","ppt/slideMasters/slideMaster1.xml"}[i];
                    using(var reader=new StreamReader(zip.GetEntry(entry).Open())){
                        var markup=reader.ReadToEnd();
                        Assert(markup.Contains("132BD8") && markup.Contains("Cambria") && markup.Contains(new[]{"\"29\"","\"14.5\"","\"1450\""}[i]),"type settings "+entry);
                        Assert(markup.Contains(new[]{"w:smallCaps","superscript","dblStrike"}[i]),"advanced type settings");
                    }
                }
                lib.Remember(path);lib.Pins.Add(path);
            }
            foreach(string t in Directory.GetFiles(Path.Combine(Files.Root,"Templates"))){
                string path=Path.Combine(testPath,Path.GetFileName(t));Files.Create(t,path,null);
                Assert(File.ReadAllBytes(t).SequenceEqual(File.ReadAllBytes(path)),"template copy");
            }
            foreach(string t in Directory.GetFiles(testPath,"*.*x"))using(var zip=ZipFile.OpenRead(t)){
                Assert(FontCheck.Inspect(t).Count>0,"font scan "+t);
                foreach(var entry in zip.Entries.Where(e=>e.Name.EndsWith(".xml")))using(var input=entry.Open())XDocument.Load(input);
            }
            lib.Save();lib=Library.Load();
            Assert(lib.Pins.Count==3 && lib.Recent.Count==3 && lib.Fonts.Length==3 && lib.Fonts.All(f=>f.Size==14.5),"persisted settings");
            new XElement("recents",new XElement("file",new XAttribute("path",Path.Combine(testPath,"Monthly budget.xlsx")))).Save(Library.EditorHistory);
            Assert(lib.Sync()&&lib.Recent.Count==4&&!lib.Sync(),"history refresh");
            Console.WriteLine("Font checks, advanced effects and recent file sync OK");
            Console.WriteLine("15 OOXML packages, protected originals and library OK in "+watch.ElapsedMilliseconds+" ms");
            var app=new Application();
            var preview=new Library();
            preview.Fonts[0]=new FontSpec{Family=System.Windows.Media.Fonts.SystemFontFamilies.Any(x=>x.Source==Urdu.Microsoft)?Urdu.Microsoft:Urdu.Noto,Custom=true,Size=18};
            var screenshots=new Home(preview,0);
            screenshots.RenderPreview(testPath,0,"Home.png");
            screenshots.RenderPreview(testPath,6,"Urdu-preview.png");
            var iterations=new Home(lib,0);
            iterations.ExerciseNavigation();
            Console.WriteLine("Navigation, history redraw and search OK");
            for(int i=0;i<=6;i++){
                watch.Restart();
                var window=new Home(lib,i);
                window.Measure(new Size(1000,720));window.Arrange(new Rect(0,0,1000,720));window.UpdateLayout();
                Console.WriteLine("Screen "+i+" OK: "+watch.ElapsedMilliseconds+" ms");
            }
        }
    }
}
