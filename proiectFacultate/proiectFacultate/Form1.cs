using System.Drawing.Printing;
using System.Text.Json;
using System.Xml.Serialization;
using Microsoft.Data.Sqlite;

namespace proiectFacultate
{
    public partial class Form1 : Form
    {
        
        Catalog catalog = new Catalog("Facultatea de Informatica", "2024-2025");

        
        List<Disciplina> discipline = new List<Disciplina>();

        
        Color chenarGrafic = Color.SteelBlue;
        Color culoareBare = Color.CornflowerBlue;
        Color culoareText = Color.DarkSlateGray;
        Color trendLine = Color.OrangeRed;
        int margine = 15;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
            discipline.Add(new Disciplina("INF101", "Programare", 6, "Examen"));
            discipline.Add(new Disciplina("INF102", "Matematica", 5, "Examen"));
            discipline.Add(new Disciplina("INF103", "Retele", 4, "Colocviu"));
            discipline.Add(new Disciplina("INF104", "Baze de Date", 5, "Examen"));
            discipline.Add(new Disciplina("INF105", "Algoritmi", 6, "Examen"));

            
            cmbDisciplina.Items.Clear();
            foreach (Disciplina d in discipline)
                cmbDisciplina.Items.Add(d.NumeDisciplina);
            if (cmbDisciplina.Items.Count > 0)
                cmbDisciplina.SelectedIndex = 0;

           
            cmbAn.Items.Clear();
            cmbAn.Items.AddRange(new string[] { "1", "2", "3", "4" });
            cmbAn.SelectedIndex = 0;

            listView1.View = View.Details;
            listView1.GridLines = true;
            listView1.FullRowSelect = true;
            listView1.Columns.Add("Prenume", 90);
            listView1.Columns.Add("Nume", 90);
            listView1.Columns.Add("An", 40);
            listView1.Columns.Add("Media", 60);
            listView1.Columns.Add("Status", 80);
            listView1.Columns.Add("Note", 180);

            
            listView1.ItemDrag += listView1_ItemDrag;
            lblDrop.AllowDrop = true;
            lblDrop.DragEnter += lblDrop_DragEnter;
            lblDrop.DragDrop += lblDrop_DragDrop;

            
            adaugaDateDemo();
            reincarcaListView();
        }

        private void adaugaDateDemo()
        {
            catalog.adaugaStudent(new Student("Popescu", "Ion", 1, new int[] { 8, 7, 9 }));
            catalog.adaugaStudent(new Student("Ionescu", "Maria", 2, new int[] { 6, 5, 7, 8 }));
            catalog.adaugaStudent(new Student("Georgescu", "Andrei", 1, new int[] { 4, 3, 5 }));
            catalog.adaugaStudent(new Student("Dumitrescu", "Elena", 3, new int[] { 9, 10, 9, 8 }));
            catalog.adaugaStudent(new Student("Popa", "Mihai", 2, new int[] { 5, 6, 5 }));
        }

       

