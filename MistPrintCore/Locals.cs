using LoggerForServices;
using MistPrintCore.Enums;
using MistPrintCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static MistPrintCore.Enums.Enums;
using static MistPrintCore.Models.FileSystem;

namespace MistPrintCore
{
    public class Locals
    {
        #region constants
        public const string FileDir = @"C:\MistPrint\Files\";
        public const int StartLineCount = 1000;
        public const int LinePullCount = 250;
        #endregion
        public static Core Core { get; set; } = new Core();
        public static Logger MainLogger { get; set; } = new Logger() { LogDir = @"C:\MistPrint\Logs\", DefaultFileName = "ServiceLog" };
        public static Logger PrintLogger { get; set; } = new Logger() { LogDir = @"C:\MistPrint\Logs\", DefaultFileName = "PrintLog" }; 
        public static string CriticalLogPath { get; set; } = @"C:\MistPrint\Logs\"; 
        public static List<string> Joblines { get; set; }
        public static int NextLine { get; set; } = 0;
        public static string FirmawarePath { get; set; } = string.Empty;
        public static string LastCommand { get; set; } = string.Empty;
        public static int BedToSet { get; set; } = -1;
        public static int NozzleToSet { get; set; } = -1;
        public static int FanToSet { get; set; } = -1;
        public static string ManualCommand { get; set; } = string.Empty;
        public static bool CommandSendFlag { get; set; }
        public static OverallStatus CurrentStatus { get; set; } = new OverallStatus
        {
            NozzleTemp = 0,
            BedTemp = 0,
            TargetNozzleTemp = 0,
            TargetBedTemp = 0,
            Status = DeviceJobStatus.Offline,
            LastBeat = null,
            LayersDone = 0,
            TotalLayers = 0,
            EspTemp = 0,
            SpentSecondsGc = 0,
            SpentSecondsReal = 0,
            ErrorMessage = string.Empty,
            TimeCoeficient = 1,
            LastLayersTimes = new List<double>(),
            LastLayerDoneTime = null,
        };
        public static Directory FileRoot { get; set; } = new Directory() 
        { 
            Name = "root",
            Directories = new List<Directory>(), 
            Files = new List<File>() 
        };
        
    }
}
