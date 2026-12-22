using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Markup;
using System.Windows.Shapes;
using System.Windows.Input;
using System.Windows.Media.Effects;
using System.Windows.Automation;
using System.Windows.Controls.Primitives;
using System.Collections.Generic;
using System.Linq;

namespace IbrahimBaigOffice {
    class Visuals : Window {
        protected const string Ink="#182339",Muted="#5D697E",Blue="#225CC6",Line="#DFE4EC";
        protected static string[] Accent={"#205BB8","#107453","#BC4425","#BA2730"};
        protected static string[] Tint={"#E3EEFF","#DDF4E9","#FDE9DF","#FDEBED"};
        static Dictionary<string,Brush> palette=new Dictionary<string,Brush>();
        protected static Brush B(string hex){
            Brush b;
            if(!palette.TryGetValue(hex,out b)){
                b=(Brush)new BrushConverter().ConvertFromString(hex);b.Freeze();palette[hex]=b;
            }
            return b;
        }
        protected static TextBlock T(string value,double size=14,string color=Ink,bool strong=false){
            return new TextBlock{Text=value,FontSize=size,Foreground=B(color),FontWeight=strong?FontWeights.SemiBold:FontWeights.Normal,
                VerticalAlignment=VerticalAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis};
        }
        protected new static TextBlock Icon(string hex,double size=17,string color=Muted){
            var t=T(Char.ConvertFromUtf32(Convert.ToInt32(hex,16)),size,color);
            t.FontFamily=new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets");return t;
        }
        protected static StackPanel Row(params UIElement[] items){
            var s=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};
            foreach(var i in items)s.Children.Add(i);return s;
        }
        protected static TElement M<TElement>(TElement el,double l=0,double t=0,double r=0,double b=0) where TElement:FrameworkElement{
            el.Margin=new Thickness(l,t,r,b);return el;
        }
        protected static Border Box(UIElement el,string bg="White",double radius=9,string stroke=null){
            return new Border{Child=el,CornerRadius=new CornerRadius(radius),Background=B(bg),BorderThickness=new Thickness(stroke==null?0:1),BorderBrush=stroke==null?null:B(stroke)};
        }
        protected static Grid Pair(FrameworkElement left,FrameworkElement right){
            var g=new Grid();g.ColumnDefinitions.Add(new ColumnDefinition());g.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
            Grid.SetColumn(right,1);g.Children.Add(left);g.Children.Add(right);return g;
        }
        static ControlTemplate template=(ControlTemplate)XamlReader.Parse(@"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='Button'>
          <Border Name='surface' CornerRadius='9' BorderThickness='{TemplateBinding BorderThickness}' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' Padding='{TemplateBinding Padding}'>
            <ContentPresenter VerticalAlignment='Center' HorizontalAlignment='Stretch'/>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='surface' Property='Background' Value='#EEF4FF'/><Setter TargetName='surface' Property='BorderBrush' Value='#8CABE5'/></Trigger>
            <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='surface' Property='BorderBrush' Value='#245BC7'/></Trigger>
            <Trigger Property='IsPressed' Value='True'><Setter TargetName='surface' Property='Background' Value='#DCE9FF'/></Trigger>
          </ControlTemplate.Triggers></ControlTemplate>");
        protected static void Safe(Action action){
            try{action();}catch(Exception e){MessageBox.Show(e.Message,"Ibrahim Baig Office",MessageBoxButton.OK,MessageBoxImage.Warning);}
        }
        protected static Button Btn(string label,UIElement el,Action click,bool border=false,int pad=9){
            var button=new Button{Content=el,Template=template,Background=B(border?"White":"Transparent"),
                BorderThickness=new Thickness(1),BorderBrush=B(border?Line:"Transparent"),Padding=new Thickness(pad),
                Cursor=Cursors.Hand};
            AutomationProperties.SetName(button,label);
            button.Click+=delegate{Safe(click);};return button;
        }
        protected static Button Link(string label,string symbol,Action click,bool border=false){
            return Btn(label,Row(M(Icon(symbol,16,Blue),4,0,9),M(T(label,14,Blue,true),0,0,4)),click,border);
        }
        protected static UniformGrid Columns(){return new UniformGrid{Columns=3,Margin=new Thickness(-7,0,-7,0)};}
        protected static FrameworkElement Mark(int kind,int size){
            var panel=new Canvas{Width=56,Height=56};
            string main=kind<0?Blue:Accent[kind],light=kind<0?"#68ABFF":new[]{"#559FFD","#43B78A","#FF8453","#E97172"}[kind];
            Action<double,double,double,double,string,double> block=(x,y,w,h,c,r)=>{
                var shape=new Rectangle{Width=w,Height=h,Fill=B(c),RadiusX=r,RadiusY=r};
                Canvas.SetLeft(shape,x);Canvas.SetTop(shape,y);panel.Children.Add(shape);
            };
            if(kind<0){
                foreach(var p in new[]{"M4 19 L29 4 52 15 27 30 Z","M4 24 L27 35 52 20 52 30 27 45 4 34 Z","M4 39 L27 50 43 40 43 46 27 56 4 45 Z"}){
                    panel.Children.Add(new Path{Data=Geometry.Parse(p),Fill=B(new[]{light,main,"#163875"}[panel.Children.Count])});
                }
            }else{
                block(14,3,39,50,light,5);block(14,20,39,18,main,0);block(14,35,39,18,main,4);
                if(kind==1){block(42,3,1,50,"#91E3BF",0);block(32,3,1,50,"#91E3BF",0);}
                if(kind==2){block(29,11,18,18,"#FFE6D6",10);block(38,9,11,11,main,0);}
                if(kind==0){for(int j=0;j<4;j++)block(32,14+j*8,15,2,"#CCE4FF",0);}
                block(1,14,33,31,main,4);
                var txt=T(new[]{"W","X","P","F"}[kind],22,"White",true);
                txt.Width=33;txt.TextAlignment=TextAlignment.Center;Canvas.SetLeft(txt,1);Canvas.SetTop(txt,13);panel.Children.Add(txt);
            }
            return new Viewbox{Child=panel,Width=size,Height=size,VerticalAlignment=VerticalAlignment.Center};
        }
        protected static FrameworkElement Preview(int k,int variant){
            string c=Accent[k], light=Tint[k];
            var frame=new Grid{Height=112,Background=B(light),ClipToBounds=true};
            var canvas=new Canvas{Width=140,Height=86};
            Action<double,double,double,double,string> bar=(x,y,w,h,color)=>{
                var r=new Rectangle{Width=w,Height=h,Fill=B(color),RadiusX=1,RadiusY=1};
                Canvas.SetLeft(r,x);Canvas.SetTop(r,y);canvas.Children.Add(r);
            };
            if(k==0){
                canvas.Width=76;canvas.Height=96;canvas.Background=B("White");
                bar(9,10,22,3,c);bar(9,18,variant==1?49:56,6,"#253C5B");
                bar(9,29,57,1,light);
                for(int i=0;i<3;i++){
                    bar(9,36+i*18,28-i*3,3,c);
                    bar(9,42+i*18,57,2,"#B4C5DC");bar(9,46+i*18,47-i*4,2,"#B4C5DC");
                }
            }else if(k==1){
                canvas.Background=B("White");bar(0,0,140,17,"#105848");bar(8,6,44,5,"#F9FFFF");
                bar(0,17,140,7,"#C9E8DC");bar(0,29,140,7,"#2C8F70");
                for(int i=0;i<6;i++){
                    if(i%2==0)bar(0,36+7*i,140,7,"#EBF6F1");
                    for(int j=0;j<4;j++) bar(5+j*35,39+i*7,10+(i+j)%3*5,2,j==2&&variant==2?"#6CCDA9":"#9BBEB3");
                }
                bar(0,78,140,8,"#BDEAD7");
            }else{
                canvas.Height=79;canvas.Background=B(variant==1?"#78301E":"#182A4C");
                var a=variant==1?"#FFAB78":"#77D3D4";bar(98,0,42,79,a);
                bar(10,11,24,3,a);bar(10,31,67,7,"White");bar(10,62,39,2,"White");
                for(int j=0;j<3;j++)canvas.Children.Add(new Path{Stroke=B("White"),StrokeThickness=1.6,Data=Geometry.Parse(String.Format("M{0},40 A{1},{1} 0 0 0 {2},40",80+j*5,23-j*5,126-j*5))});
            }
            canvas.HorizontalAlignment=HorizontalAlignment.Center;canvas.VerticalAlignment=VerticalAlignment.Center;
            canvas.Effect=new DropShadowEffect{BlurRadius=10,ShadowDepth=2,Opacity=.18,Color=Colors.DarkSlateGray};
            frame.Children.Add(canvas);
            var clip=new Border{CornerRadius=new CornerRadius(8,8,0,0),Background=frame.Background,Child=frame};
            frame.Background=null;return clip;
        }
    }
}
