using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ApiForms
{
    internal static class GCodeStatics
    {
        // Probe Offset X-24.25 Y-15.00 Z-1.05    
        public static string cHOME = "G28";
        public static string cMOVE = "G0";
        public static string cMOVE_SPEED = "F1000";
        public static string cEXTRUDE_SPEED = "F100";
        public static string cEXTRUDE = "G1 E";
        public static string cRETRACT = "G1 E-";
        public static string cMOVE_RELATIVE = "G91";
        public static string cMOVE_ABSOLUTE = "G90";
        public static string cEXT_RELATIVE = "M83";
        public static string cEXT_RESET = "G92 E0";
        public static string cLEFTBACK = "X30 Y220 F4000";
        public static string cLEFTFRONT = "X30 Y30 F4000";
        public static string cRIGHTBACK = "X220 Y220 F4000";
        public static string cRIGHTFRONT = "X220 Y30 F4000";
        public static string cPROBE = "G30";
        public static string cBEDTEMPNOWAIT = "M140 S";
        public static string cBEDTEMPWAIT = "M190 S";
        public static string cNOZZLETEMPNOWAIT = "M104 S";
        public static string cNOZZLETEMPWAIT = "M109 R";
        public static string cDISABLESTEPPERS = "M84 X Y E";
        public static string cMESHCHECK = "G29";
        public static string cMESHSAVE = "M500";
        public static string cRESETNOZZLETEMP = "M104 S0";
        public static string cRESETBEDTEMP = "M140 S0";
        public static string cZOFFSET = "M851";
    }
}
