using UnityEngine;
using System;
using System.Collections;
using System.IO;
using System.Text;

namespace Kit.Debugging
{
    public class Debugger
    {
        private static readonly string Filepath = Application.persistentDataPath + "/Debugging.txt";
        
        public static void Log(string message)
        {
            DateTime now = DateTime.Now;
            
            File.AppendAllText(Filepath, now + ": " + message + Environment.NewLine);
        }
    }
}