namespace Winforms.Walls
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlMainArea = new System.Windows.Forms.Panel();
            this.dgridWalls = new System.Windows.Forms.DataGridView();
            this.WallsbindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pnlNavigation = new System.Windows.Forms.Panel();
            this.btnWallsPoints = new System.Windows.Forms.Button();
            this.btnWallFaces = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.wHeaderControl1 = new Winforms.Walls.Controls.WHeaderControl();
            this.pnlMainArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgridWalls)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.WallsbindingSource)).BeginInit();
            this.pnlNavigation.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMainArea
            // 
            this.pnlMainArea.Controls.Add(this.dgridWalls);
            this.pnlMainArea.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlMainArea.Location = new System.Drawing.Point(273, 171);
            this.pnlMainArea.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlMainArea.Name = "pnlMainArea";
            this.pnlMainArea.Size = new System.Drawing.Size(697, 428);
            this.pnlMainArea.TabIndex = 1;
            // 
            // dgridWalls
            // 
            this.dgridWalls.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgridWalls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgridWalls.Location = new System.Drawing.Point(0, 0);
            this.dgridWalls.Name = "dgridWalls";
            this.dgridWalls.RowHeadersWidth = 51;
            this.dgridWalls.RowTemplate.Height = 24;
            this.dgridWalls.Size = new System.Drawing.Size(697, 428);
            this.dgridWalls.TabIndex = 0;
            // 
            // pnlNavigation
            // 
            this.pnlNavigation.Controls.Add(this.btnWallFaces);
            this.pnlNavigation.Controls.Add(this.btnWallsPoints);
            this.pnlNavigation.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlNavigation.Location = new System.Drawing.Point(0, 171);
            this.pnlNavigation.Name = "pnlNavigation";
            this.pnlNavigation.Size = new System.Drawing.Size(363, 428);
            this.pnlNavigation.TabIndex = 2;
            // 
            // btnWallsPoints
            // 
            this.btnWallsPoints.Location = new System.Drawing.Point(52, 37);
            this.btnWallsPoints.Name = "btnWallsPoints";
            this.btnWallsPoints.Size = new System.Drawing.Size(241, 75);
            this.btnWallsPoints.TabIndex = 0;
            this.btnWallsPoints.Text = "&WallsPoints";
            this.btnWallsPoints.UseVisualStyleBackColor = true;
            this.btnWallsPoints.Click += new System.EventHandler(this.btnWallsPoints_Click);
            // 
            // btnWallFaces
            // 
            this.btnWallFaces.Location = new System.Drawing.Point(52, 177);
            this.btnWallFaces.Name = "btnWallFaces";
            this.btnWallFaces.Size = new System.Drawing.Size(231, 71);
            this.btnWallFaces.TabIndex = 1;
            this.btnWallFaces.Text = "&WallFaces";
            this.btnWallFaces.UseVisualStyleBackColor = true;
            this.btnWallFaces.Click += new System.EventHandler(this.btnWallFaces_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.wHeaderControl1);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(970, 171);
            this.pnlHeader.TabIndex = 0;
            // 
            // wHeaderControl1
            // 
            this.wHeaderControl1.BackColor = System.Drawing.Color.Azure;
            this.wHeaderControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.wHeaderControl1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.wHeaderControl1.Location = new System.Drawing.Point(0, 0);
            this.wHeaderControl1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.wHeaderControl1.Name = "wHeaderControl1";
            this.wHeaderControl1.Size = new System.Drawing.Size(970, 171);
            this.wHeaderControl1.TabIndex = 0;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(970, 599);
            this.Controls.Add(this.pnlNavigation);
            this.Controls.Add(this.pnlMainArea);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlMainArea.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgridWalls)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.WallsbindingSource)).EndInit();
            this.pnlNavigation.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnlMainArea;
        private System.Windows.Forms.DataGridView dgridWalls;
        private System.Windows.Forms.BindingSource WallsbindingSource;
        private System.Windows.Forms.Panel pnlNavigation;
        private System.Windows.Forms.Button btnWallsPoints;
        private System.Windows.Forms.Button btnWallFaces;
        private System.Windows.Forms.Panel pnlHeader;
        private Controls.WHeaderControl wHeaderControl1;
    }
}