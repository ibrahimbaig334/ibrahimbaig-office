using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Microsoft.Win32;
using System.Diagnostics;

namespace IbrahimBaigOffice {
    partial class Home : Visuals {
        readonly Library library;
        readonly StackPanel body=new StackPanel(), nav=new StackPanel();
        StackPanel files;
        readonly ScrollViewer scroll=new ScrollViewer{VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
        readonly TextBox search=new TextBox();
        readonly string[] titles={"Home","Pinned","Templates","Documents","Spreadsheets","Presentations","Font defaults"};
        readonly string[] symbols={"E80F","E718","ECA5"};
        readonly string[] templates={"Project brief.docx","Monthly budget.xlsx","Project pitch.pptx","Meeting notes.docx","Project tracker.xlsx","Quarterly review.pptx"};
        int page=-1,filter=-1;
        bool drawing;
        int Kind{get{return page>=3&&page<=5?page-3:-1;}}
        public Home(Library lib,int initial){
            library=lib;
            Title="Ibrahim Baig Office";FontFamily=new FontFamily("Segoe UI");FontSize=14;
            WindowStartupLocation=WindowStartupLocation.CenterScreen;
            Width=Math.Min(1160,SystemParameters.WorkArea.Width);Height=Math.Min(824,SystemParameters.WorkArea.Height);
            MinWidth=840;MinHeight=540;
            UseLayoutRounding=true;Background=B("#F7F9FC");
            TextOptions.SetTextFormattingMode(this,TextFormattingMode.Display);
            var root=new DockPanel();
            var rail=new DockPanel{Width=210,Margin=new Thickness(0,0,0,0)};
            var side=Box(rail,"White",0,Line);side.BorderThickness=new Thickness(0,0,1,0);
            DockPanel.SetDock(side,Dock.Left);root.Children.Add(side);
            var brand=new StackPanel();
            brand.Children.Add(T("Ibrahim Baig",19,Ink,true));
            brand.Children.Add(T("Office",15,Blue,true));
            var logo=M(Row(M(Mark(-1,39),0,0,10),brand),19,16,0,22);
            DockPanel.SetDock(logo,Dock.Top);rail.Children.Add(logo);
            var bottom=M(new StackPanel(),12,0,12,12);DockPanel.SetDock(bottom,Dock.Bottom);rail.Children.Add(bottom);
            bottom.Children.Add(Link("Font defaults","E8D2",()=>ShowPage(6)));
            bottom.Children.Add(Link("Check file fonts","E8D4",()=>CheckFonts()));
            bottom.Children.Add(Link("Editor hub","E713",()=>Files.Run("")));
            bottom.Children.Add(M(T("Powered by ONLYOFFICE",11,Muted),14,12,0,5));
            rail.Children.Add(M(nav,12));
            scroll.Content=body;root.Children.Add(scroll);
            body.MaxWidth=1180;body.Margin=new Thickness(32,21,32,28);
            Content=root;
            search.BorderThickness=new Thickness(0);search.Background=Brushes.Transparent;search.VerticalContentAlignment=VerticalAlignment.Center;
            search.FontSize=14;search.Foreground=B(Ink);
            System.Windows.Automation.AutomationProperties.SetName(search,"Search recent files and templates");
            search.TextChanged+=delegate{if(!drawing)RenderSearch();};
            search.KeyDown+=(s,e)=>{
                if(e.Key==Key.Escape)search.Clear();
                if(e.Key==Key.Enter){
                    var p=VisibleFiles().FirstOrDefault();
                    if(p!=null && page!=2)Safe(()=>Open(p));
                    else {var match=Templates().FirstOrDefault();if(match!=null)Safe(()=>FromTemplate(match));}
                }
            };
            PreviewKeyDown+=(s,e)=>{
                if(Keyboard.Modifiers!=ModifierKeys.Control)return;
                if(e.Key==Key.O)Safe(Browse);
                else if(e.Key==Key.N)Safe(()=>New(Math.Max(Kind,0)));
                else if(e.Key==Key.F){if(page==6)ShowPage(0);search.Focus();search.SelectAll();}
                else if(e.Key>=Key.D1 && e.Key<=Key.D3)Safe(()=>New((int)e.Key-(int)Key.D1));
                else return;
                e.Handled=true;
            };
            AllowDrop=true;
            DragOver+=(s,e)=>{e.Effects=e.Data.GetDataPresent(DataFormats.FileDrop)?DragDropEffects.Copy:DragDropEffects.None;e.Handled=true;};
            Drop+=(s,e)=>{var paths=e.Data.GetData(DataFormats.FileDrop) as string[];if(paths!=null)foreach(var p in paths)Safe(()=>Open(p));};
            Activated+=delegate{
                Safe(()=>{
                    if(File.Exists(Library.State)){
                        var latest=Library.Load();library.Pins=latest.Pins;library.Recent=latest.Recent;
                        library.Hidden=latest.Hidden;library.Fonts=latest.Fonts;
                    }
                    library.Sync();
                    if(page!=6&&page>=0)RenderSearch();
                });
            };
            ShowPage(initial);
        }
        void Browse(){
            var dialog=new OpenFileDialog{Filter=Files.Filter,Multiselect=true,CheckFileExists=true};
            if(dialog.ShowDialog(this)==true)foreach(var p in dialog.FileNames)Open(p);
        }
        void Open(string path,string mode=""){
            Files.Open(path,mode);library.Remember(path);
            if(page!=6)RenderSearch();
        }
        internal void New(int kind){
            var spec=library.Fonts[kind];
            if(!spec.Custom)Files.Run(Files.Commands[kind]);
            else Create(kind,Files.Template(kind,spec),Files.Names[kind],spec);
        }
        void FromTemplate(string name){
            Create(Files.Kind(name),Path.Combine(Files.Root,"Templates",name),Path.GetFileNameWithoutExtension(name),null);
        }
        void Create(int kind,string source,string suggested,FontSpec spec){
            string ext=Files.Extensions[kind];
            var dialog=new SaveFileDialog{Title="Save a new copy",AddExtension=true,DefaultExt=ext,FileName=suggested+ext,
                Filter=Files.Names[kind]+" (*"+ext+")|*"+ext,OverwritePrompt=false};
            while(dialog.ShowDialog(this)==true){
                if(File.Exists(dialog.FileName)||!String.Equals(Path.GetExtension(dialog.FileName),ext,StringComparison.OrdinalIgnoreCase)){
                    MessageBox.Show(this,"Choose an unused file name ending in "+ext+".","Save a new copy");continue;
                }
                Files.Create(source,dialog.FileName,spec);Open(dialog.FileName);return;
            }
        }
        void ShowPage(int next){
            drawing=true;page=next;filter=-1;nav.Children.Clear();body.Children.Clear();search.Clear();scroll.ScrollToTop();
            for(int i=0;i<6;i++){
                int j=i;
                if(i==3){
                    var open=Link("Open file","E8E5",Browse);open.ToolTip="Ctrl+O";nav.Children.Add(open);
                    nav.Children.Add(M(T("APPS",11,Muted,true),14,23,0,8));
                }
                FrameworkElement icon=i<3?(FrameworkElement)Icon(symbols[i],17,page==i?Blue:Muted):Mark(i-3,22);
                icon.Width=22;
                var btn=Btn(titles[i],Row(M(icon,3,0,10),T(titles[i],14,page==i?Blue:Ink,page==i)),()=>ShowPage(j));
                if(page==i)btn.Background=B("#E7F0FF");
                btn.Height=43;nav.Children.Add(M(btn,0,0,0,2));
            }
            var title=T(titles[page],30,Ink,true);
            if(page==6){body.Children.Add(title);FontPage();drawing=false;return;}
            var old=search.Parent as Panel;if(old!=null)old.Children.Remove(search);
            var input=new Grid();
            var hint=T(page==2?"Search templates":"Search files",14,Muted);hint.IsHitTestVisible=false;
            input.Children.Add(hint);input.Children.Add(search);
            search.Tag=hint;
            var searchBox=Box(Pair(input,Icon("E721",16,Muted)),"White",20,Line);
            searchBox.Padding=new Thickness(16,0,15,0);searchBox.Width=244;searchBox.Height=39;
            body.Children.Add(M(Pair(title,searchBox),0,0,0,21));
            drawing=false;RenderSearch();
        }
        IEnumerable<string> VisibleFiles(){
            return library.Recent.Where(p=>(page!=1||library.Pins.Contains(p))&&(Kind<0||Files.Kind(p)==Kind)
                && p.IndexOf(search.Text.Trim(),StringComparison.OrdinalIgnoreCase)>=0);
        }
        IEnumerable<string> Templates(){
            return templates.Where(p=>(Kind<0||Files.Kind(p)==Kind)&&(filter<0||Files.Kind(p)==filter)
                && p.IndexOf(search.Text.Trim(),StringComparison.OrdinalIgnoreCase)>=0);
        }
        void RenderSearch(){
            ((TextBlock)search.Tag).Visibility=search.Text.Length>0?Visibility.Hidden:Visibility.Visible;
            if(body.Children.Count>1)body.Children.RemoveRange(1,body.Children.Count-1);
            bool query=search.Text.Trim().Length>0;
            if(page!=1&&!query && page!=2){
                body.Children.Add(M(Pair(T("Create new",19,Ink,true),Link("Open file","E8E5",Browse,true)),0,0,0,12));
                var row=Columns();row.Rows=1;
                if(Kind<0){for(int i=0;i<3;i++)row.Children.Add(NewCard(i));}
                else{
                    row.Children.Add(NewCard(Kind));
                    foreach(var file in Templates())row.Children.Add(Card(file));
                }
                body.Children.Add(row);
            }
            if(page==2){
                var filters=Row();
                for(int i=-1;i<3;i++){
                    int index=i;string name=i<0?"All":titles[i+3];
                    var opt=Btn(name,M(T(name,14,i==filter?Blue:Muted,i==filter),6,0,6),()=>{filter=index;RenderSearch();});
                    if(i==filter)opt.Background=B("#DFEAFF");
                    filters.Children.Add(M(opt,0,0,5));
                }
                body.Children.Add(M(filters,0,0,0,20));
            }
            if((page==0||page==2||query&&page!=1)&&Templates().Any()){
                if(page!=2)body.Children.Add(M(Pair(T("Templates",19,Ink,true),Link("All templates","E8A9",()=>ShowPage(2))),0,15,0,9));
                var gallery=Columns();
                foreach(var file in Templates().Take(page==2||query?6:3))gallery.Children.Add(Card(file));
                body.Children.Add(gallery);
            }else if(page==2)body.Children.Add(T("No templates match your search.",15,Muted));
            if(page==2)return;
            if(page!=1)body.Children.Add(M(Pair(T("Recent files",19,Ink,true),Link("Pinned","E718",()=>ShowPage(1))),0,11,0,8));
            files=new StackPanel();body.Children.Add(Box(files,"White",10,Line));
            foreach(var path in VisibleFiles())FileRow(path);
            if(files.Children.Count==0){
                var txt=query?"No matching files":page==1?"No pinned files yet":"No recent files yet";
                var detail=query?"Try a different name.":page==1?"Pin a recent file to keep it here.":"Open a file or drop it here to get started.";
                var msg=new StackPanel();msg.Children.Add(T(txt,15,Ink,true));msg.Children.Add(M(T(detail,13,Muted),0,4));
                files.Children.Add(M(Pair(Row(M(Icon(page==1?"E718":"E8B7",29,Blue),0,0,17),msg),Link("Browse","E8E5",Browse,true)),20,21,20,21));
            }
        }
        Button NewCard(int k){
            var panel=new Grid();
            var stack=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
            var icon=Mark(k,53);icon.HorizontalAlignment=HorizontalAlignment.Left;stack.Children.Add(icon);
            var label="Blank "+Files.Names[k].ToLowerInvariant();
            stack.Children.Add(M(T(label,16,Ink,true),0,10));
            stack.Children.Add(M(T(Files.Extensions[k].Substring(1).ToUpperInvariant(),12,Accent[k],true),0,3));
            panel.Children.Add(M(stack,18));
            var plus=Icon("E710",17,Accent[k]);plus.HorizontalAlignment=HorizontalAlignment.Right;plus.VerticalAlignment=VerticalAlignment.Top;
            panel.Children.Add(M(plus,0,18,18));panel.Height=151;
            var card=Btn(label,panel,()=>New(k),false,0);card.Background=B(Tint[k]);card.ToolTip="Ctrl+"+(k+1);
            return M(card,7,0,7,8);
        }
        Button Card(string file){
            int k=Files.Kind(file);string label=Path.GetFileNameWithoutExtension(file);
            var stack=new StackPanel();stack.Children.Add(Preview(k,Array.IndexOf(templates,file)<3?1:2));
            stack.Children.Add(M(Row(M(Mark(k,21),0,0,8),T(label,14,Ink,true)),13,9,0,9));
            return M(Btn(label,stack,()=>FromTemplate(file),true,0),7,0,7,10);
        }
        void FileRow(string p){
            var k=Files.Kind(p);if(k<0)return;
            var text=new StackPanel();text.Children.Add(T(Path.GetFileName(p),14,Ink,true));text.Children.Add(T(Path.GetDirectoryName(p),12,Muted));
            var name=new DockPanel();var icon=M(Mark(k,33),2,0,13);DockPanel.SetDock(icon,Dock.Left);name.Children.Add(icon);name.Children.Add(text);
            var open=Btn(p,name,()=>Open(p));open.ToolTip=p;
            bool pinned=library.Pins.Contains(p);
            var pin=Btn(pinned?"Unpin":"Pin",Icon(pinned?"E77A":"E718",16,pinned?Blue:Muted),()=>{
                if(pinned)library.Pins.Remove(p);else library.Pins.Add(p);library.Save();RenderSearch();
            });pin.ToolTip=pinned?"Unpin":"Pin";
            var menu=new ContextMenu();
            Action<string,Action> item=(label,action)=>{var m=new MenuItem{Header=label};m.Click+=delegate{Safe(action);};menu.Items.Add(m);};
            item("Open",()=>Open(p));
            if(Files.Extensions.Contains(Path.GetExtension(p).ToLowerInvariant())){
                item("Open read-only",()=>Open(p,"--view="));
                item("Check file fonts",()=>CheckFonts(p));
            }
            if(p.EndsWith(".docx",StringComparison.OrdinalIgnoreCase))item("Track changes",()=>Open(p,"--review="));
            item("Open folder",()=>Process.Start("explorer.exe","/select,\""+p+"\""));
            item("Remove from list",()=>{library.Recent.Remove(p);library.Pins.Remove(p);library.Hidden.Add(p);library.Save();RenderSearch();});
            var more=Btn("More actions",Icon("E712",18),()=>menu.IsOpen=true);
            open.ContextMenu=menu;menu.PlacementTarget=more;
            files.Children.Add(M(Pair(open,Row(pin,more)),5,2,10,2));
        }
    }
}
