using System;
using System.Linq;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Controls.Primitives;
using System.Text.RegularExpressions;

namespace IbrahimBaigOffice {
    static class Urdu {
        internal const string Microsoft="Urdu Typesetting", Noto="Noto Nastaliq Urdu";
        internal const string Preview="ابراہیم بیگ آفس میں خوش آمدید۔ اردو ہماری زبان ہے۔";
        internal static readonly string Folder=System.IO.Path.Combine(Files.Root,"Engine","fonts","Nastaliq");
        internal static bool Bundled{get{return System.IO.File.Exists(System.IO.Path.Combine(Folder,"NotoNastaliqUrdu-Regular.ttf"));}}
        internal static bool IsFamily(string name){return name==Noto||name==Microsoft;}
        internal static FontFamily Resolve(string name){
            return name==Noto && Bundled ? new FontFamily(new Uri(Folder+System.IO.Path.DirectorySeparatorChar),"./#"+Noto) : new FontFamily(name);
        }
    }
    partial class Home {
        static string[] names;
        int fontKind=0;
        void FontPage(){
            if(names==null)names=Fonts.SystemFontFamilies.Select(face=>face.Source)
                .Concat(Urdu.Bundled?new[]{Urdu.Noto}:new string[0]).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(s=>s).ToArray();
            body.Children.Add(M(T("Set the starting style for each kind of blank file. Existing files and templates keep their own styles.",14,Muted),0,8,0,23));
            var options=Columns();
            for(int i=0;i<3;i++){
                int j=i;string title=titles[i+3];
                var tab=Btn(title,Row(M(Mark(i,27),3,0,10),T(title,14,Ink,true)),()=>{fontKind=j;ShowPage(6);},true);
                if(fontKind==i){tab.Background=B(Tint[i]);tab.BorderBrush=B(Accent[i]);}
                options.Children.Add(M(tab,7,0,7,17));
            }
            body.Children.Add(options);
            var f=library.Fonts[fontKind];
            var panel=new StackPanel();
            var card=Box(panel,"White",12,Line);card.Padding=new Thickness(24);
            body.Children.Add(card);
            var family=new ComboBox{IsEditable=true,ItemsSource=names,Text=f.Family,Height=35,VerticalContentAlignment=VerticalAlignment.Center,MaxDropDownHeight=320};
            var sizes=new ComboBox{IsEditable=true,ItemsSource=new[]{"8","9","10","10.5","11","12","14","16","18","20","22","24","26","28","32","36","40","44","48","54","60","66","72","96"},
                Text=f.Size.ToString(CultureInfo.InvariantCulture),Width=98,Height=35,VerticalContentAlignment=VerticalAlignment.Center};
            var color=new TextBox{Text="#"+f.Color,Width=112,Height=35,VerticalContentAlignment=VerticalAlignment.Center,Padding=new Thickness(8,0,0,0)};
            var kinds=fontKind==1?new[]{"None","Single","Double","Single accounting","Double accounting"}:new[]{"None","Single","Double","Words","Dotted","Dashed","Wavy"};
            var under=new ComboBox{ItemsSource=kinds,SelectedValue=f.Underline,Width=fontKind==1?157:116,Height=35,VerticalContentAlignment=VerticalAlignment.Center};
            Func<string,Control,StackPanel> field=(n,control)=>{
                var stack=new StackPanel();stack.Children.Add(M(T(n,13,Muted),0,0,0,6));stack.Children.Add(control);
                System.Windows.Automation.AutomationProperties.SetName(control,n);return stack;
            };
            var preferred=names.Contains(Urdu.Microsoft)?Urdu.Microsoft:Urdu.Noto;
            var urdu=Link("Use Urdu","E8D2",()=>{
                family.SelectedItem=preferred;family.Text=preferred;
                sizes.Text=fontKind==2?"24":"18";
            },true);
            urdu.ToolTip=preferred;urdu.IsEnabled=names.Contains(preferred);
            panel.Children.Add(Pair(T("Font",19,Ink,true),Row(M(T(preferred,13,Muted),0,0,10),urdu)));
            panel.Children.Add(M(Pair(field("Family  ·  "+names.Length+" available",family),Row(
                M(field("Size (pt)",sizes),14),M(field("Underline",under),14),M(field("Color (hex)",color),14))),0,16,0,20));
            Func<string,bool,CheckBox> check=(name,value)=>new CheckBox{Content=name,IsChecked=value,VerticalContentAlignment=VerticalAlignment.Center,Margin=new Thickness(0,0,22,0)};
            var bold=check("Bold",f.Bold);var italic=check("Italic",f.Italic);var strike=check("Strikethrough",f.Strike);
            bold.FontWeight=FontWeights.Bold;italic.FontStyle=FontStyles.Italic;
            var effects=Row(bold,italic,strike);
            var twice=check("Double strikethrough",f.DoubleStrike);
            if(fontKind!=1)effects.Children.Add(twice);
            strike.Checked+=delegate{twice.IsChecked=false;};twice.Checked+=delegate{strike.IsChecked=false;};
            panel.Children.Add(effects);
            var position=new ComboBox{ItemsSource=new[]{"Normal","Superscript","Subscript"},SelectedValue=f.Position,Height=32};
            var caps=new ComboBox{ItemsSource=new[]{"Normal","All caps","Small caps"},SelectedValue=f.Case,Height=32};
            Func<double,TextBox> number=value=>new TextBox{Text=value.ToString(CultureInfo.InvariantCulture),Height=32,Padding=new Thickness(5),VerticalContentAlignment=VerticalAlignment.Center};
            var tracking=number(f.Tracking);var kern=number(f.Kern);var scale=number(f.Scale);
            var extra=new UniformGrid{Rows=1,MaxWidth=700};
            extra.Children.Add(M(field("Position",position),0,0,8));
            if(fontKind!=1){
                extra.Children.Add(M(field("Case",caps),0,0,8));
                extra.Children.Add(M(field("Spacing (pt)",tracking),0,0,8));
                extra.Children.Add(M(field("Kern from (pt)",kern),0,0,8));
                if(fontKind==0)extra.Children.Add(field("Scale (%)",scale));
            }
            var notes=T(fontKind==1?"Position applies to text cells where supported.":"Use negative spacing to condense text. Zero kerning keeps the template setting.",12,Muted);
            var advanced=new StackPanel();advanced.Children.Add(M(extra,0,10));advanced.Children.Add(M(notes,0,7));
            var toggle=new Expander{Header="Advanced typography",Content=advanced,IsExpanded=false};
            panel.Children.Add(M(toggle,0,17));
            const string english="The quick brown fox jumps over the lazy dog.  0123456789";
            var sample=new TextBox{Text=english,AcceptsReturn=true,TextWrapping=TextWrapping.Wrap,
                Background=Brushes.Transparent,VerticalContentAlignment=VerticalAlignment.Center,HorizontalContentAlignment=HorizontalAlignment.Center,
                TextAlignment=TextAlignment.Center,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,BorderThickness=new Thickness(0),Padding=new Thickness(14),Height=128};
            panel.Children.Add(M(T("Preview  ·  type to test",13,Muted),0,24,0,7));panel.Children.Add(Box(sample,"#F7F9FC",8,Line));
            var status=M(T("",13,Muted),0,12,0,8);panel.Children.Add(status);
            var help=T(fontKind==2?"Slide text scales from an 18 pt base to keep the title and body hierarchy.":"Choose a save location when creating a blank file with custom defaults.",13,Muted);
            panel.Children.Add(help);
            Func<FontSpec> read=()=>{
                double size;
                string hex=color.Text.Trim().TrimStart('#').ToUpperInvariant();
                string name=names.FirstOrDefault(s=>s.Equals(family.Text.Trim(),StringComparison.OrdinalIgnoreCase));
                if(name==null)throw new FormatException("Select an installed font family.");
                if(!Double.TryParse(sizes.Text.Replace(',','.'),NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out size) || !(size>=1 && size<=409) || size*2!=Math.Floor(size*2))
                    throw new FormatException("Choose a size from 1 to 409 pt in half-point steps.");
                if(!Regex.IsMatch(hex,"^[0-9A-F]{6}$"))throw new FormatException("Enter six hexadecimal digits, such as #225CC6.");
                double spacing;int threshold,width;
                if(!Double.TryParse(tracking.Text.Replace(',','.'),NumberStyles.Float,CultureInfo.InvariantCulture,out spacing)||!(spacing>=-20 && spacing<=100))
                    throw new FormatException("Spacing must be between −20 and 100 points.");
                if(!Int32.TryParse(kern.Text,out threshold)||threshold<0||threshold>400)throw new FormatException("Set the kerning threshold from 0 to 400 points.");
                if(!Int32.TryParse(scale.Text,out width)||width<1||width>600)throw new FormatException("Set character scale from 1 to 600 percent.");
                return new FontSpec{Family=name,Size=size,Bold=bold.IsChecked==true,Italic=italic.IsChecked==true,Strike=strike.IsChecked==true,
                    DoubleStrike=twice.IsChecked==true,Case=(string)caps.SelectedValue,Position=(string)position.SelectedValue,Scale=width,Tracking=spacing,Kern=threshold,
                    Color=hex,Underline=(string)under.SelectedItem,Custom=true};
            };
            Action refresh=()=>{
                try{
                    var style=read();
                    bool rtl=Urdu.IsFamily(style.Family);
                    if(sample.Text==english || sample.Text==Urdu.Preview)sample.Text=rtl?Urdu.Preview:english;
                    sample.FlowDirection=rtl?FlowDirection.RightToLeft:FlowDirection.LeftToRight;
                    sample.Language=System.Windows.Markup.XmlLanguage.GetLanguage(rtl?"ur-PK":"en-US");
                    sample.Foreground=B("#"+style.Color);sample.FontFamily=Urdu.Resolve(style.Family);
                    sample.FontSize=Math.Min(style.Size*4/3,96);sample.FontWeight=style.Bold?FontWeights.Bold:FontWeights.Normal;
                    sample.FontStyle=style.Italic?FontStyles.Italic:FontStyles.Normal;
                    var lines=new TextDecorationCollection();
                    if(style.Strike||style.DoubleStrike)lines.Add(TextDecorations.Strikethrough[0]);
                    if(style.DoubleStrike){var line=TextDecorations.Strikethrough[0].Clone();line.PenOffset=2;line.PenOffsetUnit=TextDecorationUnit.Pixel;lines.Add(line);}
                    if(style.Underline!="None")lines.Add(TextDecorations.Underline[0]);
                    if(style.Underline.StartsWith("Double")){var ln=TextDecorations.Underline[0].Clone();ln.PenOffset=2;ln.PenOffsetUnit=TextDecorationUnit.Pixel;lines.Add(ln);}
                    sample.TextDecorations=lines;
                    status.Text=style.Size>72?"Preview limited to 72 pt. The file uses your chosen size.":"Preview shows basic styling. Check advanced effects in the editor.";status.Foreground=B(Muted);
                }catch(FormatException e){status.Text=e.Message;status.Foreground=B("#AD301E");}
            };
            foreach(var c in new[]{family,sizes})c.AddHandler(TextBoxBase.TextChangedEvent,new TextChangedEventHandler(delegate{Dispatcher.BeginInvoke(refresh);}));
            color.TextChanged+=delegate{refresh();};under.SelectionChanged+=delegate{refresh();};
            foreach(var cb in new[]{bold,italic,strike,twice})cb.Click+=delegate{refresh();};
            foreach(var tb in new[]{tracking,kern,scale})tb.TextChanged+=delegate{refresh();};
            var save=Link("Save defaults","E74E",()=>{
                library.Fonts[fontKind]=read();library.Save();status.Text="Saved for new "+titles[fontKind+3].ToLowerInvariant()+".";status.Foreground=B("#107453");
            },true);save.Background=B("#E3EEFF");
            var reset=Link("Reset","E777",()=>{library.Fonts[fontKind]=new FontSpec{Size=fontKind==2?18:11};library.Save();ShowPage(6);});
            var create=Link("Save and create","E710",()=>{library.Fonts[fontKind]=read();library.Save();New(fontKind);},true);
            panel.Children.Add(M(Pair(reset,Row(save,M(create,9))),0,20));
            refresh();
        }
    }
}
