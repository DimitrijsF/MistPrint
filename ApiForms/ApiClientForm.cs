using MistPrintCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApiForms
{
    public partial class ApiClientForm : Form
    {
        public ApiClientForm()
        {
            InitializeComponent();
        }

        private ApiClientFormLogic logic;

        private void ApiClientForm_Shown(object sender, EventArgs e)
        {
            logic = new ApiClientFormLogic(this);
            logic.FileTree = treeFiles;
            logic.Initialize();
            btRefresh.PerformClick();
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            this.MaximizeBox = false;
            var treeRoot = await logic.GetInitialFilesList();
            if (treeRoot != null)
            {
                Action action = () =>
                {
                    treeFiles.Nodes.Clear();
                    treeFiles.Nodes.Add(treeRoot);
                    treeFiles.CollapseAll();
                    if (treeFiles.Nodes.Count > 0)
                        treeFiles.Nodes[0].Expand();
                };
                if (InvokeRequired)
                    Invoke(action);
                else
                    action();
            }
        }
        public void UpdateStatus()
        {
            if (logic._running && logic.Status != null)
            {
                Action action = () =>
                {
                    if (logic.Status.Status.ToLower() != "CMD_QUEUE" && logic.Status.Status.ToLower() != "CALIBRATING")
                        lblStatus.Text = logic.Status.Status;
                    lblBedTemp.Text = logic.Status.BedTemp.ToString() + " / " + logic.Status.TargetBedTemp;
                    lblNozzleTemp.Text = logic.Status.NozzleTemp.ToString() + " / " + logic.Status.TargetNozzleTemp;
                    lblLayers.Text = (logic.Status.CurrentLayer >= 0 ? logic.Status.CurrentLayer.ToString() : "0") + " / " + logic.Status.TotalLayers;
                    lblEspTemp.Text = Math.Round(logic.Status.EspTemp, 1, MidpointRounding.AwayFromZero).ToString();
                    lblJobFile.Text = logic.Status.CurrentJobName;
                    lblLastSeen.Text = logic.Status.LastResponse + " s";
                    lblEstimate.Text = logic.Status.RemainingTimeString;
                    lblElapsed.Text = logic.Status.SpentTimeReal;
                    lblHeap.Text = logic.Status.Heap + " bytes";
                    if (logic.Status.Heap <= 50000)
                        lblHeap.ForeColor = Color.Red;
                    else if (logic.Status.Heap <= 100000)
                        lblHeap.ForeColor = Color.Orange;
                    else
                        lblHeap.ForeColor = Color.Green;

                    if (manualResponse.Text != logic.Status.CommandResponse)
                        manualResponse.Text = logic.Status.CommandResponse;

                    btnPrint.Enabled = logic.Status.Status.ToLower() == "ready" && !string.IsNullOrEmpty(logic.Status.CurrentJobName);
                    btnStop.Enabled = logic.Status.Status.ToLower() == "printing" || logic.Status.Status.ToLower() == "finishing";
                    panelTemp.Enabled = panelManual.Enabled = panelMovement.Enabled = tabCalibration.Enabled = tabService.Enabled
                        = logic.Status.Status.ToLower() == "ready" || logic.Status.Status.ToLower() == "idle";
                };
                if (InvokeRequired)
                    Invoke(action);
                else
                    action();
            }
        }
        public void UpdateCornerValue(int corner, double value)
        {
            Action action = () =>
            {
                if (corner < 4)
                {
                    var lbl = this.Controls.Find("lblCorner" + corner, true).FirstOrDefault() as Label;
                    if (lbl != null)
                        lbl.Text = value.ToString();
                    if (value > 0.1 || value < -0.1)
                        lbl.ForeColor = Color.Red;
                    else if (value > 0.05 || value < -0.05)
                        lbl.ForeColor = Color.Orange;
                    else
                        lbl.ForeColor = Color.Green;
                }
                else
                    numZoffset.Value = Convert.ToDecimal(value);
            };
            if (InvokeRequired)
                Invoke(action);
            else
                action();
        }
        public void SetCalibrationExpired()
        {
            lblCorner0.ForeColor = Color.Gray;
            lblCorner1.ForeColor = Color.Gray;
            lblCorner2.ForeColor = Color.Gray;
            lblCorner3.ForeColor = Color.Gray;
        }
        private async void btRefresh_Click(object sender, EventArgs e)
        {
            var treeRoot = await logic.RefreshFiles();
            if (treeRoot != null)
            {
                Action action = () =>
                {
                    treeFiles.Nodes.Clear();
                    treeFiles.Nodes.Add(treeRoot);
                    treeFiles.CollapseAll();
                    if (treeFiles.Nodes.Count > 0)
                        treeFiles.Nodes[0].Expand();
                };
                if (InvokeRequired)
                    Invoke(action);
                else
                    action();
            }
        }

        private async void btnPrint_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure want to start printing? Make sure that print table is clear", "Print warning", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                await logic.StartPrint();
            }
        }

        private async void btnStop_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure want to stop printing?", "Print warning", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                await logic.StopPrint();
            }
        }
        private async void treeFiles_AfterSelect(object sender, TreeViewEventArgs e)
        {
            await logic.SelectFile("/" + treeFiles.SelectedNode.Tag.ToString());
        }

        private async void btAllZero_Click(object sender, EventArgs e)
        {
            await logic.SetZeros();
        }

        private async void btSetNozzle_Click(object sender, EventArgs e)
        {
            await logic.SetNozzleTemp(Convert.ToInt32(nozzleValue.Value));
        }

        private async void btSetBed_Click(object sender, EventArgs e)
        {
            await logic.SetBedTemp(Convert.ToInt32(bedValue.Value));
        }

        private async void btSetFan_Click(object sender, EventArgs e)
        {
            await logic.SetFanSpeed(Convert.ToInt32(fanValue.Value));
        }

        private async void btnManualHome_Click(object sender, EventArgs e)
        {
            await logic.SendManualCmd(GCodeStatics.cHOME);
        }

        private async void btnManualSend_Click(object sender, EventArgs e)
        {
            await logic.SendManualCmd(txtManualCmd.Text);
        }

        private void txtManualCmd_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (char)Keys.Enter)
            {
                btnManualSend_Click(sender, e);
            }
        }
        private async void btnManualLeft_Click(object sender, EventArgs e)
        {
            await logic.MoveLeft(numMove.Value);
        }

        private async void btnManualRight_Click(object sender, EventArgs e)
        {
            await logic.MoveRight(numMove.Value);
        }

        private async void btnManualUp_Click(object sender, EventArgs e)
        {
            await logic.MoveUp(numMove.Value);
        }

        private async void btnManualDown_Click(object sender, EventArgs e)
        {
            await logic.MoveDown(numMove.Value);
        }

        private async void btnManualForward_Click(object sender, EventArgs e)
        {
            await logic.MoveForward(numMove.Value);
        }

        private async void btnManualBacward_Click(object sender, EventArgs e)
        {
            await logic.MoveBackward(numMove.Value);
        }

        private async void btnManualRetract_Click(object sender, EventArgs e)
        {
            if(logic.Status.NozzleTemp < 200)
            {
                MessageBox.Show("Nozzle temperature is too low for retraction. Please heat up the nozzle first.", "Retraction Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            await logic.Retract(numExtrude.Value);
        }

        private async void btnManualExtrude_Click(object sender, EventArgs e)
        {
            if(logic.Status.NozzleTemp < 200)
            {
                MessageBox.Show("Nozzle temperature is too low for extrusion. Please heat up the nozzle first.", "Extrusion Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            await logic.Extrude(numExtrude.Value);
        }

        private async void btCornerCalibrate_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to run corner calibration?", "Calibration warning", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                SetCalibrationExpired();
                await logic.StartCornerCalibration(numCalibTemp.Value.ToString());
            }
        }

        private async void panelLeftBack_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to probe selected corner?", "Probe warning", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                SetCalibrationExpired();
                await logic.ProbeCorner(0, cbCornersHome.Checked);
            }
        }

        private async void panelRightBack_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to probe selected corner?", "Probe warning", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                SetCalibrationExpired();
                await logic.ProbeCorner(1, cbCornersHome.Checked);
            }
        }

        private async void panelLeftFront_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to probe selected corner?", "Probe warning", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                SetCalibrationExpired();
                await logic.ProbeCorner(3, cbCornersHome.Checked);
            }
        }

        private async void panelRightFront_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to probe selected corner?", "Probe warning", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                SetCalibrationExpired();
                await logic.ProbeCorner(2, cbCornersHome.Checked);
            }
        }

        private async void BtCreateMesh_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to create and save full mesh?", "Probe warning", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                SetCalibrationExpired();
                await logic.CheckMesh(numCalibTemp.Value.ToString());
            }
        }

        private async void btnResetTemp_Click(object sender, EventArgs e)
        {
            await logic.SetZeros();
        }

        private async void btReadOffset_Click(object sender, EventArgs e)
        {
            await logic.ReadOffset();
        }

        private async void btSaveOffset_Click(object sender, EventArgs e)
        {
           await logic.SetOffset(numZoffset.Value);
        }

        private async void btLoad_Click(object sender, EventArgs e)
        {
            await logic.LoadFilament();
        }

        private async void btUnload_Click(object sender, EventArgs e)
        {
            await logic.UnloadFilament();
        }

        private void btSelectFirm_Click(object sender, EventArgs e)
        {
            OpenFileDialog fileDialog = new OpenFileDialog() { Filter = ".bin|*.bin", Multiselect = false };
            fileDialog.ShowDialog();
            if (!string.IsNullOrEmpty(fileDialog.FileName))
            {
                txtFirm.Text = fileDialog.FileName;
                btUpdate.Enabled = true;
            }
        }

        private async void btUpdate_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtFirm.Text) && MessageBox.Show("Are you sure want to start update process? Make sure that correct file is selected", "Print warning", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                await logic.ReadSendFirm(txtFirm.Text);
            }
        }
    }
}
