namespace API_Grafico
{
    partial class Grafico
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            dateInicio = new DateTimePicker();
            RankingFornecedores = new System.Windows.Forms.DataVisualization.Charting.Chart();
            dateFim = new DateTimePicker();
            Buscar = new Button();
            MesAtual = new Button();
            RankingProdutos = new System.Windows.Forms.DataVisualization.Charting.Chart();
            tableLayoutPanel1 = new TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)RankingFornecedores).BeginInit();
            ((System.ComponentModel.ISupportInitialize)RankingProdutos).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // dateInicio
            // 
            dateInicio.Location = new Point(12, 12);
            dateInicio.Name = "dateInicio";
            dateInicio.Size = new Size(200, 23);
            dateInicio.TabIndex = 0;
            // 
            // RankingFornecedores
            // 
            chartArea1.Name = "ChartArea1";
            RankingFornecedores.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            RankingFornecedores.Legends.Add(legend1);
            RankingFornecedores.Location = new Point(504, 3);
            RankingFornecedores.Name = "RankingFornecedores";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            RankingFornecedores.Series.Add(series1);
            RankingFornecedores.Size = new Size(495, 268);
            RankingFornecedores.TabIndex = 1;
            RankingFornecedores.Text = "chart1";
            // 
            // dateFim
            // 
            dateFim.Location = new Point(233, 11);
            dateFim.Name = "dateFim";
            dateFim.Size = new Size(200, 23);
            dateFim.TabIndex = 2;
            // 
            // Buscar
            // 
            Buscar.Location = new Point(471, 11);
            Buscar.Name = "Buscar";
            Buscar.Size = new Size(75, 23);
            Buscar.TabIndex = 3;
            Buscar.Text = "Buscar";
            Buscar.UseVisualStyleBackColor = true;
            Buscar.Click += Buscar_Click;
            // 
            // MesAtual
            // 
            MesAtual.Location = new Point(559, 11);
            MesAtual.Name = "MesAtual";
            MesAtual.Size = new Size(75, 23);
            MesAtual.TabIndex = 4;
            MesAtual.Text = "Mês atual";
            MesAtual.UseVisualStyleBackColor = true;
            MesAtual.Click += MesAtual_Click;
            // 
            // RankingProdutos
            // 
            chartArea2.Name = "ChartArea1";
            RankingProdutos.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            RankingProdutos.Legends.Add(legend2);
            RankingProdutos.Location = new Point(3, 3);
            RankingProdutos.Name = "RankingProdutos";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            RankingProdutos.Series.Add(series2);
            RankingProdutos.Size = new Size(495, 268);
            RankingProdutos.TabIndex = 5;
            RankingProdutos.Text = "chart1";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(RankingProdutos, 0, 0);
            tableLayoutPanel1.Controls.Add(RankingFornecedores, 1, 0);
            tableLayoutPanel1.Location = new Point(12, 58);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 47.1559639F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 52.8440361F));
            tableLayoutPanel1.Size = new Size(1002, 583);
            tableLayoutPanel1.TabIndex = 6;
            // 
            // Grafico
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1043, 672);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(MesAtual);
            Controls.Add(Buscar);
            Controls.Add(dateFim);
            Controls.Add(dateInicio);
            Name = "Grafico";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)RankingFornecedores).EndInit();
            ((System.ComponentModel.ISupportInitialize)RankingProdutos).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DateTimePicker dateInicio;
        private System.Windows.Forms.DataVisualization.Charting.Chart RankingFornecedores;
        private DateTimePicker dateFim;
        private Button Buscar;
        private Button MesAtual;
        private System.Windows.Forms.DataVisualization.Charting.Chart RankingProdutos;
        private TableLayoutPanel tableLayoutPanel1;
    }
}
