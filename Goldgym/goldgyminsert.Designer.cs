namespace Goldgym
{
    partial class goldgyminsert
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
            this.btnsave = new System.Windows.Forms.Button();
            this.lblgg = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtlocation = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.idDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.goldgymlocationDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.goldgymsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.goldgymDataSet2 = new Goldgym.goldgymDataSet2();
            this.goldgymsTableAdapter = new Goldgym.goldgymDataSet2TableAdapters.goldgymsTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.goldgymsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.goldgymDataSet2)).BeginInit();
            this.SuspendLayout();
            // 
            // btnsave
            // 
            this.btnsave.Location = new System.Drawing.Point(87, 218);
            this.btnsave.Margin = new System.Windows.Forms.Padding(5);
            this.btnsave.Name = "btnsave";
            this.btnsave.Size = new System.Drawing.Size(125, 35);
            this.btnsave.TabIndex = 0;
            this.btnsave.Text = "save";
            this.btnsave.UseVisualStyleBackColor = true;
            this.btnsave.Click += new System.EventHandler(this.btnsave_Click);
            // 
            // lblgg
            // 
            this.lblgg.AutoSize = true;
            this.lblgg.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblgg.Location = new System.Drawing.Point(264, 44);
            this.lblgg.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblgg.Name = "lblgg";
            this.lblgg.Size = new System.Drawing.Size(115, 25);
            this.lblgg.TabIndex = 1;
            this.lblgg.Text = "Gold Gym";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 182);
            this.label2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(172, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Gold Gym Location :";
            // 
            // txtlocation
            // 
            this.txtlocation.Location = new System.Drawing.Point(203, 182);
            this.txtlocation.Margin = new System.Windows.Forms.Padding(5);
            this.txtlocation.Name = "txtlocation";
            this.txtlocation.Size = new System.Drawing.Size(164, 26);
            this.txtlocation.TabIndex = 2;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idDataGridViewTextBoxColumn,
            this.goldgymlocationDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.goldgymsBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(377, 91);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(5);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(346, 209);
            this.dataGridView1.TabIndex = 3;
            // 
            // idDataGridViewTextBoxColumn
            // 
            this.idDataGridViewTextBoxColumn.DataPropertyName = "id";
            this.idDataGridViewTextBoxColumn.HeaderText = "id";
            this.idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            this.idDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // goldgymlocationDataGridViewTextBoxColumn
            // 
            this.goldgymlocationDataGridViewTextBoxColumn.DataPropertyName = "goldgymlocation";
            this.goldgymlocationDataGridViewTextBoxColumn.HeaderText = "goldgymlocation";
            this.goldgymlocationDataGridViewTextBoxColumn.Name = "goldgymlocationDataGridViewTextBoxColumn";
            // 
            // goldgymsBindingSource
            // 
            this.goldgymsBindingSource.DataMember = "goldgyms";
            this.goldgymsBindingSource.DataSource = this.goldgymDataSet2;
            // 
            // goldgymDataSet2
            // 
            this.goldgymDataSet2.DataSetName = "goldgymDataSet2";
            this.goldgymDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // goldgymsTableAdapter
            // 
            this.goldgymsTableAdapter.ClearBeforeFill = true;
            // 
            // goldgyminsert
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(794, 454);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.txtlocation);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblgg);
            this.Controls.Add(this.btnsave);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "goldgyminsert";
            this.Text = "goldgyminsert";
            this.Load += new System.EventHandler(this.goldgyminsert_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.goldgymsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.goldgymDataSet2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnsave;
        private System.Windows.Forms.Label lblgg;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtlocation;
        private System.Windows.Forms.DataGridView dataGridView1;
        private goldgymDataSet2 goldgymDataSet2;
        private System.Windows.Forms.BindingSource goldgymsBindingSource;
        private goldgymDataSet2TableAdapters.goldgymsTableAdapter goldgymsTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn goldgymlocationDataGridViewTextBoxColumn;
    }
}