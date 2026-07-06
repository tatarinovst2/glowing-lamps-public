using System;
using UnityEngine;

namespace Kit.IO
{
    public static class Pathk
    {
        public static string AddExtension(string path, string extension)
        {
            if (path.EndsWith(extension))
            {
                return path;
            }
            
            return path + extension;
        }
        
        public static string CreatePath(string path1, string path2)
        {
            return System.IO.Path.Combine(path1, path2);
        }
        
        public static string CreatePath(string path1, string path2, string path3)
        {
            return CreatePath(path1, CreatePath(path2, path3));
        }
        
        public static string CreatePath(string path1, string path2, string path3, string path4)
        {
            return CreatePath(path1, CreatePath(path2, CreatePath(path3, path4)));
        }
        
        public static string CreatePath(string path1, string path2, string path3, string path4, string path5)
        {
            return CreatePath(path1, CreatePath(path2, CreatePath(path3, CreatePath(path4, path5))));
        }
        
        public static string RemoveExtension(string path)
        {
            int lastSlashIndex = path.LastIndexOf('/');
            
            if (lastSlashIndex == -1)
            {
                lastSlashIndex = 0;
            }
            
            int lastDotIndex = path.LastIndexOf('.');
            
            if (lastDotIndex > lastSlashIndex)
            {
                return path.Substring(0, lastDotIndex);
            }
            
            return path;
        }

        public static string ConvertPathToAssetPath(string path)
        {
            int indexOfAssets = path.IndexOf("Assets", StringComparison.Ordinal);
            
            if (indexOfAssets == -1)
            {
                Debug.LogError($"Path {path} does not exist in the Assets folder.");
                
                throw new System.Exception();
            }
            
            return path.Substring(indexOfAssets);
        }
    }
}