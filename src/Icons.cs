using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.IO;
using System.Collections.Generic;

namespace IbrahimBaigOffice {
    class Icons : Visuals {
        [STAThread] static void Main(){
            for(int i=-1;i<3;i++){
                var icons=new List<byte[]>();
                int[] sizes={16,24,32,48,64,128,256};
                foreach(int size in sizes){
                    var art=Mark(i,size);
                    art.Measure(new Size(size,size));art.Arrange(new Rect(0,0,size,size));art.UpdateLayout();
                    var bitmap=new RenderTargetBitmap(size,size,96,96,PixelFormats.Pbgra32);
                    bitmap.Render(art);
                    var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bitmap));
                    using(var buffer=new MemoryStream()){png.Save(buffer);icons.Add(buffer.ToArray());}
                }
                using(var writer=new BinaryWriter(File.Create(Path.Combine(".build","Icon"+(i+1)+".ico")))){
                    writer.Write((short)0);writer.Write((short)1);writer.Write((short)sizes.Length);
                    int offset=6+sizes.Length*16;
                    for(int j=0;j<sizes.Length;j++){
                        byte size=(byte)sizes[j];
                        writer.Write(size);writer.Write(size);writer.Write((short)0);writer.Write((short)1);writer.Write((short)32);
                        writer.Write(icons[j].Length);writer.Write(offset);offset+=icons[j].Length;
                    }
                    foreach(var icon in icons)writer.Write(icon);
                }
            }
        }
    }
}