        private void reincarcaListView()
        {
            listView1.Items.Clear();
            foreach (Student s in catalog)
            {
                ListViewItem item = new ListViewItem(s.Prenume);
                item.SubItems.Add(s.Nume);
                item.SubItems.Add(s.An.ToString());
                item.SubItems.Add(s.calculeazaMedia().ToString("F2"));
                item.SubItems.Add(s.estePromovat() ? "PROMOVAT" : "RESPINS");
                item.SubItems.Add(string.Join(", ", s.Note));

                item.ForeColor = Color.Black;

                listView1.Items.Add(item);
            }

            lblStatus.Text = string.Format("Total: {0} studenti | Promovati: {1} | Respinsi: {2} | Media generala: {3:F2}",
                catalog.Count,
                catalog.getPromovati().Count,
                catalog.getRespinsi().Count,
                catalog.calculeazaMediaGenerala());

            
            panelGrafic.Invalidate();
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            
            string prenume = txtPrenume.Text.Trim();
            if (prenume == "")
            {
                errorProvider1.SetError(txtPrenume, "Prenumele este obligatoriu!");
                txtPrenume.Focus();
                return;
            }
            errorProvider1.SetError(txtPrenume, "");

            
            string nume = txtNume.Text.Trim();
            if (nume == "")
            {
                errorProvider1.SetError(txtNume, "Numele este obligatoriu!");
                txtNume.Focus();
                return;
            }
            errorProvider1.SetError(txtNume, "");

          
            int an = 1;
            try
            {
                an = Convert.ToInt32(cmbAn.Text);
            }
            catch (Exception ex)
            {
                errorProvider1.SetError(cmbAn, "Anul trebuie sa fie un numar!");
                cmbAn.Focus();
                return;
            }

            if (an < 1 || an > 4)
            {
                errorProvider1.SetError(cmbAn, "Anul trebuie sa fie intre 1 si 4!");
                cmbAn.Focus();
                return;
            }
            errorProvider1.SetError(cmbAn, "");

            
            string sirNote = txtNote.Text.Trim();
            int[] note;
            if (sirNote == "")
            {
                note = new int[] { };
            }
            else
            {
                try
                {
                    note = sirNote.Split(' ')
                                  .Where(s => s != "")
                                  .Select(s => Convert.ToInt32(s))
                                  .ToArray();

                    foreach (int nota in note)
                    {
                        if (nota < 1 || nota > 10)
                        {
                            errorProvider1.SetError(txtNote, "Fiecare nota trebuie sa fie intre 1 si 10!");
                            txtNote.Focus();
                            return;
                        }
                    }
                }
                catch (Exception ex)
                {
                    errorProvider1.SetError(txtNote, "Notele trebuie sa fie numere separate prin spatiu!");
                    txtNote.Focus();
                    return;
                }
            }
            errorProvider1.SetError(txtNote, "");

            
            Student student = new Student(nume, prenume, an, note);
            catalog.adaugaStudent(student);

            
            txtPrenume.Text = "";
            txtNume.Text = "";
            txtNote.Text = "";
            cmbAn.SelectedIndex = 0;
            txtPrenume.Focus();

            reincarcaListView();

            MessageBox.Show(
                string.Format("Studentul {0} {1} a fost adaugat cu succes!", prenume, nume),
                "Adaugare Student",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        
        private void stergereStudentSelectatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedIndices.Count == 0)
            {
                MessageBox.Show("Selectati un student din lista!", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = listView1.SelectedIndices[0];
            Student s = catalog[index];

            DialogResult result = MessageBox.Show(
                string.Format("Stergeti studentul {0} {1}?", s.Prenume, s.Nume),
                "Confirmare Stergere",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                catalog.stergeStudent(index);
                reincarcaListView();
            }
        }

        

        private void sorteazaDupaMediaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            catalog.sorteazaDupaMedia();
            reincarcaListView();
            MessageBox.Show("Studentii au fost sortati dupa medie (descrescator).", "Sortare", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void sorteazaDupaNumeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            catalog.sorteazaDupaNumeComplet();
            reincarcaListView();
            MessageBox.Show("Studentii au fost sortati alfabetic.", "Sortare", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        

        private void afiseazaPromovatiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();
            foreach (Student s in catalog.getPromovati())
            {
                ListViewItem item = new ListViewItem(s.Prenume);
                item.SubItems.Add(s.Nume);
                item.SubItems.Add(s.An.ToString());
                item.SubItems.Add(s.calculeazaMedia().ToString("F2"));
                item.SubItems.Add("PROMOVAT");
                item.SubItems.Add(string.Join(", ", s.Note));
                item.ForeColor = Color.Black;
                listView1.Items.Add(item);
            }
            lblStatus.Text = string.Format("Afisati: {0} studenti PROMOVATI", catalog.getPromovati().Count);
        }

        private void afiseazaRespinsiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();
            foreach (Student s in catalog.getRespinsi())
            {
                ListViewItem item = new ListViewItem(s.Prenume);
                item.SubItems.Add(s.Nume);
                item.SubItems.Add(s.An.ToString());
                item.SubItems.Add(s.calculeazaMedia().ToString("F2"));
                item.SubItems.Add("RESPINS");
                item.SubItems.Add(string.Join(", ", s.Note));
                item.ForeColor = Color.Black;
                listView1.Items.Add(item);
            }
            lblStatus.Text = string.Format("Afisati: {0} studenti RESPINSI", catalog.getRespinsi().Count);
        }

        private void afiseazaTotiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            reincarcaListView();
        }

       

        private void noteAleatoareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            txtNote.Text = "";
            int nrNote = rnd.Next(2, 6);
            for (int i = 0; i < nrNote; i++)
            {
                if (i > 0) txtNote.Text += " ";
                txtNote.Text += rnd.Next(1, 11).ToString();
            }
        }

