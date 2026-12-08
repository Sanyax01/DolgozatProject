namespace DolgozatProject
{
    public class Dolgozat
    {
        internal List<int> Pontok { get; set; } = new List<int>();

        
        public void PontFelvesz(int x)
        {
            if (x < -1 || x > 100)
            {
                throw new ArgumentException("a pontszám nem lehet kisseb min -1 vagy nagyobb mint 100!");
            }
            else
            {
                Pontok.Add(x);
            }
        }
        public bool MindenkiMegirta()
        {
            int length = Pontok.Count;  
            foreach (int x in Pontok) {
                if (x == -1)
                {
                    return false;
                }
                
            }
            if (length == 0)
            {
                throw new ArgumentException("Nincs diák");
            }
            
            return true;
        }

        public int Bukas()
        {
            int bukók = 0;
            foreach (int x in Pontok)
            {
                if (x < 50 && x> -1)
                {
                    bukók += 1;
                }
            }
            return bukók;
        }

        public int Elegseges()
        {
            int elegeses = 0;
            foreach (int x in Pontok)
            {
                if (x >= 50 && x <= 60)
                {
                    elegeses += 1;
                }
            }
            return elegeses;
        }

        public int Kozepes()
        {
            int kozepes = 0;
            foreach (int x in Pontok)
            {
                if (x >= 61 && x <= 70)
                {
                    kozepes += 1;
                }
            }
            return kozepes;
        }

        public int Jo()
        {
            int jo = 0;
            foreach (int x in Pontok)
            {
                if (x >= 71 && x <= 80)
                {
                    jo += 1;
                }
            }
            return jo;
        }

        public int Jeles()
        {
            int jeles = 0;
            foreach (int x in Pontok)
            {
                if (x >= 81)
                {
                    jeles += 1;
                }
            }
            return jeles;
        }

        public bool Gyanus(int kivalok)
        {
            int jeles = 0;
            foreach (int x in Pontok)
            {
                if (x >= 81)
                {
                    jeles += 1;
                }
            }
            if (kivalok < 0)
            {
                throw new ArgumentException("Nem lehet -1 kiváló, érvénytelen paraméter");
            }
            if (kivalok < jeles) 
            {
                return true;
            }


            return false;
        }


        public bool Ervenytelen()
        {
            int nemirt = 0;
            foreach (int x in Pontok)
            {
                if (x == -1) 
                {
                    nemirt += 1;
                }
            }
            if (nemirt >= Pontok.Count / 2)
            {
                return true;
            }

            return false;
        }



    }
        

}
