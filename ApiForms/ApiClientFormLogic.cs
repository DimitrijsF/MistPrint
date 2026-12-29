using MistPrintCore;
using MistPrintCore.Models;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace ApiForms
{
    public class ApiClientFormLogic
    {
        public ApiClientForm form { get; set; }
        public TreeView FileTree { get; set; }
        private Thread statusTread { get; set; }
        public ClientStatus Status { get; set; }
        public bool _running { get; set; } = false;
        private NetCore Net { get; set; }
        private FileSystem.Directory RootDirectory { get; set; }
        private int corner { get; set; } = 0;
        public ApiClientFormLogic(ApiClientForm form)
        {
            this.form = form;
        }

        public void Initialize()
        {

            Status = new ClientStatus();
            Net = new NetCore();
            _running = true;
            statusTread = new Thread(ReadStatusLoop);
            statusTread.IsBackground = true;
            statusTread.Start();
        }
        private TreeNode CreateDirectoryNode(FileSystem.Directory directory)
        {
            TreeNode dirNode = new TreeNode(directory.Name) { Tag = directory.Path };
            foreach (var subDir in directory.Directories)
            {
                TreeNode subDirNode = CreateDirectoryNode(subDir);
                dirNode.Nodes.Add(subDirNode);
            }
            foreach (var file in directory.Files)
            {
                TreeNode fileNode = new TreeNode(file.Name) { Tag = file.Path };
                dirNode.Nodes.Add(fileNode);
            }
            return dirNode;
        }
        private void ReadStatusLoop()
        {
            while (_running)
            {
                try
                {
                    var prevStatus = Status.Status;
                    Status = Net.GetStatus();
                    if (prevStatus == "CMD_QUEUE" || prevStatus == "CALIBRATING")
                        Status.Status = prevStatus;
                    else
                        Status.CommandResponse = Status.InnerResponse;
                }
                catch (Exception ex)
                {
                    Status = new ClientStatus() { Status = "Disconnected" };
                }
                finally
                {
                    form.UpdateStatus();
                    Thread.Sleep(1000);
                }
            }
        }
        public async Task<TreeNode> GetInitialFilesList()
        {
            try
            {
                RootDirectory = await Net.RefreshFiles();
                return CreateDirectoryNode(RootDirectory);
            }
            catch (Exception ex)
            {
                Status = new ClientStatus() { Status = "Disconnected" };
                return null;
            }
            finally
            {
                form.UpdateStatus();
            }
        }
        public async Task SelectFile(string path)
        {
            try
            {
                await Net.SelectFile(path);
            }
            catch (Exception ex)
            {
                Status = new ClientStatus() { Status = "Disconnected" };
            }
            finally
            {
                form.UpdateStatus();
            }
        }
        public async Task StartPrint()
        {
            try
            {
                await Net.StartPrint();
            }
            catch (Exception ex)
            {
                Status = new ClientStatus() { Status = "Disconnected" };
            }
            finally
            {
                form.UpdateStatus();
            }
        }
        public async Task StopPrint()
        {
            try
            {
                await Net.StopPrint();
            }
            catch (Exception ex)
            {
                Status = new ClientStatus() { Status = "Disconnected" };
            }
            finally
            {
                form.UpdateStatus();
            }
        }
        public async Task<TreeNode> RefreshFiles()
        {
            try
            {
                RootDirectory = await Net.RefreshFiles();
                return CreateDirectoryNode(RootDirectory);
            }
            catch (Exception ex)
            {
                Status = new ClientStatus() { Status = "Disconnected" };
                return null;
            }
            finally
            {
                form.UpdateStatus();
            }
        }
        public async Task MoveUp(decimal distance)
        {
            CommandQueue queue = new CommandQueue() { Net = Net, Logic = this };
            queue.Commands = new List<string>()
            {
                GCodeStatics.cMOVE_RELATIVE,
                GCodeStatics.cMOVE + " Z" + distance.ToString() + " " + GCodeStatics.cMOVE_SPEED,
                GCodeStatics.cMOVE_ABSOLUTE
            };
            await queue.RunCommandQueue();
        }
        public async Task MoveDown(decimal distance)
        {
            CommandQueue queue = new CommandQueue() { Net = Net, Logic = this };
            queue.Commands = new List<string>()
            {
                GCodeStatics.cMOVE_RELATIVE,
                GCodeStatics.cMOVE + " Z-" + distance.ToString() + " " + GCodeStatics.cMOVE_SPEED,
                GCodeStatics.cMOVE_ABSOLUTE
            };
            await queue.RunCommandQueue();
        }
        public async Task MoveRight(decimal distance)
        {
            CommandQueue queue = new CommandQueue() { Net = Net, Logic = this };
            queue.Commands = new List<string>()
            {
                GCodeStatics.cMOVE_RELATIVE,
                GCodeStatics.cMOVE + " X" + distance.ToString() + " " + GCodeStatics.cMOVE_SPEED,
                GCodeStatics.cMOVE_ABSOLUTE
            };
            await queue.RunCommandQueue();
        }
        public async Task MoveLeft(decimal distance)
        {
            CommandQueue queue = new CommandQueue() { Net = Net, Logic = this };
            queue.Commands = new List<string>()
            {
                GCodeStatics.cMOVE_RELATIVE,
                GCodeStatics.cMOVE + " X-" + distance.ToString() + " " + GCodeStatics.cMOVE_SPEED,
                GCodeStatics.cMOVE_ABSOLUTE
            };
            await queue.RunCommandQueue();
        }
        public async Task MoveForward(decimal distance)
        {
            CommandQueue queue = new CommandQueue() { Net = Net, Logic = this };
            queue.Commands = new List<string>()
            {
                GCodeStatics.cMOVE_RELATIVE,
                GCodeStatics.cMOVE + " Y" + distance.ToString() + " " + GCodeStatics.cMOVE_SPEED,
                GCodeStatics.cMOVE_ABSOLUTE
            };
            await queue.RunCommandQueue();
        }
        public async Task MoveBackward(decimal distance)
        {
            CommandQueue queue = new CommandQueue() { Net = Net, Logic = this };
            queue.Commands = new List<string>()
            {
                GCodeStatics.cMOVE_RELATIVE,
                GCodeStatics.cMOVE + " Y-" + distance.ToString() + " " + GCodeStatics.cMOVE_SPEED,
                GCodeStatics.cMOVE_ABSOLUTE
            };
            await queue.RunCommandQueue();
        }
        public async Task Extrude(decimal value)
        {
            CommandQueue queue = new CommandQueue() { Net = Net, Logic = this };
            queue.Commands = new List<string>()
            {
                GCodeStatics.cEXT_RELATIVE,
                GCodeStatics.cEXT_RESET,
                GCodeStatics.cEXTRUDE + value.ToString() + " F300"
            };
            await queue.RunCommandQueue();
        }
        public async Task Retract(decimal value)
        {
            CommandQueue queue = new CommandQueue() { Net = Net, Logic = this };
            queue.Commands = new List<string>()
            {
                GCodeStatics.cEXT_RELATIVE,
                GCodeStatics.cEXT_RESET,
                GCodeStatics.cRETRACT + value.ToString() + " " + GCodeStatics.cEXTRUDE_SPEED
            };
            await queue.RunCommandQueue();
        }
        public async Task SendManualCmd(string command)
        {
            try
            {
                await Net.SendManualCmd(command);
            }
            catch (Exception ex)
            {
                Status = new ClientStatus() { Status = "Disconnected" };
            }
            finally
            {
                form.UpdateStatus();
            }
        }
        public async Task SetBedTemp(int value)
        {
            try
            {
                await Net.SetPrinterValue("BED", value);
            }
            catch (Exception ex)
            {
                Status = new ClientStatus() { Status = "Disconnected" };

            }
            finally
            {
                form.UpdateStatus();
            }
        }
        public async Task SetNozzleTemp(int value)
        {
            try
            {
                await Net.SetPrinterValue("NOZZLE", value);
            }
            catch (Exception ex)
            {
                Status = new ClientStatus() { Status = "Disconnected" };
            }
            finally
            {
                form.UpdateStatus();
            }
        }
        public async Task SetFanSpeed(int value)
        {
            try
            {
                await Net.SetPrinterValue("FAN", value);
            }
            catch (Exception ex)
            {
                Status = new ClientStatus() { Status = "Disconnected" };
            }
            finally
            {
                form.UpdateStatus();
            }
        }
        public async Task SetZeros()
        {
            try
            {
                await Net.SetZeros();
            }
            catch (Exception ex)
            {
                Status = new ClientStatus() { Status = "Disconnected" };
            }
            finally
            {
                form.UpdateStatus();
            }
        }

        public async Task StartCornerCalibration(string temp)
        {
            CommandQueue queue = new CommandQueue() { Net = Net, Logic = this };
            queue.Commands = new List<string>()
            {
                GCodeStatics.cBEDTEMPWAIT + temp,
                GCodeStatics.cNOZZLETEMPNOWAIT + "220",
                GCodeStatics.cHOME,
                GCodeStatics.cMOVE_ABSOLUTE,
                GCodeStatics.cNOZZLETEMPWAIT + "220",
                GCodeStatics.cEXT_RELATIVE,
                GCodeStatics.cEXT_RESET,
                GCodeStatics.cRETRACT + "15 " + GCodeStatics.cEXTRUDE_SPEED,
                GCodeStatics.cMOVE + " " + GCodeStatics.cLEFTBACK,
                GCodeStatics.cPROBE,
                GCodeStatics.cMOVE + " " + GCodeStatics.cRIGHTBACK,
                GCodeStatics.cPROBE,
                GCodeStatics.cMOVE + " " + GCodeStatics.cRIGHTFRONT,
                GCodeStatics.cPROBE,
                GCodeStatics.cMOVE + " " + GCodeStatics.cLEFTFRONT,
                GCodeStatics.cPROBE,
                GCodeStatics.cEXTRUDE + "15 " + GCodeStatics.cEXTRUDE_SPEED,
                GCodeStatics.cHOME,
                GCodeStatics.cDISABLESTEPPERS
            };
            corner = 0;
            await queue.RunCommandQueue(true, ParseZValue, "CALIBRATING");
        }
        public async Task ProbeCorner(int corner, bool needHome)
        {
            CommandQueue queue = new CommandQueue() { Net = Net, Logic = this };
            queue.Commands = new List<string>();
            if(needHome)
                queue.Commands.Add(GCodeStatics.cHOME);
            queue.Commands.Add(GCodeStatics.cMOVE_ABSOLUTE);
            switch (corner)
            {
                case 0:
                    queue.Commands.Add(GCodeStatics.cMOVE + " " + GCodeStatics.cLEFTBACK);
                    break;
                case 1:
                    queue.Commands.Add(GCodeStatics.cMOVE + " " + GCodeStatics.cRIGHTBACK);
                    break;
                case 2:
                    queue.Commands.Add(GCodeStatics.cMOVE + " " + GCodeStatics.cRIGHTFRONT);
                    break;
                case 3:
                    queue.Commands.Add(GCodeStatics.cMOVE + " " + GCodeStatics.cLEFTFRONT);
                    break;
                default:
                    return;
            }
            queue.Commands.Add(GCodeStatics.cPROBE);
            queue.Commands.Add(GCodeStatics.cDISABLESTEPPERS);
            this.corner = corner;
            await queue.RunCommandQueue(true, ParseZValue, "CALIBRATING");
        }
        private void ParseZValue(string data)
        {
            Console.WriteLine(data);
            Console.WriteLine(corner.ToString());
            if (data.Contains("Bed X") || (corner == 4 && data != "done"))
            {
                string values = data.Split('\r').FirstOrDefault();
                List<string> splitted = values.Split(' ').ToList();
                string value = string.Empty;
                if (corner < 4)
                    value = splitted[splitted.IndexOf(splitted.FirstOrDefault(x => x.StartsWith("Z:") && x.Length == 2)) + 1];
                else
                    value = splitted.FirstOrDefault(x => x.StartsWith("Z")).Remove(0, 1);
                if (value.Contains('\n'))
                    value = value.Remove(value.IndexOf('\n'));
                Console.WriteLine(value);
                form.UpdateCornerValue(corner, double.Parse(value, CultureInfo.InvariantCulture));
                corner++;
                if (corner == 4)
                    corner++;
            }
        }
        public async Task CheckMesh(string temp)
        {
            CommandQueue queue = new CommandQueue() { Net = Net, Logic = this };
            queue.Commands = new List<string>()
            {
                GCodeStatics.cBEDTEMPWAIT + temp,
                GCodeStatics.cNOZZLETEMPNOWAIT + "220",
                GCodeStatics.cHOME,
                GCodeStatics.cMOVE_ABSOLUTE,
                GCodeStatics.cNOZZLETEMPWAIT + "220",
                GCodeStatics.cEXT_RELATIVE,
                GCodeStatics.cEXT_RESET,
                GCodeStatics.cRETRACT + "15 " + GCodeStatics.cEXTRUDE_SPEED,
                GCodeStatics.cMESHCHECK,
                GCodeStatics.cMESHSAVE,
                GCodeStatics.cRESETBEDTEMP,
                GCodeStatics.cNOZZLETEMPWAIT + "220",
                GCodeStatics.cDISABLESTEPPERS,
                GCodeStatics.cEXTRUDE + "15 " + GCodeStatics.cEXTRUDE_SPEED,
                GCodeStatics.cRESETNOZZLETEMP
            };
            await queue.RunCommandQueue();
            await ReadOffset();
        }
        public async Task LoadFilament()
        {
            CommandQueue queue = new CommandQueue() { Net = Net, Logic = this };
            queue.Commands = new List<string>()
            {
                GCodeStatics.cNOZZLETEMPNOWAIT + "220",
                GCodeStatics.cHOME,
                GCodeStatics.cNOZZLETEMPWAIT + "220",
                GCodeStatics.cEXT_RELATIVE,
                GCodeStatics.cEXT_RESET,
                GCodeStatics.cEXTRUDE + "130 F250",
                GCodeStatics.cRETRACT + "10 F300",
                GCodeStatics.cDISABLESTEPPERS
            };
            await queue.RunCommandQueue();
        }
        public async Task UnloadFilament()
        {
            CommandQueue queue = new CommandQueue() { Net = Net, Logic = this };
            queue.Commands = new List<string>()
            {
                GCodeStatics.cNOZZLETEMPNOWAIT + "220",
                GCodeStatics.cHOME,
                GCodeStatics.cNOZZLETEMPWAIT + "220",
                GCodeStatics.cEXT_RELATIVE,
                GCodeStatics.cEXT_RESET,
                GCodeStatics.cEXTRUDE + "20 F250",
                GCodeStatics.cRETRACT + "130 " + GCodeStatics.cEXTRUDE_SPEED,
                GCodeStatics.cDISABLESTEPPERS
            };
            await queue.RunCommandQueue();
        }
        public async Task ReadOffset()
        {
            CommandQueue queue = new CommandQueue() { Net = Net, Logic = this };
            queue.Commands = new List<string>()
            {
                GCodeStatics.cZOFFSET
            };
            corner = 4;
            await queue.RunCommandQueue(true, ParseZValue);
        }
        public async Task SetOffset(decimal offset)
        {
            CommandQueue queue = new CommandQueue() { Net = Net, Logic = this };
            queue.Commands = new List<string>()
            {
                GCodeStatics.cZOFFSET + " Z" + offset.ToString().Replace(",", "."),
                GCodeStatics.cMESHSAVE,
                GCodeStatics.cZOFFSET
            };
            corner = 5;
            await queue.RunCommandQueue(true, ParseZValue);
        }
        public async Task ReadSendFirm(string path)
        {
            try
            {
                byte[] content = File.ReadAllBytes(path);
                await Net.SendFirmware(content);
            }
            catch (Exception ex)
            {
                Status = new ClientStatus() { Status = "Disconnected" };
            }
            finally
            {
                form.UpdateStatus();
            }
        }
    }
}
