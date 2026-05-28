using System.Collections;

namespace proiectFacultate
{
    [Serializable]
    public class Catalog : IEnumerable
    {
        private List<Student> studenti;
        private string numeFacultate;
        private string anUniversitar;

        public Catalog()
        {
            studenti = new List<Student>();
            numeFacultate = "";
            anUniversitar = "";
        }

        public Catalog(string facultate, string an)
        {
            studenti = new List<Student>();
            this.numeFacultate = facultate;
            this.anUniversitar = an;
        }

        public string NumeFacultate
        {
            get { return numeFacultate; }
            set { numeFacultate = value; }
        }

        public string AnUniversitar
        {
            get { return anUniversitar; }
            set { anUniversitar = value; }
        }

        public int Count
        {
            get { return studenti.Count; }
        }

        public Student this[int index]
        {
            get { return studenti[index]; }
            set { studenti[index] = value; }
        }

        public List<Student> Studenti
        {
            get { return studenti; }
            set { studenti = value; }
        }

        public void adaugaStudent(Student s)
        {
            studenti.Add(s);
        }

        public bool stergeStudent(int index)
        {
            if (index < 0 || index >= studenti.Count) return false;
            studenti.RemoveAt(index);
            return true;
        }

        public void sorteazaDupaMedia()
        {
            studenti.Sort();
            studenti.Reverse();
        }
        public void sorteazaDupaNumeComplet()
        {
            studenti.Sort((s1, s2) =>
                string.Compare(s1.Nume + s1.Prenume, s2.Nume + s2.Prenume));
        }

        public List<Student> getPromovati()
        {
            List<Student> rezultat = new List<Student>();
            foreach (Student s in studenti)
                if (s.estePromovat())
                    rezultat.Add(s);
            return rezultat;
        }

        public List<Student> getRespinsi()
        {
            List<Student> rezultat = new List<Student>();
            foreach (Student s in studenti)
                if (!s.estePromovat())
                    rezultat.Add(s);
            return rezultat;
        }

        public double calculeazaMediaGenerala()
        {
            if (studenti.Count == 0) return 0;
            double suma = 0;
            foreach (Student s in studenti)
                suma += s.calculeazaMedia();
            return suma / studenti.Count;
        }

        public IEnumerator GetEnumerator()
        {
            return studenti.GetEnumerator();
        }
    }
}
