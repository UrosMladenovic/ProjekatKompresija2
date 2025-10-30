using System;
using System.Collections.Generic;
using System.Linq;

namespace Kod
{
    public static class HGenerator
    {
        public static GF2Matrica GenerisiH(int seed)
        {
            int m=9, n=15, wr=5, wc=3;
            var H=new GF2Matrica(m,n);

            // Grupa 1: 3 reda, ciklični uzorak (svaka kolona tačno jednom)
            for(int r=0;r<3;r++)
                for(int k=0;k<5;k++)
                    H[r,(r+3*k)%n]=true;

            var rnd=new Random(seed);
            int[] cap=new int[m];
            for(int r=0;r<m;r++) cap[r]=(r<3? 0: wr)- (r<3? H.RednaTezina(r):0);

            // Svakoj koloni dodaj još 2 jedinice u redovima 3..8
            for(int c=0;c<n;c++)
            {
                int treba=wc - H.KolonskaTezina(c); // 2
                for(int t=0;t<treba;t++)
                {
                    var kandidati=Enumerable.Range(3,m-3).Where(r=>cap[r]>0).ToList();
                    if(kandidati.Count==0) throw new Exception("Nema kandidata za popunjavanje.");
                    int rix=kandidati[rnd.Next(kandidati.Count)];
                    H[rix,c]=true; cap[rix]--;
                }
            }

            // Korekcija eventualnih odstupanja (retko)
            for(int r=3;r<m;r++)
            {
                int diff=H.RednaTezina(r)-wr;
                if(diff>0)
                {
                    for(int c=n-1;c>=0 && diff>0;c--)
                        if(H[r,c] && H.KolonskaTezina(c)>wc){ H[r,c]=false; diff--; }
                }
                else if(diff<0)
                {
                    diff=-diff;
                    for(int c=0;c<n && diff>0;c++)
                        if(!H[r,c] && H.KolonskaTezina(c)<wc){ H[r,c]=true; diff--; }
                }
            }

            for(int r=0;r<m;r++) if(H.RednaTezina(r)!=wr) throw new Exception("Red nema wr=5");
            for(int c=0;c<n;c++) if(H.KolonskaTezina(c)!=wc) throw new Exception("Kolona nema wc=3");
            return H;
        }
    }
}
