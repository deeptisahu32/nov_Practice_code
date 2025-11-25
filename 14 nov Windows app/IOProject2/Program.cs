using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IOProject2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // we can give the path without double slash to not using the double slass we can give @
            //FileInfo file = new FileInfo(@"C:\Users\deeptisa\OneDrive - Infinite Computer Solutions (India) Limited\Desktop\training_session_2\nov\Practice\14 nov Windows app\IOFileCode1\File1.txt");
            //if(file.Exists )
            //{
            //    file.Create().Close();
            //}
            //Console.WriteLine(file.FullName);
            //file.CopyTo("C:\\Users\\deeptisa\\OneDrive - Infinite Computer Solutions (India) Limited\\Desktop\\training_session_2\\nov\\Practice\\14 nov Windows app\\IOFileCode1\\Sample_backup.txt", true);
            //file.MoveTo("C:\\Users\\deeptisa\\OneDrive - Infinite Computer Solutions (India) Limited\\Desktop\\training_session_2\\nov\\Practice\\14 nov Windows app\\IOFileCode1\\sample_moved.txt");

            //specify the directory which we want to manipulate
            string sourcedir = @"C:\Users\deeptisa\OneDrive - Infinite Computer Solutions (India) Limited\Desktop\training_session_2\nov\Practice\14 nov Windows app\IOFileCode1\SampleSource";
            string targetdir = @"C:\Users\deeptisa\OneDrive - Infinite Computer Solutions (India) Limited\Desktop\training_session_2\nov\Practice\14 nov Windows app\IOFileCode1\DestinationSource";
            DirectoryInfo sdi = new DirectoryInfo(sourcedir);
            DirectoryInfo tdi = new DirectoryInfo(targetdir);

            // check id target dir avilbale or not if not create it

            if (!tdi.Exists)
            {
                tdi.Create();
            }

            // copy each file from source directory to destination directory

            foreach (FileInfo fi in sdi.GetFiles())
            {
                fi.CopyTo(Path.Combine(tdi.ToString(), fi.Name), true);
                Console.WriteLine(@"Copying {0}\{1}", tdi.FullName, fi.Name);
            }
        }
    }
    
}
