using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.FileSystem
{
    public class WinFileSystem
    {
        public static string GetTempFileName(string path)
        {
            string extension = FileSystem.WinFileSystem.GetExtension(path);
            string savePath = FileSystem.WinFileSystem.GetDirectoryName(path);

            string randomName = System.IO.Path.GetRandomFileName();
            return FileSystem.WinFileSystem.Copy(path, Path.Combine(savePath, randomName.Replace(FileSystem.WinFileSystem.GetExtension(randomName), extension)));
        }
        public static string GetExtension(string path)
        {
            return System.IO.Path.GetExtension(path);
        }
        public static string GetDirectoryName(string path)
        {
            return System.IO.Path.GetDirectoryName(path);
        }
        public static Boolean Exists(string path)
        {
            return System.IO.File.Exists(path);
        }
        public static string Copy(string fromPath, string toPath)
        {
            if (Exists(fromPath))
            {
                File.Copy(fromPath, toPath, true);
                return toPath;
            }
            return fromPath;

        }
        public static string GetFileName(string path)
        {
            return System.IO.Path.GetFileName(path);
        }
        public static string GetTempFileName()
        {
            return System.IO.Path.GetTempFileName();
        }




    }
}
