namespace proiectFacultate
{
    [Serializable]
    public class Disciplina : ICloneable, IComparable
    {
        // Atribute private
        private string codDisciplina;
        private string numeDisciplina;
        private int nrCredite;
        private string tipExamen; 

        public Disciplina()
        {
            codDisciplina = "";
            numeDisciplina = "";
            nrCredite = 4;
            tipExamen = "Examen";
        }

        public Disciplina(string cod, string nume, int credite, string tip)
        {
            this.codDisciplina = cod;
            this.numeDisciplina = nume;
            this.nrCredite = credite;
            this.tipExamen = tip;
        }

        public Disciplina(Disciplina other)
        {
            this.codDisciplina = other.codDisciplina;
            this.numeDisciplina = other.numeDisciplina;
            this.nrCredite = other.nrCredite;
            this.tipExamen = other.tipExamen;
        }

        public string CodDisciplina
        {
            get { return codDisciplina; }
            set { codDisciplina = value; }
        }

        public string NumeDisciplina
        {
            get { return numeDisciplina; }
            set { numeDisciplina = value; }
        }

        public int NrCredite
        {
            get { return nrCredite; }
            set { nrCredite = value; }
        }

        public string TipExamen
        {
            get { return tipExamen; }
            set { tipExamen = value; }
        }

        public string getDescriere()
        {
            return string.Format("[{0}] {1} - {2} credite ({3})",
                codDisciplina, numeDisciplina, nrCredite, tipExamen);
        }

        public bool areExamenFinal()
        {
            return tipExamen == "Examen";
        }

        public static bool operator >(Disciplina d1, Disciplina d2)
        {
            return d1.nrCredite > d2.nrCredite;
        }

        public static bool operator <(Disciplina d1, Disciplina d2)
        {
            return d1.nrCredite < d2.nrCredite;
        }
        public static int operator +(Disciplina d1, Disciplina d2)
        {
            return d1.nrCredite + d2.nrCredite;
        }

        public static explicit operator int(Disciplina d)
        {
            return d.nrCredite;
        }

        public object Clone()
        {
            return new Disciplina(this);
        }

        public int CompareTo(object? obj)
        {
            if (obj == null) return 1;
            Disciplina? alta = obj as Disciplina;
            if (alta == null) return 1;

            if (this.nrCredite > alta.nrCredite) return 1;
            if (this.nrCredite < alta.nrCredite) return -1;
            return 0;
        }
        public override string ToString()
        {
            return string.Format("{0} - {1} ({2} cr.)", codDisciplina, numeDisciplina, nrCredite);
        }
    }
}
