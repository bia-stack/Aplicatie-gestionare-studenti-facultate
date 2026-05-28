using System.Xml.Serialization;

namespace proiectFacultate
{
    
    [Serializable]
    public class Student : ICloneable, IComparable, IEvaluabil
    {
        
        private string nume;
        private string prenume;
        private int an;         
        private int[] note;     
        private int nrNote;     

        

        public Student()
        {
            nume = "";
            prenume = "";
            an = 1;
            note = new int[20];
            nrNote = 0;
        }

        public Student(string nume, string prenume, int an, int[] note)
        {
            this.nume = nume;
            this.prenume = prenume;
            this.an = an;

            this.note = new int[20];
            this.nrNote = note.Length;
            for (int i = 0; i < nrNote; i++)
                this.note[i] = note[i];
        }

        
        public Student(Student other)
        {
            this.nume = other.nume;
            this.prenume = other.prenume;
            this.an = other.an;
            this.nrNote = other.nrNote;
            this.note = new int[20];
            for (int i = 0; i < nrNote; i++)
                this.note[i] = other.note[i];
        }

        

        public string Nume
        {
            get { return nume; }
            set { nume = value; }
        }

        public string Prenume
        {
            get { return prenume; }
            set { prenume = value; }
        }

        public int An
        {
            get { return an; }
            set { an = value; }
        }

        
        [XmlArray("Note")]
        [XmlArrayItem("Nota")]
        public int[] Note
        {
            get
            {
                int[] rezultat = new int[nrNote];
                for (int i = 0; i < nrNote; i++)
                    rezultat[i] = note[i];
                return rezultat;
            }
            set
            {
                nrNote = value.Length;
                note = new int[20];
                for (int i = 0; i < nrNote; i++)
                    note[i] = value[i];
            }
        }

        public int NrNote
        {
            get { return nrNote; }
        }

        

        public double calculeazaMedia()
        {
            if (nrNote == 0) return 0;
            double suma = 0;
            for (int i = 0; i < nrNote; i++)
                suma += note[i];
            return suma / nrNote;
        }

        public bool estePromovat()
        {
            return calculeazaMedia() >= 5.0;
        }

        public string getRaport()
        {
            return string.Format("{0} {1} (An {2}) - Media: {3:F2} - {4}",
                prenume, nume, an,
                calculeazaMedia(),
                estePromovat() ? "PROMOVAT" : "RESPINS");
        }

        
        public bool adaugaNota(int nota)
        {
            if (nota < 1 || nota > 10) return false;
            if (nrNote >= 20) return false;
            note[nrNote++] = nota;
            return true;
        }

        
        public bool stergeUltimaNota()
        {
            if (nrNote == 0) return false;
            note[--nrNote] = 0;
            return true;
        }

        
        public static bool operator >(Student s1, Student s2)
        {
            return s1.calculeazaMedia() > s2.calculeazaMedia();
        }

        
        public static bool operator <(Student s1, Student s2)
        {
            return s1.calculeazaMedia() < s2.calculeazaMedia();
        }

        
        public static Student operator ++(Student s)
        {
            Student nou = new Student(s);
            if (nou.nrNote > 0 && nou.note[nou.nrNote - 1] < 10)
                nou.note[nou.nrNote - 1]++;
            return nou;
        }

        
        public static Student operator --(Student s)
        {
            Student nou = new Student(s);
            if (nou.nrNote > 0 && nou.note[nou.nrNote - 1] > 1)
                nou.note[nou.nrNote - 1]--;
            return nou;
        }

        
        public static explicit operator double(Student s)
        {
            return s.calculeazaMedia();
        }

        

        public object Clone()
        {
            return new Student(this);
        }

        

        public int CompareTo(object? obj)
        {
            if (obj == null) return 1;
            Student? altStudent = obj as Student;
            if (altStudent == null) return 1;

            double media1 = this.calculeazaMedia();
            double media2 = altStudent.calculeazaMedia();

            if (media1 > media2) return 1;
            if (media1 < media2) return -1;
            return 0;
        }

       

        public override string ToString()
        {
            return string.Format("{0} {1} | An {2} | Media: {3:F2}",
                prenume, nume, an, calculeazaMedia());
        }
    }
}
