using System.Drawing;
using System.Windows.Forms;

namespace _1150080053_lab6
{
    partial class th4
    {
      
            private System.ComponentModel.IContainer components = null;

            protected override void Dispose(bool disposing)
            {
                if (disposing && (components != null)) components.Dispose();
                base.Dispose(disposing);
            }

            #region Windows Form Designer generated code
            private void InitializeComponent()
            {
                this.lblTitle = new System.Windows.Forms.Label();
                this.grpList = new System.Windows.Forms.GroupBox();
                this.lsvNXB = new System.Windows.Forms.ListView();
                this.panelBottom = new System.Windows.Forms.Panel();
                this.btnXoa = new System.Windows.Forms.Button();
                this.grpList.SuspendLayout();
                this.panelBottom.SuspendLayout();
                this.SuspendLayout();
                // 
                // lblTitle
                // 
                this.lblTitle.Dock = DockStyle.Top;
                this.lblTitle.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
                this.lblTitle.Location = new System.Drawing.Point(0, 0);
                this.lblTitle.Name = "lblTitle";
                this.lblTitle.Size = new System.Drawing.Size(700, 42);
                this.lblTitle.TabIndex = 0;
                this.lblTitle.Text = "Xóa dữ liệu";
                this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;
                // 
                // grpList
                // 
                this.grpList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                this.grpList.Controls.Add(this.lsvNXB);
                this.grpList.Font = new Font("Microsoft Sans Serif", 9F);
                this.grpList.Location = new System.Drawing.Point(12, 52);
                this.grpList.Name = "grpList";
                this.grpList.Padding = new Padding(8, 6, 8, 8);
                this.grpList.Size = new System.Drawing.Size(676, 360);
                this.grpList.TabIndex = 1;
                this.grpList.TabStop = false;
                this.grpList.Text = "Danh sách nhà xuất bản:";
                // 
                // lsvNXB
                // 
                this.lsvNXB.Dock = DockStyle.Fill;
                this.lsvNXB.FullRowSelect = true;
                this.lsvNXB.GridLines = true;
                this.lsvNXB.HideSelection = false;
                this.lsvNXB.Location = new System.Drawing.Point(8, 20);
                this.lsvNXB.MultiSelect = false;
                this.lsvNXB.Name = "lsvNXB";
                this.lsvNXB.Size = new System.Drawing.Size(660, 332);
                this.lsvNXB.TabIndex = 0;
                this.lsvNXB.UseCompatibleStateImageBehavior = false;
                this.lsvNXB.View = View.Details; // cột thêm trong code-behind
                                                 // 
                                                 // panelBottom
                                                 // 
                this.panelBottom.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                this.panelBottom.BackColor = SystemColors.Control;
                this.panelBottom.Controls.Add(this.btnXoa);
                this.panelBottom.Location = new System.Drawing.Point(12, 418);
                this.panelBottom.Name = "panelBottom";
                this.panelBottom.Size = new System.Drawing.Size(676, 48);
                this.panelBottom.TabIndex = 2;
                // 
                // btnXoa
                // 
                this.btnXoa.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                this.btnXoa.BackColor = Color.FromArgb(242, 242, 242);
                this.btnXoa.Enabled = true;
                this.btnXoa.FlatStyle = FlatStyle.System;
                this.btnXoa.Location = new System.Drawing.Point(10, 10);
                this.btnXoa.Name = "btnXoa";
                this.btnXoa.Size = new System.Drawing.Size(656, 28);
                this.btnXoa.TabIndex = 0;
                this.btnXoa.Text = "Xóa dữ liệu";
                this.btnXoa.UseVisualStyleBackColor = true;
                this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
                // 
                // ThucHanh4
                // 
                this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
                this.AutoScaleMode = AutoScaleMode.Font;
                this.ClientSize = new System.Drawing.Size(700, 478);
                this.Controls.Add(this.panelBottom);
                this.Controls.Add(this.grpList);
                this.Controls.Add(this.lblTitle);
                this.MinimumSize = new System.Drawing.Size(716, 517);
                this.Name = "ThucHanh4";
                this.StartPosition = FormStartPosition.CenterScreen;
                this.Text = "ThucHanh4";
                this.Load += new System.EventHandler(this.ThucHanh4_Load);
                this.grpList.ResumeLayout(false);
                this.panelBottom.ResumeLayout(false);
                this.ResumeLayout(false);
            }
            #endregion

            private System.Windows.Forms.Label lblTitle;
            private System.Windows.Forms.GroupBox grpList;
            private System.Windows.Forms.ListView lsvNXB;
            private System.Windows.Forms.Panel panelBottom;
            private System.Windows.Forms.Button btnXoa;
        }
    }
