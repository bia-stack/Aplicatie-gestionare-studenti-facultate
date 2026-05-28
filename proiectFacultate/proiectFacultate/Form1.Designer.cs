namespace proiectFacultate
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            
            menuStrip1 = new MenuStrip();
            contextMenuListView = new ContextMenuStrip(components);
            errorProvider1 = new ErrorProvider(components);

            
            fisierToolStripMenuItem = new ToolStripMenuItem();
            salvareTXTToolStripMenuItem = new ToolStripMenuItem();
            incarcareTXTToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            salvareXMLToolStripMenuItem = new ToolStripMenuItem();
            incarcareXMLToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            salvareJSONToolStripMenuItem = new ToolStripMenuItem();
            incarcareJSONToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            salvareSQLiteToolStripMenuItem = new ToolStripMenuItem();
            incarcareSQLiteToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator7 = new ToolStripSeparator();
            tiparireToolStripMenuItem = new ToolStripMenuItem();

            studentToolStripMenuItem = new ToolStripMenuItem();
            stergereStudentSelectatToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator5 = new ToolStripSeparator();
            sorteazaDupaMediaToolStripMenuItem = new ToolStripMenuItem();
            sorteazaDupaNumeToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator6 = new ToolStripSeparator();
            afiseazaPromovatiToolStripMenuItem = new ToolStripMenuItem();
            afiseazaRespinsiToolStripMenuItem = new ToolStripMenuItem();
            afiseazaTotiToolStripMenuItem = new ToolStripMenuItem();

            noteToolStripMenuItem = new ToolStripMenuItem();
            noteAleatoareToolStripMenuItem = new ToolStripMenuItem();
            stergeNoteleToolStripMenuItem = new ToolStripMenuItem();

            
            detaliiStudentToolStripMenuItem = new ToolStripMenuItem();
            stergeStudentContextToolStripMenuItem = new ToolStripMenuItem();

            
            panelAdaugare = new Panel();
            lblTitluAdaugare = new Label();
            lblPrenume = new Label();
            txtPrenume = new TextBox();
            lblNume = new Label();
            txtNume = new TextBox();
            lblAn = new Label();
            cmbAn = new ComboBox();
            lblNote = new Label();
            txtNote = new TextBox();
            lblDisciplina = new Label();
            cmbDisciplina = new ComboBox();
            btnAdauga = new Button();

            
            panelDreapta = new Panel();
            listView1 = new ListView();
            panelGrafic = new Panel();
            lblDrop = new Label();
            lblStatus = new Label();

            
            fisierToolStripMenuItem.Text = "&Fisier";
            fisierToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                salvareTXTToolStripMenuItem,
                incarcareTXTToolStripMenuItem,
                toolStripSeparator1,
                salvareXMLToolStripMenuItem,
                incarcareXMLToolStripMenuItem,
                toolStripSeparator2,
                salvareJSONToolStripMenuItem,
                incarcareJSONToolStripMenuItem,
                toolStripSeparator3,
                salvareSQLiteToolStripMenuItem,
                incarcareSQLiteToolStripMenuItem,
                toolStripSeparator7,
                tiparireToolStripMenuItem
            });

            salvareTXTToolStripMenuItem.Text = "Salvare TXT";
            salvareTXTToolStripMenuItem.Click += salvareTXTToolStripMenuItem_Click;

            incarcareTXTToolStripMenuItem.Text = "Incarcare TXT";
            incarcareTXTToolStripMenuItem.Click += incarcareTXTToolStripMenuItem_Click;

            salvareXMLToolStripMenuItem.Text = "Salvare XML";
            salvareXMLToolStripMenuItem.Click += salvareXMLToolStripMenuItem_Click;

            incarcareXMLToolStripMenuItem.Text = "Incarcare XML";
            incarcareXMLToolStripMenuItem.Click += incarcareXMLToolStripMenuItem_Click;

            salvareJSONToolStripMenuItem.Text = "Salvare JSON";
            salvareJSONToolStripMenuItem.Click += salvareJSONToolStripMenuItem_Click;

            incarcareJSONToolStripMenuItem.Text = "Incarcare JSON";
            incarcareJSONToolStripMenuItem.Click += incarcareJSONToolStripMenuItem_Click;

            tiparireToolStripMenuItem.Text = "&Tiparire";
            tiparireToolStripMenuItem.Click += tiparireToolStripMenuItem_Click;

            salvareSQLiteToolStripMenuItem.Text = "Salvare SQLite";
            salvareSQLiteToolStripMenuItem.Click += salvareSQLiteToolStripMenuItem_Click;

            incarcareSQLiteToolStripMenuItem.Text = "Incarcare SQLite";
            incarcareSQLiteToolStripMenuItem.Click += incarcareSQLiteToolStripMenuItem_Click;

            
            studentToolStripMenuItem.Text = "&Studenti";
            studentToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                stergereStudentSelectatToolStripMenuItem,
                toolStripSeparator5,
                sorteazaDupaMediaToolStripMenuItem,
                sorteazaDupaNumeToolStripMenuItem,
                toolStripSeparator6,
                afiseazaPromovatiToolStripMenuItem,
                afiseazaRespinsiToolStripMenuItem,
                afiseazaTotiToolStripMenuItem
            });

            stergereStudentSelectatToolStripMenuItem.Text = "Sterge Studentul Selectat";
            stergereStudentSelectatToolStripMenuItem.Click += stergereStudentSelectatToolStripMenuItem_Click;

            sorteazaDupaMediaToolStripMenuItem.Text = "Sorteaza dupa Medie";
            sorteazaDupaMediaToolStripMenuItem.Click += sorteazaDupaMediaToolStripMenuItem_Click;

            sorteazaDupaNumeToolStripMenuItem.Text = "Sorteaza dupa Nume";
            sorteazaDupaNumeToolStripMenuItem.Click += sorteazaDupaNumeToolStripMenuItem_Click;

            afiseazaPromovatiToolStripMenuItem.Text = "Afiseaza Promovati";
            afiseazaPromovatiToolStripMenuItem.Click += afiseazaPromovatiToolStripMenuItem_Click;

            afiseazaRespinsiToolStripMenuItem.Text = "Afiseaza Respinsi";
            afiseazaRespinsiToolStripMenuItem.Click += afiseazaRespinsiToolStripMenuItem_Click;

            afiseazaTotiToolStripMenuItem.Text = "Afiseaza Toti";
            afiseazaTotiToolStripMenuItem.Click += afiseazaTotiToolStripMenuItem_Click;

            
            noteToolStripMenuItem.Text = "&Note";
            noteToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                noteAleatoareToolStripMenuItem,
                stergeNoteleToolStripMenuItem
            });

            noteAleatoareToolStripMenuItem.Text = "Note Aleatoare";
            noteAleatoareToolStripMenuItem.Click += noteAleatoareToolStripMenuItem_Click;

            stergeNoteleToolStripMenuItem.Text = "Sterge Campurile";
            stergeNoteleToolStripMenuItem.Click += stergeNoteleToolStripMenuItem_Click;

            
            menuStrip1.Items.AddRange(new ToolStripItem[] {
                fisierToolStripMenuItem,
                studentToolStripMenuItem,
                noteToolStripMenuItem
            });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1000, 24);

            

            detaliiStudentToolStripMenuItem.Text = "Detalii Student";
            detaliiStudentToolStripMenuItem.Click += detaliiStudentToolStripMenuItem_Click;

            stergeStudentContextToolStripMenuItem.Text = "Sterge Student";
            stergeStudentContextToolStripMenuItem.Click += stergeStudentContextToolStripMenuItem_Click;

            contextMenuListView.Items.AddRange(new ToolStripItem[] {
                detaliiStudentToolStripMenuItem,
                stergeStudentContextToolStripMenuItem
            });
            contextMenuListView.Opening += contextMenuListView_Opening;

            

            panelAdaugare.Location = new Point(0, 24);
            panelAdaugare.Size = new Size(240, 580);
            panelAdaugare.BackColor = Color.AliceBlue;
            panelAdaugare.BorderStyle = BorderStyle.FixedSingle;

            lblTitluAdaugare.Text = "Adaugare Student";
            lblTitluAdaugare.Location = new Point(10, 10);
            lblTitluAdaugare.Size = new Size(220, 24);
            lblTitluAdaugare.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitluAdaugare.ForeColor = Color.SteelBlue;
            lblTitluAdaugare.TextAlign = ContentAlignment.MiddleCenter;
            lblTitluAdaugare.BorderStyle = BorderStyle.Fixed3D;

            lblPrenume.Text = "Prenume:";
            lblPrenume.Location = new Point(10, 50);
            lblPrenume.Size = new Size(70, 23);
            lblPrenume.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            txtPrenume.Location = new Point(85, 48);
            txtPrenume.Size = new Size(140, 23);
            txtPrenume.Name = "txtPrenume";
            txtPrenume.Font = new Font("Segoe UI", 9F);

            lblNume.Text = "Nume:";
            lblNume.Location = new Point(10, 85);
            lblNume.Size = new Size(70, 23);
            lblNume.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            txtNume.Location = new Point(85, 83);
            txtNume.Size = new Size(140, 23);
            txtNume.Name = "txtNume";
            txtNume.Font = new Font("Segoe UI", 9F);

            lblAn.Text = "An:";
            lblAn.Location = new Point(10, 120);
            lblAn.Size = new Size(70, 23);
            lblAn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            cmbAn.Location = new Point(85, 118);
            cmbAn.Size = new Size(140, 23);
            cmbAn.Name = "cmbAn";
            cmbAn.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAn.Font = new Font("Segoe UI", 9F);

            lblDisciplina.Text = "Disciplina:";
            lblDisciplina.Location = new Point(10, 155);
            lblDisciplina.Size = new Size(70, 23);
            lblDisciplina.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            cmbDisciplina.Location = new Point(85, 153);
            cmbDisciplina.Size = new Size(140, 23);
            cmbDisciplina.Name = "cmbDisciplina";
            cmbDisciplina.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDisciplina.Font = new Font("Segoe UI", 9F);

            lblNote.Text = "Note (1-10):";
            lblNote.Location = new Point(10, 190);
            lblNote.Size = new Size(220, 18);
            lblNote.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            txtNote.Location = new Point(10, 210);
            txtNote.Size = new Size(215, 23);
            txtNote.Name = "txtNote";
            txtNote.Font = new Font("Segoe UI", 9F);
            txtNote.PlaceholderText = "ex: 8 7 9 6";
            txtNote.KeyPress += txtNote_KeyPress;
            txtNote.Validating += txtNote_Validating;

            btnAdauga.Text = "&Adauga Student";
            btnAdauga.Location = new Point(10, 250);
            btnAdauga.Size = new Size(215, 35);
            btnAdauga.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdauga.BackColor = Color.SteelBlue;
            btnAdauga.ForeColor = Color.White;
            btnAdauga.FlatStyle = FlatStyle.Flat;
            btnAdauga.Click += btnAdauga_Click;

            
            Label lblDropTitlu = new Label();
            lblDropTitlu.Text = "Zona DROP:";
            lblDropTitlu.Location = new Point(10, 310);
            lblDropTitlu.Size = new Size(215, 18);
            lblDropTitlu.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblDropTitlu.ForeColor = Color.Gray;

            lblDrop.Location = new Point(10, 330);
            lblDrop.Size = new Size(215, 50);
            lblDrop.Name = "lblDrop";
            lblDrop.BorderStyle = BorderStyle.Fixed3D;
            lblDrop.Font = new Font("Segoe UI", 8F);
            lblDrop.ForeColor = Color.DarkBlue;
            lblDrop.Text = "Trage un student aici...";
            lblDrop.TextAlign = ContentAlignment.MiddleCenter;
            lblDrop.BackColor = Color.LightCyan;

            panelAdaugare.Controls.Add(lblTitluAdaugare);
            panelAdaugare.Controls.Add(lblPrenume);
            panelAdaugare.Controls.Add(txtPrenume);
            panelAdaugare.Controls.Add(lblNume);
            panelAdaugare.Controls.Add(txtNume);
            panelAdaugare.Controls.Add(lblAn);
            panelAdaugare.Controls.Add(cmbAn);
            panelAdaugare.Controls.Add(lblDisciplina);
            panelAdaugare.Controls.Add(cmbDisciplina);
            panelAdaugare.Controls.Add(lblNote);
            panelAdaugare.Controls.Add(txtNote);
            panelAdaugare.Controls.Add(btnAdauga);
            panelAdaugare.Controls.Add(lblDropTitlu);
            panelAdaugare.Controls.Add(lblDrop);

            

            panelDreapta.Location = new Point(242, 24);
            panelDreapta.Size = new Size(758, 580);
            panelDreapta.BackColor = Color.White;

            
            listView1.Location = new Point(0, 0);
            listView1.Size = new Size(758, 300);
            listView1.Name = "listView1";
            listView1.ContextMenuStrip = contextMenuListView;
            listView1.Font = new Font("Segoe UI", 9F);

            
            panelGrafic.Location = new Point(0, 305);
            panelGrafic.Size = new Size(758, 235);
            panelGrafic.Name = "panelGrafic";
            panelGrafic.BackColor = Color.WhiteSmoke;
            panelGrafic.BorderStyle = BorderStyle.Fixed3D;
            panelGrafic.Paint += panelGrafic_Paint;

            panelDreapta.Controls.Add(listView1);
            panelDreapta.Controls.Add(panelGrafic);

            
            lblStatus.Location = new Point(0, 606);
            lblStatus.Size = new Size(1000, 22);
            lblStatus.Name = "lblStatus";
            lblStatus.Font = new Font("Segoe UI", 8F);
            lblStatus.ForeColor = Color.DarkSlateGray;
            lblStatus.BorderStyle = BorderStyle.Fixed3D;
            lblStatus.Text = "Gata.";

           

            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();

            errorProvider1.ContainerControl = this;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 630);
            Text = "Catalog Studenti - Proiect Facultate";
            MinimumSize = new Size(800, 600);
            BackColor = Color.White;
            MainMenuStrip = menuStrip1;

            Controls.Add(menuStrip1);
            Controls.Add(panelAdaugare);
            Controls.Add(panelDreapta);
            Controls.Add(lblStatus);

            Load += Form1_Load;

            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        
        private MenuStrip menuStrip1;
        private ContextMenuStrip contextMenuListView;
        private ErrorProvider errorProvider1;

        private ToolStripMenuItem fisierToolStripMenuItem;
        private ToolStripMenuItem salvareTXTToolStripMenuItem;
        private ToolStripMenuItem incarcareTXTToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem salvareXMLToolStripMenuItem;
        private ToolStripMenuItem incarcareXMLToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem salvareJSONToolStripMenuItem;
        private ToolStripMenuItem incarcareJSONToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripMenuItem salvareSQLiteToolStripMenuItem;
        private ToolStripMenuItem incarcareSQLiteToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator7;
        private ToolStripMenuItem tiparireToolStripMenuItem;

        private ToolStripMenuItem studentToolStripMenuItem;
        private ToolStripMenuItem stergereStudentSelectatToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator5;
        private ToolStripMenuItem sorteazaDupaMediaToolStripMenuItem;
        private ToolStripMenuItem sorteazaDupaNumeToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator6;
        private ToolStripMenuItem afiseazaPromovatiToolStripMenuItem;
        private ToolStripMenuItem afiseazaRespinsiToolStripMenuItem;
        private ToolStripMenuItem afiseazaTotiToolStripMenuItem;

        private ToolStripMenuItem noteToolStripMenuItem;
        private ToolStripMenuItem noteAleatoareToolStripMenuItem;
        private ToolStripMenuItem stergeNoteleToolStripMenuItem;

        private ToolStripMenuItem detaliiStudentToolStripMenuItem;
        private ToolStripMenuItem stergeStudentContextToolStripMenuItem;

        private Panel panelAdaugare;
        private Label lblTitluAdaugare;
        private Label lblPrenume;
        private TextBox txtPrenume;
        private Label lblNume;
        private TextBox txtNume;
        private Label lblAn;
        private ComboBox cmbAn;
        private Label lblDisciplina;
        private ComboBox cmbDisciplina;
        private Label lblNote;
        private TextBox txtNote;
        private Button btnAdauga;
        private Label lblDrop;

        private Panel panelDreapta;
        private ListView listView1;
        private Panel panelGrafic;
        private Label lblStatus;
    }
}