        private void stergeNoteleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtNote.Text = "";
            txtPrenume.Text = "";
            txtNume.Text = "";
            cmbAn.SelectedIndex = 0;
            errorProvider1.Clear();
            txtPrenume.Focus();
        }

        

        private void salvareTXTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "Fisier text (*.txt)|*.txt|Toate Fisierele (*.*)|*.*";
            dlg.FileName = "catalog_studenti.txt";

            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                StreamWriter sw = new StreamWriter(dlg.FileName);
                sw.WriteLine("=== CATALOG STUDENTI ===");
                sw.WriteLine("Facultate: " + catalog.NumeFacultate);
                sw.WriteLine("An universitar: " + catalog.AnUniversitar);
                sw.WriteLine("========================");
                foreach (Student s in catalog)
                    sw.WriteLine(s.getRaport());
                sw.WriteLine("========================");
                sw.WriteLine(string.Format("Media generala: {0:F2}", catalog.calculeazaMediaGenerala()));
                sw.Close();

                MessageBox.Show("Fisierul TEXT a fost salvat cu succes!\n" + dlg.FileName, "Salvare TXT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la salvare: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void incarcareTXTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Fisierele text sunt doar pentru export. Folositi formatul XML sau JSON pentru incarcare.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void salvareXMLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "Fisier XML (*.xml)|*.xml|Toate Fisierele (*.*)|*.*";
            dlg.FileName = "catalog_studenti.xml";

            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                FileStream fs = new FileStream(dlg.FileName, FileMode.Create, FileAccess.Write);
                XmlSerializer serializer = new XmlSerializer(typeof(Catalog));
                serializer.Serialize(fs, catalog);
                fs.Close();

                MessageBox.Show("Fisierul XML a fost salvat cu succes!\n" + dlg.FileName, "Salvare XML", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la salvare XML: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void incarcareXMLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Fisier XML (*.xml)|*.xml|Toate Fisierele (*.*)|*.*";

            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                FileStream fs = new FileStream(dlg.FileName, FileMode.Open, FileAccess.Read);
                XmlSerializer serializer = new XmlSerializer(typeof(Catalog));
                catalog = (Catalog)serializer.Deserialize(fs);
                fs.Close();

                reincarcaListView();
                MessageBox.Show("Datele au fost incarcate din XML cu succes!\n" + dlg.FileName, "Incarcare XML", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la incarcare XML: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void salvareJSONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "Fisier JSON (*.json)|*.json|Toate Fisierele (*.*)|*.*";
            dlg.FileName = "catalog_studenti.json";

            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(catalog.Studenti, options);
                File.WriteAllText(dlg.FileName, json);

                MessageBox.Show("Fisierul JSON a fost salvat cu succes!\n" + dlg.FileName, "Salvare JSON", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la salvare JSON: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void incarcareJSONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Fisier JSON (*.json)|*.json|Toate Fisierele (*.*)|*.*";

            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                string json = File.ReadAllText(dlg.FileName);
                List<Student> lista = JsonSerializer.Deserialize<List<Student>>(json);

                catalog = new Catalog("Facultatea de Informatica", "2024-2025");
                foreach (Student s in lista)
                    catalog.adaugaStudent(s);

                reincarcaListView();
                MessageBox.Show("Datele au fost incarcate din JSON cu succes!\n" + dlg.FileName, "Incarcare JSON", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la incarcare JSON: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void salvareSQLiteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "Baza de date SQLite (*.db)|*.db|Toate Fisierele (*.*)|*.*";
            dlg.FileName = "catalog_studenti.db";

            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                string connectionString = "Data Source=" + dlg.FileName;
                using (SqliteConnection conn = new SqliteConnection(connectionString))
                {
                    conn.Open();

                    
                    SqliteCommand cmdCreate = conn.CreateCommand();
                    cmdCreate.CommandText = @"
                        DROP TABLE IF EXISTS Studenti;
                        CREATE TABLE Studenti (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Nume TEXT NOT NULL,
                            Prenume TEXT NOT NULL,
                            An INTEGER NOT NULL,
                            Note TEXT NOT NULL
                        );";
                    cmdCreate.ExecuteNonQuery();

                    
                    foreach (Student s in catalog)
                    {
                        SqliteCommand cmdInsert = conn.CreateCommand();
                        cmdInsert.CommandText = "INSERT INTO Studenti (Nume, Prenume, An, Note) VALUES (@nume, @prenume, @an, @note)";
                        cmdInsert.Parameters.AddWithValue("@nume", s.Nume);
                        cmdInsert.Parameters.AddWithValue("@prenume", s.Prenume);
                        cmdInsert.Parameters.AddWithValue("@an", s.An);
                        cmdInsert.Parameters.AddWithValue("@note", string.Join(" ", s.Note));
                        cmdInsert.ExecuteNonQuery();
                    }

                    conn.Close();
                }

                MessageBox.Show("Baza de date SQLite a fost salvata cu succes!\n" + dlg.FileName, "Salvare SQLite", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la salvare SQLite: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void incarcareSQLiteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Baza de date SQLite (*.db)|*.db|Toate Fisierele (*.*)|*.*";

            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                string connectionString = "Data Source=" + dlg.FileName;
                using (SqliteConnection conn = new SqliteConnection(connectionString))
                {
                    conn.Open();

                    SqliteCommand cmdSelect = conn.CreateCommand();
                    cmdSelect.CommandText = "SELECT Nume, Prenume, An, Note FROM Studenti";

                    catalog = new Catalog("Facultatea de Informatica", "2024-2025");

                    using (SqliteDataReader reader = cmdSelect.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string nume = reader.GetString(0);
                            string prenume = reader.GetString(1);
                            int an = reader.GetInt32(2);
                            string noteStr = reader.GetString(3);

                            int[] note = noteStr.Trim() == ""
                                ? new int[] { }
                                : noteStr.Split(' ').Select(s => Convert.ToInt32(s)).ToArray();

                            Student s = new Student(nume, prenume, an, note);
                            catalog.adaugaStudent(s);
                        }
                    }

                    conn.Close();
                }

                reincarcaListView();
                MessageBox.Show("Datele au fost incarcate din SQLite cu succes!\n" + dlg.FileName, "Incarcare SQLite", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la incarcare SQLite: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tiparireToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += new PrintPageEventHandler(pd_page);
            PrintDialog dlg = new PrintDialog();
            dlg.Document = pd;
            if (dlg.ShowDialog() == DialogResult.OK)
                pd.Print();
        }

        private void pd_page(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font fontTitlu = new Font(FontFamily.GenericSansSerif, 14, FontStyle.Bold);
            Font fontNormal = new Font(FontFamily.GenericSansSerif, 10);
            Brush brNegru = new SolidBrush(Color.Black);
            Brush brRosu = new SolidBrush(Color.Red);
            Brush brVerde = new SolidBrush(Color.DarkGreen);

            int x = 50;
            int y = 50;
            int pasY = 20;

            g.DrawString("CATALOG STUDENTI", fontTitlu, brNegru, x, y);
            y += 30;
            g.DrawString("Facultate: " + catalog.NumeFacultate, fontNormal, brNegru, x, y);
            y += pasY;
            g.DrawString("An universitar: " + catalog.AnUniversitar, fontNormal, brNegru, x, y);
            y += pasY;
            g.DrawLine(new Pen(Color.Black), x, y, 550, y);
            y += pasY;

            foreach (Student s in catalog)
            {
                Brush br = s.estePromovat() ? brVerde : brRosu;
                g.DrawString(s.getRaport(), fontNormal, br, x, y);
                y += pasY;
            }

            g.DrawLine(new Pen(Color.Black), x, y, 550, y);
            y += pasY;
            g.DrawString(string.Format("Media generala: {0:F2}", catalog.calculeazaMediaGenerala()), fontNormal, brNegru, x, y);
        }


        private void panelGrafic_Paint(object sender, PaintEventArgs e)
        {
            deseneazaGraficMediane(e.Graphics,
                panelGrafic.ClientRectangle.X,
                panelGrafic.ClientRectangle.Y,
                panelGrafic.ClientRectangle.Width,
                panelGrafic.ClientRectangle.Height);
        }

        private void deseneazaGraficMediane(Graphics graphics, int x, int y, int width, int height)
        {
            if (catalog.Count == 0) return;

            
            Pen penC = new Pen(chenarGrafic, 3);
            Rectangle rct = new Rectangle(x + margine, y + 2 * margine, width - 2 * margine, height - 4 * margine);
            graphics.DrawRectangle(penC, rct);

            
            int nrStudenti = catalog.Count;
            double latimeBara = rct.Width / nrStudenti / 2.0;
            double distantaBare = (rct.Width - nrStudenti * latimeBara) / (nrStudenti + 1);

            Brush brB = new SolidBrush(culoareBare);
            Brush brT = new SolidBrush(culoareText);
            Font fontMic = new Font(FontFamily.GenericSansSerif, 7);

            double maxMedia = 10.0; 

            Rectangle[] rectangles = new Rectangle[nrStudenti];
            for (int i = 0; i < nrStudenti; i++)
            {
                Student s = catalog[i];
                double media = s.calculeazaMedia();

                int inaltime = (int)(rct.Height * media / maxMedia);
                rectangles[i] = new Rectangle(
                    (int)(rct.Location.X + i * latimeBara + (i + 1) * distantaBare),
                    rct.Location.Y + rct.Height - inaltime,
                    (int)latimeBara,
                    inaltime
                );

                
                Brush brBar = s.estePromovat()
                    ? new SolidBrush(Color.CornflowerBlue)
                    : new SolidBrush(Color.Salmon);

                graphics.FillRectangle(brBar, rectangles[i]);
                graphics.DrawRectangle(new Pen(chenarGrafic, 1), rectangles[i]);

                
                graphics.DrawString(
                    media.ToString("F1"),
                    fontMic,
                    brT,
                    new Point(
                        (int)(rectangles[i].Location.X),
                        rectangles[i].Location.Y - 14
                    )
                );

                
                graphics.DrawString(
                    s.Prenume.Length > 5 ? s.Prenume.Substring(0, 5) : s.Prenume,
                    fontMic,
                    brT,
                    new Point(
                        (int)(rectangles[i].Location.X),
                        rct.Location.Y + rct.Height + 2
                    )
                );
            }

            
            if (nrStudenti > 1)
            {
                Pen penTL = new Pen(trendLine, 2);
                for (int i = 0; i < nrStudenti - 1; i++)
                {
                    graphics.DrawLine(penTL,
                        new Point(
                            (int)(rectangles[i].Location.X + latimeBara / 2),
                            rectangles[i].Location.Y),
                        new Point(
                            (int)(rectangles[i + 1].Location.X + latimeBara / 2),
                            rectangles[i + 1].Location.Y)
                    );
                }
            }
        }

        

        private void listView1_ItemDrag(object sender, ItemDragEventArgs e)
        {
            ListViewItem item = (ListViewItem)e.Item;
            listView1.DoDragDrop(item.SubItems[0].Text + " " + item.SubItems[1].Text + " - Media: " + item.SubItems[3].Text, DragDropEffects.Copy);
        }

        private void lblDrop_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Text))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        private void lblDrop_DragDrop(object sender, DragEventArgs e)
        {
            lblDrop.Text = e.Data.GetData(DataFormats.Text).ToString();
        }

        

        private void contextMenuListView_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            bool areSelectie = listView1.SelectedIndices.Count > 0;
            stergeStudentContextToolStripMenuItem.Enabled = areSelectie;
            detaliiStudentToolStripMenuItem.Enabled = areSelectie;
        }

        private void detaliiStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedIndices.Count == 0) return;
            int index = listView1.SelectedIndices[0];
            Student s = catalog[index];

            string mesaj = string.Format(
                "Prenume: {0}\nNume: {1}\nAn: {2}\nNote: {3}\nMedia: {4:F2}\nStatus: {5}",
                s.Prenume, s.Nume, s.An,
                string.Join(", ", s.Note),
                s.calculeazaMedia(),
                s.estePromovat() ? "PROMOVAT" : "RESPINS"
            );

            MessageBox.Show(mesaj, "Detalii Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void stergeStudentContextToolStripMenuItem_Click(object sender, EventArgs e)
        {
            stergereStudentSelectatToolStripMenuItem_Click(sender, e);
        }


        private void txtNote_KeyPress(object sender, KeyPressEventArgs e)
        {
            
            if ((e.KeyChar >= '0' && e.KeyChar <= '9') || e.KeyChar == ' ' || e.KeyChar == 8)
                e.Handled = false;
            else
                e.Handled = true;
        }

        private void txtNote_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb.Text.Trim() == "") return;

            try
            {
                int[] note = tb.Text.Trim().Split(' ')
                               .Where(s => s != "")
                               .Select(s => Convert.ToInt32(s))
                               .ToArray();

                foreach (int nota in note)
                    if (nota < 1 || nota > 10)
                    {
                        errorProvider1.SetError(tb, "Notele trebuie sa fie intre 1 si 10!");
                        return;
                    }

                errorProvider1.SetError(tb, "");
            }
            catch
            {
                errorProvider1.SetError(tb, "Format invalid! Separati notele prin spatiu.");
            }
        }
    }
}
