namespace String1_Übung
{
    internal class Program
    {
        public int CountCharInString(string s, char c)
        {
            int count = 0;
            foreach (char ch in s)
            {
                if (ch == c)
                {
                    count++;
                }
            }
            return count;
        }

        public void AnalyseString(string s)
        {
            int vokalCount = 0;
            int konsonantCount = 0;
            int umlautCount = 0;
            int zifferncount = 0;
            int sonstigeZeichenCount = 0;

            string vokale = "a,e,i,o,u,A,E,I,O,U";
            string konsonanten = "b,c,d,f,g,h,j,k,l,m,n,p,q,r,s,t,v,w,x,y,z,B,C,D,F,G,H,J,K,L,M,N,P,Q,R,S,T,V,W,X,Y,Z";
            string umlaute = "ä,ö,ü,Ä,Ö,Ü,ß";
            string ziffern = "0,1,2,3,4,5,6,7,8,9";

            Console.WriteLine("Eingegebener Text: " + s);

            foreach (char zeichen in s)
            {
                if (vokale.Contains(zeichen))
                {
                    vokalCount++;
                }
                else if (konsonanten.Contains(zeichen))
                {
                    konsonantCount++;
                }
                else if (umlaute.Contains(zeichen))
                {
                    umlautCount++;
                }
                else if (ziffern.Contains(zeichen))
                {
                    zifferncount++;
                }
                else
                {
                    sonstigeZeichenCount++;
                }
            }

            Console.WriteLine("Vokale: " + vokalCount);
            Console.WriteLine("Konsonanten: " + konsonantCount);
            Console.WriteLine("Umlaute: " + umlautCount);
            Console.WriteLine("Ziffern: " + zifferncount);
            Console.WriteLine("Sonstige Zeichen: "+ sonstigeZeichenCount);
        }
        static void Main(string[] args)
        {
            Program p = new Program();
            string teststring = "Hello World, what's poppin <öäü#+!§$123456789%&>";
            p.AnalyseString(teststring);
            Console.Write("Gib ein Zeichen ein, das du zählen möchtest: ");
            char zuZählendesZeichen = Console.ReadKey().KeyChar;
            Console.WriteLine();
            int anzahl = p.CountCharInString(teststring, zuZählendesZeichen);
            Console.WriteLine($"Der Buchstabe '{zuZählendesZeichen}' kommt {anzahl} mal im String vor.");
        }
    }
}
