namespace ConsultaAccessC
{
    partial class FormQuerys
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txt_Path = new TextBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            btn_VerTablas = new Button();
            Btn_Limpiar = new Button();
            ArbolTablas = new TreeView();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            Txt_clave = new TextBox();
            groupBox2 = new GroupBox();
            button1 = new Button();
            txt_query = new TextBox();
            btn_examinar = new Button();
            openFileDialog1 = new OpenFileDialog();
            dataGridView1 = new DataGridView();
            label2 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txt_Path
            // 
            txt_Path.BackColor = SystemColors.Info;
            txt_Path.Enabled = false;
            txt_Path.Location = new Point(132, 12);
            txt_Path.Name = "txt_Path";
            txt_Path.Size = new Size(487, 23);
            txt_Path.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(10, 14);
            label1.Name = "label1";
            label1.Size = new Size(116, 17);
            label1.TabIndex = 1;
            label1.Text = "Ruta de Archivos:";
            label1.Click += label1_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btn_VerTablas);
            groupBox1.Controls.Add(Btn_Limpiar);
            groupBox1.Controls.Add(ArbolTablas);
            groupBox1.Location = new Point(19, 93);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(208, 323);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Explorador de Tablas";
            // 
            // btn_VerTablas
            // 
            btn_VerTablas.Location = new Point(6, 294);
            btn_VerTablas.Name = "btn_VerTablas";
            btn_VerTablas.Size = new Size(80, 23);
            btn_VerTablas.TabIndex = 2;
            btn_VerTablas.Text = "Ver Tablas";
            btn_VerTablas.UseVisualStyleBackColor = true;
            btn_VerTablas.Click += btn_VerTablas_Click;
            // 
            // Btn_Limpiar
            // 
            Btn_Limpiar.Location = new Point(122, 294);
            Btn_Limpiar.Name = "Btn_Limpiar";
            Btn_Limpiar.Size = new Size(80, 23);
            Btn_Limpiar.TabIndex = 1;
            Btn_Limpiar.Text = "Limpiar";
            Btn_Limpiar.UseVisualStyleBackColor = true;
            Btn_Limpiar.Click += Btn_Limpiar_Click;
            // 
            // ArbolTablas
            // 
            ArbolTablas.Location = new Point(6, 22);
            ArbolTablas.Name = "ArbolTablas";
            ArbolTablas.Size = new Size(196, 251);
            ArbolTablas.TabIndex = 0;
            ArbolTablas.AfterSelect += ArbolTablas_AfterSelect;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Checked = true;
            radioButton1.Location = new Point(321, 41);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(71, 19);
            radioButton1.TabIndex = 3;
            radioButton1.TabStop = true;
            radioButton1.Text = "Sin clave";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(321, 57);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(79, 19);
            radioButton2.TabIndex = 4;
            radioButton2.TabStop = true;
            radioButton2.Text = "Con Clave";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // Txt_clave
            // 
            Txt_clave.Enabled = false;
            Txt_clave.Location = new Point(406, 53);
            Txt_clave.Name = "Txt_clave";
            Txt_clave.Size = new Size(152, 23);
            Txt_clave.TabIndex = 5;
            Txt_clave.TextChanged += Txt_clave_TextChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(txt_query);
            groupBox2.Location = new Point(321, 93);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(540, 306);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "Query";
            // 
            // button1
            // 
            button1.Location = new Point(150, 277);
            button1.Name = "button1";
            button1.Size = new Size(196, 23);
            button1.TabIndex = 2;
            button1.Text = "Ejecutar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txt_query
            // 
            txt_query.Location = new Point(6, 27);
            txt_query.Multiline = true;
            txt_query.Name = "txt_query";
            txt_query.Size = new Size(528, 244);
            txt_query.TabIndex = 0;
            // 
            // btn_examinar
            // 
            btn_examinar.Location = new Point(638, 12);
            btn_examinar.Name = "btn_examinar";
            btn_examinar.Size = new Size(75, 23);
            btn_examinar.TabIndex = 7;
            btn_examinar.Text = "Examinar";
            btn_examinar.UseVisualStyleBackColor = true;
            btn_examinar.Click += btn_examinar_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(10, 467);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(916, 370);
            dataGridView1.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(14, 438);
            label2.Name = "label2";
            label2.Size = new Size(115, 17);
            label2.TabIndex = 10;
            label2.Text = "Resultado Query:";
            label2.Click += label2_Click;
            // 
            // FormQuerys
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(938, 849);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(btn_examinar);
            Controls.Add(groupBox2);
            Controls.Add(Txt_clave);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(txt_Path);
            Name = "FormQuerys";
            Text = "Consultas Access .Net8";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_Path;
        private Label label1;
        private GroupBox groupBox1;
        private Button Btn_Limpiar;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private TextBox Txt_clave;
        private GroupBox groupBox2;
        private Button button1;
        private TextBox txt_query;
        private Button btn_VerTablas;
        public TreeView ArbolTablas;
        private Button btn_examinar;
        private OpenFileDialog openFileDialog1;
        private DataGridView dataGridView1;
        private Label label2;
    }
}
