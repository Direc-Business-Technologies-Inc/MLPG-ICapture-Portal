using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DirecLayer
{
    public class DirectoryAccess
    {

        public static void CreateDirectory(string path)
        {
            if (!ifExists(path))
            {
                Directory.CreateDirectory(path);
            }
        }

        public static bool ifExists(string path)
        {
            if (Directory.Exists(path))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static void MoveFile(string sourcePath, string destinationPath)
        {
            if (!ifExists(destinationPath))
            {
                File.Move(sourcePath, destinationPath);
            }
            else
            {
                File.Delete(destinationPath);
                File.Move(sourcePath, destinationPath);
            }
        }
    }
}
