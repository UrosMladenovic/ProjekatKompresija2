using System;
using System.Collections.Generic;
using System.Linq;

namespace Kod
{
    public static class KodneMetode
    {
        public static int KodnoRastojanje(GF2Matrica H)
        {
            var (rank,bazis)=H.RangINullBazis();
            int k=bazis.Count; if(k==0) return int.MaxValue;
            int best=int.MaxValue; int total=1<<k;
            for(int mask=1; mask<total; mask++)
            {
                int v=0;
                for(int i=0;i<k;i++) if(((mask>>i)&1)==1) v^=bazis[i];
                int w=Popcount(v);
                if(w<best) best=w;
            }
            return best;
        }
        static int Popcount(int x){ int c=0; while(x!=0){ x&=x-1; c++; } return c; }
    }
}
